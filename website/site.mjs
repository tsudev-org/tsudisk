// MỘT chỗ cấu hình tên miền website (TM7b B9, phiếu LO-0006). astro.config, src/lib, worker, scripts đều đọc từ đây.
// public/robots.txt và public/.well-known/security.txt là tệp tĩnh: check-dist so chúng với SITE, đổi ở đây thì đổi cả hai.
export const SITE = 'https://disk.tsumind.com';
// Host cũ còn gắn vào Worker tới TM11 (wrangler.jsonc, TMNC-EXCEPTION): vẫn là "chính website" khi kiểm liên kết ngoài.
export const HOST_CU = ['disk.tsudev.com'];
export const HOST_CUA_SITE = [new URL(SITE).hostname, ...HOST_CU];
