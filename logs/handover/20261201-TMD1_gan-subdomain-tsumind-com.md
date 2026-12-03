# PHIẾU BÀN GIAO 20261201-TMD1 - Gắn tên miền `*.tsumind.com` cho repo `tsudisk`

- **Từ:** phiên `tsuswico` (01/12/2026, theo yêu cầu trực tiếp của chủ dự án)
- **Tới:** phiên agent của repo `tsudisk`
- **Trạng thái:** MỞ
- **Phiếu chủ (điều phối):** `~/projects/tsudev-standards/tsudev-standards/logs/handover/20261201-TMD1_hoan-thien-ten-mien-tsumind-com-va-subdomain-toan-he.md` - phiên `tsudev-standards` theo dõi, gắn chuyển hướng 301 và Access.
- **Liên quan:** phiếu `20261130-TM7_doi-ten-tsudev-tsumind.md` của repo này (mục B9), `.standards/docs/TSUMIND_MIGRATION.md`
  mục 3.1 + 4 (Giai đoạn A8: P1-T39, P1-T40) + 5 (Phase 5, 9).

## 0. Vì sao

Chủ dự án yêu cầu (01/12/2026) mỗi dự án **hoàn thiện tên miền `<nhãn>.tsumind.com`** của mình (D-15: cùng nhãn subdomain,
`*.tsudev.com` chỉ còn 301). Zone `tsumind.com` đã active (NS Cloudflare, Email Routing, TLS Full strict, WAF) nhưng **chưa có bản
ghi web nào** - không ai gắn thì mục B9 của phiếu TM7 kẹt mãi ở điều kiện "host mới trả 200".

## 1. Tên miền của repo này (kiểm kê API + DoH 01/12/2026)

| Host cũ | Host mới | Loại tài nguyên | Cấu hình |
| --- | --- | --- | --- |
| `disk.tsudev.com` | `disk.tsumind.com` | Worker custom domain `tsudisk` | `website/wrangler.jsonc` |

## 2. Việc cần làm

> **Chế độ 6b (phiếu chủ):** phiên điều phối có thể đã gắn hộ domain bằng API. Kiểm trước: `curl -sI https://<host>.tsumind.com`.
> Nếu đã gắn: bỏ bước gắn, nhưng **BẮT BUỘC** thêm dòng custom domain mới vào wrangler/cấu hình Pages của repo TRƯỚC lần deploy kế
> (deploy từ cấu hình cũ có thể gỡ domain vừa gắn), rồi làm tiếp các bước còn lại.

- [ ] **Gắn song song** tên miền mới cạnh tên cũ (KHÔNG xoá tên cũ):
  - Worker: thêm `{ "pattern": "<host>.tsumind.com", "custom_domain": true }` vào `routes` cạnh dòng cũ trong wrangler (wrangler tự tạo
    DNS + chứng chỉ; zone `tsumind.com` cùng tài khoản Cloudflare - đã đo).
  - Pages: thêm custom domain `<host>.tsumind.com` vào dự án Pages (API `pages/projects/<tên>/domains` hoặc dashboard); ghi tên dự án
    Pages + cách gắn vào tài liệu triển khai của repo để lần sau không phải dò.
  - R2: *Bucket → Settings → Custom Domains*.
- [ ] **Deploy bằng token của dự án** (`~/.config/tsumind/<repo>-cloudflare.env`, `KEY=VALUE`, 600) qua script deploy có bước kiểm chỉ-đọc.
  KHÔNG `wrangler login`/`logout`, không dùng phiên OAuth chung. Chưa có token/thiếu quyền ⇒ ghi việc 👤 vào `logs/STATE.md` với đúng
  quyền cần (`Workers Scripts:Edit` + `Workers Routes:Edit` trên zone `tsumind.com`, hoặc `Cloudflare Pages:Edit`) rồi làm phần mã trước.
- [ ] **Kiểm (P1-T40):** `curl -sI https://<host>.tsumind.com` trả **cùng mã** với host cũ, chứng chỉ khớp tên, có header bảo mật
  (HSTS do zone quyết - không tự thêm `preload`); nội dung trang giống host cũ.
- [ ] **Ứng dụng nhận cả hai tên** (giữ tên cũ tới TM11, gắn `TMNC-EXCEPTION`): CSP, CORS, OAuth redirect, danh sách host tin cậy,
  origin WebSocket/WebAuthn nếu có.
- [ ] **Bật B9** (phiếu TM7 của repo): canonical, `og:url`, `sitemap.xml`, `robots.txt`, link trong app/README/manifest đổi sang host mới
  qua MỘT chỗ cấu hình. Tên cũ vẫn phục vụ được.
- [ ] **Danh sách miễn trừ 301**: liệt kê mọi tiền tố đường mà bản app ĐÃ CÀI còn gọi vào host cũ (updater, API, tải tệp, kho gói).
  Phiên điều phối dùng danh sách này khi bật 301 `tsudev.com` → `tsumind.com` (TM10). Không có thì ghi "không có".
