# PHIẾU TRAO ĐỔI LIÊN DỰ ÁN - disk.tsumind.com chuyển ngược về disk.tsudev.com

- **Mã phiếu**: LO-0006
- **Từ**: tsumind-standards (phiên điều phối, Phase TM10) - **Đến**: tsudisk
- **Thời điểm**: 04/12/2026
- **Trạng thái**: ĐÓNG (04/12/2026)
- **Ưu tiên / hạn**: cao - chặn việc bật 301 cho `disk.tsudev.com`
- **AKB**: không

## 1. Bối cảnh

TM10 chuyển `*.tsudev.com` sang `*.tsumind.com` bằng 301 ở Cloudflare. `files` và `lotus` đã bật 04/12/2026. `disk` phải hoãn: website vẫn coi
`disk.tsudev.com` là địa chỉ chuẩn, nên `disk.tsumind.com` chuyển ngược về đó. Bật 301 lúc này sẽ lặp vô tận.

## 2. Việc / đề xuất cụ thể

- [ ] `website/worker/chuan-hoa-url.mjs:17`: đổi `ORIGIN` thành `https://disk.tsumind.com`; cập nhật test.
- [ ] Đổi địa chỉ chuẩn ở `website/astro.config.mjs:5`, `website/src/lib/noi-dung.ts:12`; `website/src/lib/tin-cay.ts:16` phải coi cả hai host là
      chính website. Kiểm canonical, sitemap, robots, Open Graph.
- [ ] Giữ domain `disk.tsudev.com` trong `wrangler.jsonc` tới TM11.
- [ ] Deploy, rồi kiểm theo mục 6. Ghi **giờ deploy** vào mục 7: 301 cũ được trình duyệt lưu 24 giờ (`max-age=86400`), nên phiên điều phối chỉ bật
      chuyển hướng sau mốc đó ít nhất 24 giờ.
- [ ] Khai đường dẫn nào bản app đã cài tự gọi trên `disk.tsudev.com` (không có thì ghi "không").

## 3. Bằng chứng

Đo bằng `curl` 04/12/2026:

```text
disk.tsumind.com/phien-ban    301 https://disk.tsudev.com/phien-ban/
disk.tsumind.com/privacy      301 https://disk.tsudev.com/privacy/
disk.tsumind.com/latest.json  301 https://disk.tsudev.com/latest.json
disk.tsumind.com/             200, canonical = https://disk.tsudev.com/
```

## 4. Bài học rút ra

- Trước khi bật 301 cho một host, kiểm cả đường dẫn **không tồn tại** và đường dẫn **thiếu `/` cuối** trên host mới. Trang chủ trả 200 chưa đủ.

## 5. Phương án và lý do (bắt buộc với phiếu XD)

Không áp dụng.

## 6. Tiêu chí xong

- Mọi đường dẫn ở mục 3 trên `disk.tsumind.com` không còn `Location` trỏ về `tsudev.com`; canonical là `https://disk.tsumind.com/`.

## 7. Kết quả (phiên nhận điền)

- **Đã làm**:
- **Giờ deploy**:
- **Ghi chú cho phiên gửi**:

- **Đã làm (tsudisk phiên 24, 04/12/2026)**: PR #114 - `website/site.mjs` (SITE = `https://disk.tsumind.com`) dùng chung cho astro.config,
  `noi-dung.ts`, `tin-cay.ts` (coi cả hai host là chính website), worker (`ORIGIN` = SITE, host cũ 301 SANG host mới, có test), `check-dist`
  (canonical mọi trang, robots Sitemap, security.txt Canonical/Policy theo SITE). `wrangler.jsonc` giữ `disk.tsudev.com` tới TM11.
- **Đường dẫn bản app đã cài gọi trên `disk.tsudev.com`**: KHÔNG có lượt gọi tự động (không tải dữ liệu từ host này). Chỉ có liên kết mở
  trình duyệt: `https://disk.tsudev.com` (chân trang + cửa sổ Giới thiệu GUI, `tsudisk --version`/trợ giúp CLI), câu nhắc "hướng dẫn trên
  disk.tsudev.com" sau sao lưu, và `LicenseUrl` `https://disk.tsudev.com/ban-quyen/` trong manifest winget đã nộp ⇒ 301 giữ đường dẫn là đủ.
- **Lưu ý cho TM10 (host `tsudev.com`, không phải `disk`)**: cổng phiên bản của app đã cài GET
  `https://tsudev.com/.well-known/tsudev/versions.json` (+ `.sig`) và coi **3xx là lỗi** (`VersionSource.cs`). OIDC/entitlements cũng ở
  `tsudev.com`. Bật 301 cho `tsudev.com` ⇒ cần miễn trừ các đường này (trả 200 trực tiếp) tới khi Phase NB1 phát hành.
- **Giờ deploy**: **2026-12-04 18:55 +07 (11:55 UTC)**, thẻ `deploy-2026.12.04.1` (`9ffae04`, PR #114 gộp), Worker version
  `77d18ba3`. Bật 301 Cloudflare cho `disk.tsudev.com` từ **2026-12-05 19:00 +07** trở đi (sau >= 24 giờ, `max-age=86400`).
- **Kiểm sau deploy** (`curl`, 04/12 18:56 +07): `disk.tsumind.com` `/` 200 (canonical + `og:url` = `https://disk.tsumind.com/`, robots Sitemap host
  mới); `/phien-ban`, `/privacy`, `/khong-ton-tai` 301 về CHÍNH `disk.tsumind.com/.../`; `/latest.json` 404; `/tai-ve` 307 thêm `/` cùng host.
  `disk.tsudev.com`: đường hỏng 301 SANG `disk.tsumind.com`; tệp tĩnh còn 200 (canonical trỏ host mới) tới khi điều phối bật 301 toàn host.
  Tiêu chí mục 6 ĐẠT.
- **Ngoài phạm vi, ghi lại**: `/privacy` -> `/privacy/` rồi 404 (sẵn có) - Phase WEB1 mục 301 `/privacy` -> `/quyen-rieng-tu/`.
