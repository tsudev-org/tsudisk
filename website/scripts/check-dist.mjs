// Kiểm tra bản build (ECOSYSTEM_IDENTITY mục 2.2 và 4): mọi trang có title đúng khuôn, og:site_name = TsuMIND, canonical
// không www, description 120-160 ký tự, không CSS nội tuyến (CSP), script duy nhất là /theme.js nạp chặn trong <head>
// trước stylesheet và được CSP cho phép, liên kết mở tab mới có rel đủ,
// chỉ dùng gạch ngang ngắn trong chữ hiển thị (AGENTS.md mục 7), liên kết nội bộ không gãy.
import { existsSync, readdirSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { SITE } from '../site.mjs';
import { WINGET_DA_DUYET, WINGET_LENH } from '../goi-cai.mjs';

const dist = join(dirname(fileURLToPath(import.meta.url)), '../dist');
const loi = [];
const lienKet = [];
function duyet(thuMuc) {
  for (const e of readdirSync(thuMuc, { withFileTypes: true })) {
    const p = join(thuMuc, e.name);
    if (e.isDirectory()) duyet(p);
    else if (e.isFile() && e.name.endsWith('.html')) kiemTra(p, readFileSync(p, 'utf8'));
  }
}
function kiemTra(tep, html) {
  const ten = tep.slice(dist.length);
  const title = html.match(/<title>([^<]*)<\/title>/)?.[1] ?? '';
  if (!/^(.+ - )?TsuDisk \| TsuMIND$/.test(title)) loi.push(`${ten}: title sai khuôn: ${title}`);
  if (!html.includes('<meta property="og:site_name" content="TsuMIND">')) loi.push(`${ten}: thiếu og:site_name TsuMIND`);
  if (!html.includes(`<link rel="canonical" href="${SITE}/`)) loi.push(`${ten}: thiếu canonical`);
  // Chỉ tiếng Việt (PRODUCT_POLICY 5.1 + ADR-0021 bộ quy ước 13.37.0): lang="vi", không hreflang.
  if (!/<html lang="vi"[ >]/.test(html)) loi.push(`${ten}: thiếu <html lang="vi">`);
  if (/hreflang=/i.test(html)) loi.push(`${ten}: còn hreflang (ADR-0021: chỉ tiếng Việt)`);
  const mota = html.match(/<meta name="description" content="([^"]*)"/)?.[1] ?? '';
  const dai = [...mota.replace(/&[a-z#0-9]+;/g, 'x')].length;
  if (dai < 120 || dai > 160) loi.push(`${ten}: description ${dai} ký tự (cần 120-160)`);
  // Script: đúng một thẻ <script src="/theme.js"></script> (không defer/async/module: phải chặn để không nháy màu),
  // nằm trong <head> và trước stylesheet đầu tiên. Script nội tuyến bị CSP chặn im lặng ở production.
  const theScript = [...html.matchAll(/<script(?![^>]*type="application\/ld\+json")[^>]*>/g)].map((m) => m[0]);
  const phu = [];
  const chinh = theScript.filter((t) => !phu.includes(t));
  if (chinh.length !== 1 || chinh[0] !== '<script src="/theme.js">' || theScript.length > 1 + phu.length) loi.push(`${ten}: script phải đúng một <script src="/theme.js">: ${theScript.join(' ')}`);
  const viTriScript = html.indexOf('<script src="/theme.js">');
  const viTriCss = html.search(/<link[^>]*rel="stylesheet"/);
  if (viTriScript < 0 || viTriScript > html.indexOf('</head>') || (viTriCss >= 0 && viTriScript > viTriCss)) loi.push(`${ten}: theme.js phải nằm trong <head>, trước stylesheet`);
  // Bộ chọn giao diện (phiếu 20261110-05): đúng ba lựa chọn, radiogroup, nằm ở chân trang; mặc định Hệ thống (PRODUCT_POLICY 1.2).
  const luaChon = [...html.matchAll(/data-chon-giao-dien="([a-z]+)"/g)].map((m) => m[1]).join(',');
  if (luaChon !== 'light,dark,system') loi.push(`${ten}: bộ chọn giao diện cần đúng light,dark,system: ${luaChon}`);
  // Mỗi id chỉ một lần (neo #... và aria-labelledby phải trỏ đúng một phần tử) - phiếu 20261113-07.
  const ids = [...html.matchAll(/\sid="([^"]+)"/g)].map((m) => m[1]);
  const trung = [...new Set(ids.filter((x, i) => ids.indexOf(x) !== i))];
  if (trung.length) loi.push(`${ten}: trùng id ${trung.join(', ')}`);
  const viTriChon = html.indexOf('id="giao-dien"');
  if (viTriChon < html.indexOf('<footer') || !/id="giao-dien" role="radiogroup" aria-label="Giao diện"/.test(html)) loi.push(`${ten}: bộ chọn giao diện phải là radiogroup trong <footer>`);
  if (!/<html lang="vi" data-theme="dark" data-product="disk">/.test(html)) loi.push(`${ten}: mặc định phải là data-theme="dark" data-product="disk" (bản sắc v5.0.0)`);
  if (/<style[\s>]/.test(html) || / style="/.test(html)) loi.push(`${ten}: có CSS nội tuyến (CSP chặn)`);
  for (const a of html.matchAll(/<a [^>]*target="_blank"[^>]*>/g)) {
    if (!a[0].includes('rel="noopener noreferrer"')) loi.push(`${ten}: thiếu rel noopener noreferrer: ${a[0]}`);
  }
  // Em-dash/en-dash trong phần chữ do trang này viết. Nhật ký thay đổi và giấy phép bên thứ ba sao nguyên văn
  // từ upstream (ngoại lệ đã ghi trong logs/STATE.md) nên được bỏ qua.
  if (!/^\/(nhat-ky|ban-quyen)\//.test(ten)) {
    const chu = html.replace(/<pre[\s\S]*?<\/pre>/g, '').replace(/<[^>]+>/g, ' ');
    if (/[\u2013\u2014]/.test(chu)) loi.push(`${ten}: có em-dash/en-dash trong chữ hiển thị`);
  }
  for (const m of html.matchAll(/(?:href|src)="(\/[^"#?]*)/g)) lienKet.push([ten, m[1]]);
}
duyet(dist);
// CSP của production (public/_headers -> dist/_headers): cho phép script cùng nguồn, không 'unsafe-inline'/'unsafe-eval'
const csp = readFileSync(join(dist, '_headers'), 'utf8').match(/Content-Security-Policy:\s*(.+)/)?.[1] ?? '';
const scriptSrc = csp.split(';').map((x) => x.trim()).find((x) => x.startsWith('script-src ')) ?? '';
if (!scriptSrc.split(/\s+/).includes("'self'")) loi.push(`_headers: CSP thiếu script-src 'self' (theme.js sẽ bị chặn): ${csp}`);
if (/'unsafe-(inline|eval)'/.test(csp)) loi.push(`_headers: CSP không được có 'unsafe-inline'/'unsafe-eval'`);
if (!existsSync(join(dist, 'theme.js'))) loi.push('thiếu dist/theme.js');
for (const [ten, duong] of lienKet) {
  const dich = join(dist, decodeURI(duong));
  if (!existsSync(dich) && !existsSync(join(dich, 'index.html'))) loi.push(`${ten}: liên kết nội bộ gãy: ${duong}`);
}
// security.txt (RFC 9116, phiếu SEC2 E4): có Contact security@tsumind.com, Canonical đúng tên miền, Policy trỏ /security/,
// Expires còn ít nhất 30 ngày và không quá 1 năm kể từ lúc build (hết hạn thì dừng deploy để đổi ngày).
const sec = readFileSync(join(dist, '.well-known/security.txt'), 'utf8');
if (!/^Contact: mailto:security@tsumind\.com$/m.test(sec)) loi.push('security.txt: thiếu Contact: mailto:security@tsumind.com');
if (!sec.split(/\r?\n/).includes(`Canonical: ${SITE}/.well-known/security.txt`)) loi.push('security.txt: Canonical sai');
if (!sec.split(/\r?\n/).includes(`Policy: ${SITE}/security/`)) loi.push('security.txt: Policy phải trỏ /security/');
const het = Date.parse(sec.match(/^Expires: (\S+)$/m)?.[1] ?? '');
const ngay = (het - Date.now()) / 86_400_000;
if (!(ngay >= 30 && ngay <= 366)) loi.push(`security.txt: Expires phải còn 30-366 ngày (hiện ${Math.round(ngay)})`);
if (!existsSync(join(dist, 'security/index.html'))) loi.push('thiếu trang /security/');
// Tên miền chuẩn (site.mjs, LO-0006): robots, canonical, og:url phải trỏ SITE; không còn host cũ ở các chỗ đó.
if (!readFileSync(join(dist, 'robots.txt'), 'utf8').split(/\r?\n/).includes(`Sitemap: ${SITE}/sitemap.xml`)) loi.push(`robots.txt: Sitemap phải là ${SITE}/sitemap.xml`);
const trangChu = readFileSync(join(dist, 'index.html'), 'utf8');
if (!trangChu.includes(`<link rel="canonical" href="${SITE}/"`)) loi.push(`index.html: canonical phải là ${SITE}/`);
if (/(canonical|og:url)"[^>]*disk\.tsudev\.com/.test(trangChu)) loi.push('index.html: canonical/og:url còn trỏ host cũ disk.tsudev.com');
// winget (goi-cai.mjs): chưa duyệt ⇒ không trang nào được hứa `winget install`; đã duyệt ⇒ trang chủ + /tai-ve/ phải có đúng lệnh.
const lenhWinget = WINGET_LENH.replaceAll('-', '&#45;');
for (const tep of ['index.html', 'tai-ve/index.html']) {
  const html = readFileSync(join(dist, tep), 'utf8');
  const co = html.includes(WINGET_LENH) || html.includes(lenhWinget);
  if (WINGET_DA_DUYET && !co) loi.push(`${tep}: thiếu lệnh "${WINGET_LENH}" (WINGET_DA_DUYET = true)`);
  if (!WINGET_DA_DUYET && /winget install (--id|-e)/.test(html)) loi.push(`${tep}: hiện lệnh "winget install --id" khi gói chưa được duyệt (goi-cai.mjs)`);
}
for (const l of loi) console.error('[check-dist] LỖI', l);
console.log(`[check-dist] ${loi.length} lỗi`);
process.exit(loi.length ? 1 : 0);