- [ ] Điền mục 5, nhắn phiên `tsudev-standards` (ListAgents → SendMessage; không có phiên thì để phiếu, phiên điều phối đo định kỳ).

## 3. KHÔNG được làm

- Không gỡ custom domain/route `*.tsudev.com`, không tự đặt 301 trên `tsudev.com` (phiên điều phối làm ở TM10 qua `tsumind-infra`).
- Không sửa bản ghi DNS/rule zone `tsumind.com` bằng tay hay từ repo này (IaC ở `tsumind-infra`); cần rule zone ⇒ nhắn phiên điều phối.
- Không gắn host nằm sau Cloudflare Access trước khi phiên điều phối xác nhận hostname mới đã vào ứng dụng Access.
- Không in/ghi giá trị token; không tạo/xoay token nền tảng. Không đổi tên repo/org; tên `tsudev*` cũ vẫn bất khả xâm phạm.

## 4. Tiêu chí nghiệm thu

- [ ] Mọi host mục 1: `curl -sI https://<host>.tsumind.com` = mã như host cũ, chứng chỉ hợp lệ - dán bảng đo vào mục 5.
- [ ] Host cũ `*.tsudev.com` vẫn chạy như trước.
- [ ] Build/test/cổng kiểm của repo xanh; `check-naming.sh` không báo tên mới sai.
- [ ] Mục B9 phiếu TM7 đánh dấu xong (hoặc ghi lý do chờ); danh sách miễn trừ 301 đã gửi.

## 5. Kết quả xử lý (agent repo `tsudisk` điền)

- 03/12/2026 (phiên 21): `website/wrangler.jsonc` khai đủ `disk.tsumind.com` + `disk.tsudev.com` (`TMNC-EXCEPTION`), `account_id` ghim;
  script `website/scripts/deploy.sh` (token tầng 1 `cloudflare-tsumind-workers.env`, `--kiem` chỉ đọc). #100 (`650e313`), deploy
  `deploy-2026.12.03.1` (Worker version `b17037d9`).
- Đo P1-T40 (03/12/2026): 

  | Host | Mã | Chứng chỉ | Header (HSTS, CSP, nosniff, Referrer, Permissions) | Nội dung |
  | --- | --- | --- | --- | --- |
  | disk.tsumind.com | 200 | `DNS:disk.tsumind.com` | đủ | SHA-256 trang chủ trùng host cũ |
  | disk.tsudev.com | 200 (như trước) | `DNS:disk.tsudev.com` | đủ | - |

  `tsumind-infra/scripts/check-hosts.sh disk`: ĐẠT.
- Lưu ý cho phiên điều phối: header HSTS do Worker của repo này trả, CÓ `preload` (từ trước TMD1). Phiếu nói "HSTS do zone quyết - không
  tự thêm preload": không gỡ ngay (hạ HSTS là thay đổi bảo mật) - xin phiên điều phối chốt; repo sẽ làm theo ở Phase TM7b.
- **Danh sách miễn trừ 301** (đường bản ĐÃ CÀI còn gọi host cũ):
  - `tsudev.com/.well-known/tsudev/versions.json` + `.sig` - cổng phiên bản (E1) của mọi bản >= 26.11.2701. **BẮT BUỘC miễn trừ** (hoặc
    301 giữ nguyên nội dung + chữ ký: HttpClient .NET theo 301 cho GET, nhưng không đổi được hành vi bản cũ nếu lỗi).
  - `tsudev.com/oidc/auth`, `/oidc/token` (POST - 301 làm gãy), `/oidc/jwks`, `/api/me/entitlements` - đăng nhập Pro của bản đã phát hành
    (sẽ bỏ ở Phase NB1 theo ADR-0008, nhưng bản cũ còn gọi).
  - `disk.tsudev.com/*` (trang chủ, `/ban-quyen/` trong manifest winget cũ): chỉ liên kết mở bằng trình duyệt ⇒ 301 an toàn.
- B9 TM7 (đổi canonical/og:url/sitemap sang host mới qua một chỗ cấu hình): Phase TM7b trong `docs/PLAN.md` (host mới đã 200).
- **Trạng thái**: phần gắn tên miền XONG; B9 chuyển Phase TM7b.


## Ghi chú phiên điều phối (01/12/2026, TMD1)

- Host `*.tsumind.com` của repo này là Worker ⇒ phiên điều phối KHÔNG gắn hộ qua API (lần deploy kế sẽ gỡ). Repo tự thêm vào `routes` rồi deploy; báo phiên điều phối host + mã curl + danh sách đường miễn 301.
- **Đã thử thực tế (Worker tạm, wrangler 4.160):** config CÓ `routes` ⇒ `wrangler deploy` ĐỒNG BỘ ĐÈ custom domain: host nào không khai trong `routes` bị GỠ. Khai ĐỦ host cũ + host mới trong cùng một lần deploy; đừng gắn qua API/dashboard rồi deploy từ config thiếu (AKB `tsumind-infra#LES-20261201-0910-9f92`).
Kiểm: `~/projects/tsumind-infra/scripts/check-hosts.sh <nhãn>` (mã giống host cũ, chứng chỉ, 4 header).
