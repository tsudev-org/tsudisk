// Nội dung trang lấy trực tiếp từ các tệp của repo (một nguồn duy nhất cho tài liệu) và từ GitHub Releases lúc build.
import { readFileSync } from 'node:fs';
import { dirname, join, normalize } from 'node:path';
import { Marked } from 'marked';

export const SAN_PHAM = 'TsuDisk';
export const REPO = 'tsumind-org/tsudisk';
export const REPO_URL = `https://github.com/${REPO}`;
export const RELEASES_URL = `${REPO_URL}/releases/latest`;
// Lệnh cài qua Scoop (PACKAGING 8.1): tên kho gói cục bộ tự đặt nên dùng `tsumind` ngay; người đã thêm kho tên khác vẫn cập nhật bình thường.
export const SCOOP_LENH = 'scoop bucket add tsumind https://github.com/tsumind-org/scoop-bucket\nscoop install tsumind/tsudisk';
import { HOST_CUA_SITE, SITE } from '../../site.mjs';
export { WINGET_DA_DUYET, WINGET_LENH } from '../../goi-cai.mjs';

export { SITE };
// Ủng hộ: một trang trung tâm của hệ sinh thái (phiếu 20261112-01/-02). Site này chỉ liên kết tới, KHÔNG chép số tài
// khoản hay ảnh QR - sửa thông tin ủng hộ ở repo tsumind, mọi sản phẩm tự đúng theo.
export const UNG_HO_URL = 'https://tsumind.com/ung-ho';

// Gốc repo: build chạy trong thư mục website/ (npm run build), nên gốc là thư mục cha.
const GOC = normalize(join(process.cwd(), '..'));

/** Tệp .md của repo -> đường dẫn trên website. Tệp khác của repo trỏ về GitHub. */
const TRANG_MD: Record<string, string> = {
  'README.md': '/huong-dan/',
  'PRIVACY.md': '/quyen-rieng-tu/',
  'docs/DIEU-KHOAN.md': '/dieu-khoan/',
  'CHANGELOG.md': '/nhat-ky/',
  'docs/HUONG-DAN-MO-RONG-O-C.md': '/huong-dan/thu-cong/',
  'THIRD-PARTY-NOTICES.md': '/ban-quyen/#thanh-phan-ben-thu-ba',
  'LICENSE': '/ban-quyen/#giay-phep-apache-2-0',
  'NOTICE': '/ban-quyen/#notice',
};

export function docTep(duongDan: string): string {
  return readFileSync(join(GOC, duongDan), 'utf8').replace(/^﻿/, '');
}

