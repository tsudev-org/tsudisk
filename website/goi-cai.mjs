// MỘT chỗ cấu hình lệnh cài qua kho gói (PACKAGING 8.1). Trang (src/lib/noi-dung.ts) và cổng scripts/check-dist.mjs cùng đọc.
// Chạy trong thư mục website/ (npm run build / check), nên gốc repo là thư mục cha.
import { readFileSync } from 'node:fs';
import { join } from 'node:path';

/** Mã gói winget: nguồn duy nhất packaging/package.json (DP-0006: tsumind.TsuDisk). */
export const WINGET_MA = /** @type {{ winget: string }} */ (
  JSON.parse(readFileSync(join(process.cwd(), '..', 'packaging', 'package.json'), 'utf8'))
).winget;
/**
 * Đặt `true` khi microsoft/winget-pkgs đã gộp manifest (kiểm: `gh api repos/microsoft/winget-pkgs/contents/manifests/t/tsumind/TsuDisk`).
 * Khi `false` website KHÔNG được hiện lệnh `winget install` (cổng check-dist chặn): lệnh chưa chạy được là lời hứa sai.
 */
export const WINGET_DA_DUYET = false;
export const WINGET_LENH = `winget install --id ${WINGET_MA} -e`;
