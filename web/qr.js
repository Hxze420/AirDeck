// Kleiner QR-Code-Erzeuger: Version 4, Fehlerkorrektur L, Maske 0, bis 78 Zeichen.
function qrMatrix(text) {
  const data = new TextEncoder().encode(text), N = 33, DATA = 80, EC = 20;
  if (data.length > 78) throw new Error('Text zu lang');
  const bits = [];
  const put = (v, n) => { for (let i = n - 1; i >= 0; i--) bits.push((v >> i) & 1); };
  put(4, 4); put(data.length, 8); data.forEach((b) => put(b, 8)); put(0, 4);
  const cw = [];
  for (let i = 0; i < bits.length; i += 8) cw.push(parseInt(bits.slice(i, i + 8).join(''), 2));
  for (let p = 0xEC; cw.length < DATA; p ^= 0xEC ^ 0x11) cw.push(p);
  const mul = (a, b) => { let r = 0; for (let i = 7; i >= 0; i--) { r = (r << 1) ^ ((r >> 7) * 0x11D); r ^= ((b >> i) & 1) * a; } return r; };
  const gen = Array(EC).fill(0); gen[EC - 1] = 1;
  for (let i = 0, root = 1; i < EC; i++) {
    for (let j = 0; j < EC; j++) { gen[j] = mul(gen[j], root); if (j + 1 < EC) gen[j] ^= gen[j + 1]; }
    root = mul(root, 2);
  }
  const rem = Array(EC).fill(0);
  for (const b of cw) { const f = b ^ rem.shift(); rem.push(0); gen.forEach((c, i) => { rem[i] ^= mul(c, f); }); }
  const all = cw.concat(rem);
  const m = Array.from({ length: N }, () => Array(N).fill(0)), fn = Array.from({ length: N }, () => Array(N).fill(false));
  const set = (x, y, v) => { if (x >= 0 && y >= 0 && x < N && y < N) { m[y][x] = v ? 1 : 0; fn[y][x] = true; } };
  for (let i = 0; i < N; i++) { set(6, i, i % 2 === 0); set(i, 6, i % 2 === 0); }
  for (const [cx, cy] of [[3, 3], [N - 4, 3], [3, N - 4]])
    for (let dy = -4; dy <= 4; dy++) for (let dx = -4; dx <= 4; dx++) { const d = Math.max(Math.abs(dx), Math.abs(dy)); set(cx + dx, cy + dy, d !== 2 && d !== 4); }
  for (let dy = -2; dy <= 2; dy++) for (let dx = -2; dx <= 2; dx++) set(26 + dx, 26 + dy, Math.max(Math.abs(dx), Math.abs(dy)) !== 1);
  const F = 0x77C4, bit = (i) => (F >> i) & 1; // Formatangabe für L, Maske 0
  for (let i = 0; i <= 5; i++) set(8, i, bit(i));
  set(8, 7, bit(6)); set(8, 8, bit(7)); set(7, 8, bit(8));
  for (let i = 9; i < 15; i++) set(14 - i, 8, bit(i));
  for (let i = 0; i < 8; i++) set(N - 1 - i, 8, bit(i));
  for (let i = 8; i < 15; i++) set(8, N - 15 + i, bit(i));
  set(8, N - 8, 1);
  let i = 0;
  for (let right = N - 1; right >= 1; right -= 2) {
    if (right === 6) right = 5;
    for (let v = 0; v < N; v++) for (let j = 0; j < 2; j++) {
      const x = right - j, y = ((right + 1) & 2) === 0 ? N - 1 - v : v;
      if (fn[y][x]) continue;
      const b = i < all.length * 8 ? (all[i >> 3] >> (7 - (i & 7))) & 1 : 0;
      i++;
      m[y][x] = b ^ ((x + y) % 2 === 0 ? 1 : 0);
    }
  }
  return m;
}
function qrPath(text) {
  let d = '';
  qrMatrix(text).forEach((row, y) => row.forEach((v, x) => { if (v) d += 'M' + (x + 4) + ' ' + (y + 4) + 'h1v1h-1z'; }));
  return d; // viewBox 0 0 41 41
}