/** Slug kiểu GitHub: chữ thường, bỏ dấu câu, khoảng trắng -> "-" (giữ chữ có dấu tiếng Việt). */
function slug(text: string): string {
  // Bỏ thẻ HTML lặp tới khi hết (một lượt có thể để lại thẻ ghép lồng như "<scr<b>ipt>")
  let s = text.toLowerCase().trim();
  for (let truoc = ''; truoc !== s; ) {
    truoc = s;
    s = s.replace(/<[^<>]*>/g, '');
  }
  return s.replace(/&[a-z#0-9]+;/g, '').replace(/[^\p{L}\p{N}\s_-]/gu, '').replace(/\s/g, '-');
}

function viTriLienKet(href: string, tepMd: string): string {
  if (/^(https?:|mailto:|#)/.test(href)) return href;
  const [duong, neo] = href.split('#', 2);
  const tuyetDoi = normalize(join(dirname(tepMd), decodeURI(duong ?? ''))).replace(/\\/g, '/').replace(/\/$/, '');
  const trang = TRANG_MD[tuyetDoi];
  if (trang) return neo ? `${trang.split('#')[0]}#${neo}` : trang;
  const loai = /\.[A-Za-z0-9_-]+$/.test(tuyetDoi) ? 'blob' : 'tree';
  return `${REPO_URL}/${loai}/main/${encodeURI(tuyetDoi)}${neo ? '#' + neo : ''}`;
}

/** Liên kết ngoài = http(s) tới host khác trang này (so hostname, không so chuỗi đầu: "disk.tsumind.com.evil.example" là ngoài). */
function laNgoai(href: string): boolean {
  if (!/^https?:/i.test(href)) return false;
  try {
    return !HOST_CUA_SITE.includes(new URL(href).hostname.toLowerCase());
  } catch {
    return true;   // URL hỏng: coi là ngoài (thêm rel="noopener noreferrer")
  }
}

const thoat = (s: string) => s.replace(/&/g, '&amp;').replace(/"/g, '&quot;').replace(/</g, '&lt;');

/** Chuyển Markdown của repo sang HTML: sửa liên kết tương đối, thêm id cho tiêu đề, rel cho liên kết ngoài. */
export function renderMd(tepMd: string, opts: { boTieuDeDau?: boolean; md?: string; haCap?: number } = {}): { html: string; tieuDe: string } {
  let md = opts.md ?? docTep(tepMd);
  // Bỏ chú thích HTML (khối <!-- update ... --> của CHANGELOG, ghi chú nội bộ): không hiển thị, không cần gửi đi.
  md = md.replace(/<!--[\s\S]*?-->/g, '');
  const tieuDe = md.match(/^#\s+(.+)$/m)?.[1]?.trim() ?? '';
  if (opts.boTieuDeDau) md = md.replace(/^#\s+.+\n/m, '');
  const haCap = opts.haCap ?? 0;   // hạ cấp tiêu đề khi ghép tài liệu vào giữa trang
  const marked = new Marked({ gfm: true });
  // Tiêu đề trùng chữ (CHANGELOG có nhiều mục "Thêm", "Sửa") phải ra id khác nhau như GitHub: "them", "them-1", ...
  const daDung = new Map<string, number>();
  const idDuyNhat = (goc: string) => {
    const n = daDung.get(goc) ?? 0;
    daDung.set(goc, n + 1);
    return n === 0 ? goc : `${goc}-${n}`;
  };
  marked.use({
    renderer: {
      heading({ tokens, depth }) {
        const text = this.parser.parseInline(tokens);
        const d = Math.min(depth + haCap, 6);
        return `<h${d} id="${idDuyNhat(slug(text))}">${text}</h${d}>\n`;
      },
      link({ href, title, tokens }) {
        const text = this.parser.parseInline(tokens);
        const dich = viTriLienKet(href, tepMd);
        const ngoai = laNgoai(dich) ? ' target="_blank" rel="noopener noreferrer"' : '';
        return `<a href="${thoat(dich)}"${title ? ` title="${thoat(title)}"` : ''}${ngoai}>${text}</a>`;
      },
      image({ href, title, text }) {
        return `<img src="${thoat(viTriLienKet(href, tepMd))}" alt="${thoat(text)}"${title ? ` title="${thoat(title)}"` : ''} loading="lazy">`;
      },
    },
  });
  const html = (marked.parse(md, { async: false }) as string)
    .replace(/<table>/g, '<div class="bang" tabindex="0" role="region" aria-label="Bảng, cuộn ngang được"><table>')
    .replace(/<\/table>/g, '</table></div>')
    // Khối mã có thể cuộn ngang: cho nhận focus để cuộn bằng bàn phím (WCAG 2.1.1, axe scrollable-region-focusable)
    .replace(/<pre>/g, '<pre tabindex="0">')
    // Danh sách việc "- [ ]" của GFM ra ô chọn không nhãn (axe: label). Trang chỉ đọc: thay bằng ký hiệu + chữ ẩn.
    .replace(/<input checked="" disabled="" type="checkbox">/g, '<span aria-hidden="true">☑</span><span class="an-di">Đã xong:</span>')
    .replace(/<input disabled="" type="checkbox">/g, '<span aria-hidden="true">☐</span><span class="an-di">Chưa làm:</span>');
  return { html, tieuDe };
}

/** Các mục `## ...` của một tệp Markdown có tiêu đề nằm trong `ten` (giữ thứ tự của tệp). Một nguồn: README.md. */
export function mucMd(tepMd: string, ten: string[]): string {
  const md = docTep(tepMd).replace(/<!--[\s\S]*?-->/g, '');
  const khoi = md.split(/^(?=## )/m).filter((k) => k.startsWith('## '));
  const chon = khoi.filter((k) => ten.includes((k.match(/^## (.+)$/m)?.[1] ?? '').trim()));
  if (chon.length !== ten.length) throw new Error(`${tepMd}: thiếu mục ${ten.filter((t) => !chon.some((k) => k.startsWith(`## ${t}`))).join(', ')}`);
  return chon.join('\n');
}

/** `soMuc` phiên bản gần nhất của CHANGELOG (bỏ các khối "Chưa phát hành": việc nội bộ chưa tới tay người dùng). */
export function changelogMoiNhat(soMuc: number): string {
  const md = docTep('CHANGELOG.md');
  return md.split(/^(?=## \[)/m).filter((k) => /^## \[\d/.test(k)).slice(0, soMuc).join('');
}

// ---------------------------------------------------------------------------------------------------------------
// Bản phát hành

interface GoiTai { ma: string; tieuDe: string; moTa: string; ten: string; url: string; sha256: string; kichThuoc: number }
export interface BanPhatHanh { tag: string; phienBan: string; ngay: string; url: string; goi: GoiTai[]; phu: GoiTai[]; tepSums: { ten: string; url: string }[] }

/** Các gói giao chương trình theo docs/VERSIONING.md (`tsudisk_26.11.1705_windows-x64-portable.exe`; bản <= 26.11.1704 dùng `tsudisk_26.11.1704_x64-portable.exe`). Thứ tự = thứ tự hiển thị. */
const LOAI_GOI: { ma: string; tieuDe: string; moTa: string; mau: RegExp }[] = [
  { ma: 'setup', tieuDe: 'Bộ cài đặt', moTa: 'Cài vào Program Files, thêm tsudisk vào PATH, có mục gỡ cài đặt.', mau: /^tsudisk_.+_x64-setup\.exe$/ },
  { ma: 'portable', tieuDe: 'Bản di động', moTa: 'Một tệp tsudisk.exe chạy thẳng, không cài, không cần .NET. Mở Terminal (Admin) ở thư mục chứa tệp.', mau: /^tsudisk_.+_(windows-)?x64-portable\.exe$/ },
  { ma: 'gui', tieuDe: 'Giao diện cửa sổ (xem trước)', moTa: 'Một tệp tsudisk-gui.exe chạy thẳng: bản đồ đĩa, phân tích vùng trống, xem trước kế hoạch, đổi chữ cái/nhãn ổ, tạo phân vùng trong vùng trống, mở rộng ổ bằng vùng trống liền kề. Các thao tác ghi khác vẫn dùng tsudisk.exe.', mau: /^tsudisk-gui_.+_windows-x64-portable\.exe$/ },
];
const PHU: { tieuDe: string; moTa: string; mau: RegExp }[] = [
  { tieuDe: 'SBOM', moTa: 'Danh mục thành phần phần mềm (SPDX) của bản phát hành.', mau: /sbom(\.spdx)?\.json$/ },
];

let boNho: Promise<BanPhatHanh | null> | undefined;

/**
 * fetch có thử lại cho lỗi TẠM của GitHub (403/429 giới hạn tần suất hoặc CDN tệp đính kèm, 5xx, lỗi mạng): 4 lần, giãn 2-4-8 s.
 * Mã khác (404...) trả ngay cho bên gọi xử lý. Hết lượt vẫn lỗi ⇒ trả phản hồi/ném lỗi cuối - build dừng như trước (CI 04/12/2026:
 * "Tải SHA256SUMS.txt: 403" một lần ở PR #115, lần sau đạt).
 */
async function taiCoThuLai(url: string, init?: RequestInit, soLan = 4): Promise<Response> {
  for (let lan = 1; ; lan++) {
    try {
      const res = await fetch(url, init);
      if (lan >= soLan || !(res.status === 403 || res.status === 429 || res.status >= 500)) return res;
      console.warn(`[noi-dung] ${url}: ${res.status}, thử lại lần ${lan + 1}/${soLan}`);
    } catch (e) {
      if (lan >= soLan) throw e;
      console.warn(`[noi-dung] ${url}: ${(e as Error).message}, thử lại lần ${lan + 1}/${soLan}`);
    }
    await new Promise((r) => setTimeout(r, 2000 * 2 ** (lan - 1)));
  }
}

/**
 * Bản phát hành mới nhất, lấy lúc build từ GitHub (SHA-256 từ SHA256SUMS.txt đính kèm).
 * Trả null khi repo chưa có bản phát hành nào (API trả 404). Lỗi mạng/API khác: dừng build, đừng đưa lên trang một
 * danh sách tải sai.
 */
export function banMoiNhat(): Promise<BanPhatHanh | null> {
  boNho ??= (async () => {
    const headers: Record<string, string> = { Accept: 'application/vnd.github+json', 'User-Agent': 'tsudisk-website' };
    if (process.env.GITHUB_TOKEN) headers.Authorization = `Bearer ${process.env.GITHUB_TOKEN}`;
    const res = await taiCoThuLai(`https://api.github.com/repos/${REPO}/releases/latest`, { headers });
    if (res.status === 404) return null;
    if (!res.ok) throw new Error(`GitHub API ${res.status}`);
    const r = await res.json() as { tag_name: string; published_at: string; html_url: string; assets: { name: string; browser_download_url: string; size: number }[] };
    const bang = new Map<string, string>();
    const tepSums = r.assets.filter((a) => a.name.endsWith('SHA256SUMS.txt'));
    for (const s of tepSums) {
      const res2 = await taiCoThuLai(s.browser_download_url);
      if (!res2.ok) throw new Error(`Tải ${s.name}: ${res2.status}`);
      for (const dong of (await res2.text()).split('\n')) {
        const m = dong.trim().match(/^([0-9a-fA-F]{64})\s+\*?(.+)$/);
        if (m?.[1] && m[2]) bang.set(m[2].trim(), m[1].toLowerCase());
      }
    }
    const tao = (a: { name: string; browser_download_url: string; size: number }, ma: string, tieuDe: string, moTa: string): GoiTai =>
      ({ ma, tieuDe, moTa, ten: a.name, url: a.browser_download_url, sha256: bang.get(a.name) ?? '', kichThuoc: a.size });
    const goi = LOAI_GOI.flatMap((l) => r.assets.filter((a) => l.mau.test(a.name)).map((a) => tao(a, l.ma, l.tieuDe, l.moTa)));
    const phu = PHU.flatMap((l) => r.assets.filter((a) => l.mau.test(a.name)).map((a) => tao(a, 'phu', l.tieuDe, l.moTa)));
    return {
      tag: r.tag_name,
      phienBan: r.tag_name.replace(/^v/, ''),
      ngay: r.published_at.slice(0, 10).split('-').reverse().join('/'),
      url: r.html_url,
      goi,
      phu,
      tepSums: tepSums.map((s) => ({ ten: s.name, url: s.browser_download_url })),
    };
  })();
  return boNho;
}

/** Kích thước kiểu Việt Nam: dấu phẩy thập phân. */
export const mb = (b: number) => `${(b / 1048576).toFixed(1).replace('.', ',')} MB`;


// ---------------------------------------------------------------------------------------------------------------
// Câu hỏi thường gặp + dữ liệu có cấu trúc (JSON-LD)

export interface HoiDap { hoi: string; traLoiHtml: string; traLoiChu: string }

/** Chữ thuần của một đoạn Markdown, lấy từ token lá (không bóc thẻ HTML bằng regex). Dùng cho JSON-LD. */
function chuThuanMd(md: string): string {
  const la: string[] = [];
  const m = new Marked({ gfm: true });
  m.walkTokens(m.lexer(md), (t) => {
    const coCon = 'tokens' in t && Array.isArray(t.tokens) && t.tokens.length > 0;
    if (!coCon && (t.type === 'text' || t.type === 'codespan' || t.type === 'escape')) la.push(String(t.text));
    else if (t.type === 'space' || t.type === 'br') la.push(' ');
  });
  return la.join('').replace(/\s+/g, ' ').trim();
}

/** Mục `## <ten>` của README: mỗi `### câu hỏi` + đoạn trả lời thành một cặp hỏi-đáp (giữ thứ tự). */
export function hoiDapMd(tepMd: string, ten: string): HoiDap[] {
  const md = mucMd(tepMd, [ten]);
  const ds = md.split(/^(?=### )/m).filter((k) => k.startsWith('### ')).map((k) => {
    const hoi = (k.match(/^### (.+)$/m)?.[1] ?? '').trim();
    const traLoi = k.replace(/^### .+\n/, '').trim();
    const { html } = renderMd(tepMd, { md: traLoi });
    return { hoi, traLoiHtml: html, traLoiChu: chuThuanMd(traLoi) };
  });
  if (ds.length === 0 || ds.some((x) => !x.hoi || !x.traLoiChu)) throw new Error(`${tepMd}: mục "${ten}" không có câu hỏi hợp lệ`);
  return ds;
}

/** JSON-LD `SoftwareApplication` (schema.org). `ban` null (chưa phát hành) ⇒ bỏ phiên bản/liên kết tải. */
export function jsonLdUngDung(ban: BanPhatHanh | null, moTa: string): Record<string, unknown> {
  const d: Record<string, unknown> = {
    '@context': 'https://schema.org',
    '@type': 'SoftwareApplication',
    name: SAN_PHAM,
    description: moTa,
    url: `${SITE}/`,
    applicationCategory: 'UtilitiesApplication',
    operatingSystem: 'Windows 10, Windows 11',
    isAccessibleForFree: true,
    license: 'https://www.apache.org/licenses/LICENSE-2.0',
    inLanguage: 'vi',
    offers: { '@type': 'Offer', price: '0', priceCurrency: 'VND' },
    publisher: { '@type': 'Organization', name: 'TsuMIND', url: 'https://tsumind.com' },
    sameAs: [REPO_URL],
  };
  if (ban) {
    d['softwareVersion'] = ban.phienBan;
    d['datePublished'] = ban.ngay.split('/').reverse().join('-');
    d['downloadUrl'] = `${SITE}/tai-ve/`;
    const goc = ban.goi.find((g) => g.ma === 'portable');
    if (goc) { d['fileSize'] = mb(goc.kichThuoc).replace(',', '.'); }
  }
  return d;
}

/** JSON-LD `FAQPage` từ danh sách hỏi-đáp (câu trả lời dạng chữ thuần). */
export function jsonLdHoiDap(ds: HoiDap[]): Record<string, unknown> {
  return {
    '@context': 'https://schema.org',
    '@type': 'FAQPage',
    mainEntity: ds.map((x) => ({ '@type': 'Question', name: x.hoi, acceptedAnswer: { '@type': 'Answer', text: x.traLoiChu } })),
  };
}

/** Chuỗi JSON an toàn để đặt trong `<script type="application/ld+json">`: thoát `<`, `>`, `&` (không đóng thẻ sớm được). */
export const jsonAnToan = (d: unknown) =>
  JSON.stringify(d).replace(/</g, '\\u003c').replace(/>/g, '\\u003e').replace(/&/g, '\\u0026').replace(/\u2028/g, '\\u2028').replace(/\u2029/g, '\\u2029');
