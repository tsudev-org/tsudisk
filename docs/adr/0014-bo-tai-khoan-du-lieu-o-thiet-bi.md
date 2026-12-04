# ADR-0014: Bỏ tài khoản - dữ liệu tuyệt đối ở thiết bị, cổng phiên bản không cần đăng nhập, Pro bằng mã kích hoạt `.tsulic`

- **Trạng thái**: Chấp nhận - 04/12/2026 (chủ dự án ủy quyền agent tự chọn phương án tối ưu; Phase NB1 trong `docs/PLAN.md`)
- **Thay thế**: ADR-0007 mục 4 (nguồn quyền lợi = phiên đăng nhập) và mọi phần đăng nhập/OIDC/DPoP; ADR-0012 điều kiện "chỉ kiểm khi đã
  đăng nhập" + mục khoá thiết bị/DPoP. GIỮ: ADR-0007 mục 1-3 (bản miễn phí đủ tính năng, CLI chỉ in, nhắc gia hạn), ADR-0012 phần bản kê
  ký Ed25519, khoá bản cũ, modal `UpdateRequiredWindow`, `xuat-du-lieu`.
- **Căn cứ**: bộ quy ước ADR-0008 (ĐÃ CHẤP NHẬN 02/12/2026, D-NB1 "Tuyệt đối - chỉ kiểm phiên bản"), phiếu `20261202-NB1R`; quyết định
  chủ dự án 03/12/2026 "cổng phiên bản KHÔNG cần đăng nhập" (PLAN NB1); phiếu HD-0007 B8/DL1 (thư mục `tsudev` → `tsumind`).

## 1. Bối cảnh

Bản 26.11.2202 → 26.11.2702 (đã phát hành) có đăng nhập tài khoản TsuMIND tuỳ chọn để nhận quyền lợi Pro; bản 26.11.2701 thêm khoá thiết
bị (TPM/DPoP) và cổng phiên bản chỉ chạy khi đã đăng nhập. ADR-0008 của bộ quy ước cấm tài khoản/đăng nhập, mã cài đặt gửi đi, chứng thực
gửi máy chủ; chỉ cho mạng E1-E5.

### 1.1. Kiểm kê đường mạng (đo trên mã 04/12/2026, nhánh `main` `f46d3e2`)

| # | Đường | Ở đâu | Gửi gì | Phân loại ADR-0008 | Xử lý |
| --- | --- | --- | --- | --- | --- |
| N1 | OIDC đăng nhập: trình duyệt + vòng lặp `127.0.0.1` (PKCE) → `tsumind.com/oidc/auth`, `/token` | `ProAccount`, `AuthorizationRequest`, `LoopbackReceiver`, CLI `dang-nhap`, GUI `AccountWindow` | mã ủy quyền, DPoP proof | Cấm (2.2) | GỠ |
| N2 | Làm mới + thu hồi token `tsumind.com/oidc/token`, `/token/revocation` | `ProAccount`, `ProHttp` | refresh token, DPoP | Cấm | GỠ |
| N3 | Khoá công khai `tsumind.com/oidc/jwks`, discovery | `JwksKeySet`, `ProHttp` | - | Cấm (chỉ phục vụ N1-N4) | GỠ |
| N4 | Quyền lợi `tsumind.com/api/me/entitlements` | `ProAccount`, `ProHook` | access token, `X-Tsu-Installation`, `X-Tsu-App` | Cấm | GỠ |
| N5 | Bản kê phiên bản `tsumind.com/.well-known/tsudev/versions.json` + `.sig` (+ `versions-jwks.json`) | `HttpVersionSource`, `CliGate`, `GuiGate` | chỉ User-Agent | **E1** | GIỮ, bỏ điều kiện đăng nhập, thêm `X-Tsu-App` đúng khuôn E1 |
| N6 | Mở trình duyệt: `disk.tsumind.com`, `github.com/tsumind-org/tsudisk/releases/latest`, `tsumind.com/pro`, `/privacy`, `/terms`, `id.tsumind.com/settings/security`, `aka.ms` (mbr2gpt) | `ProductLinks`, `ProContract`, GUI | không kèm dữ liệu người dùng | Hành động người dùng (được phép) | GIỮ trang tĩnh; GỠ `id.tsumind.com`, `chinh-sach-thanh-toan` gắn tài khoản |
| N7 | Khoá thiết bị TPM/CNG + chữ ký DPoP | `DpopKeyStore`, `Dpop` | (gửi trong N1-N4) | Cấm (chứng thực gửi máy chủ) | GỠ + xoá khoá đã tạo |
| - | Công cụ Windows (`mbr2gpt`, `reagentc`, `chkdsk`, `diskpart`...) | `SystemTools` | cục bộ | không mạng | giữ |
| - | Website `disk.tsumind.com` | `website/` | trang tĩnh, CSP `connect-src 'self'` | website sản phẩm | giữ; khai `docs.sigstore.dev` là liên kết tài liệu |

Không có telemetry, báo lỗi qua mạng, SDK bên thứ ba có mạng, phông/CDN tải lúc chạy, cấu hình từ xa. Cổng tĩnh
`check-network-egress.sh` với tệp khai nháp: 1 vi phạm (`website/src/pages/tai-ve.astro:99` liên kết `docs.sigstore.dev`). Cổng tĩnh KHÔNG
thấy N1-N4 vì cùng máy chủ `tsumind.com` với E1 - phải gỡ bằng mã + test, không trông vào cổng.

Dữ liệu trên máy do phần tài khoản tạo, ở `%LOCALAPPDATA%\tsudev\tsudisk\`: tệp phiên (`*.dpapi` = refresh token, khoá DPoP),
`session.lock`, trạng thái nhắc Pro, `installation-id`, bộ đệm bản kê `versions\`; khoá TPM/CNG đã lưu bền.

## 2. Quyết định

1. **Gỡ toàn bộ tài khoản**: N1-N4, N7. Xoá lệnh `dang-nhap`, `dang-xuat`, `tai-khoan`, `xoa-tai-khoan` (+ bí danh `login`, `logout`,
   `account`) và cửa sổ GUI Tài khoản; xoá `ProAccount`, `ProAccountStore`, `ProHttp`, `AuthorizationRequest`, `LoopbackReceiver`,
   `IdTokenValidator`, `Dpop`, `DpopKeyStore`, `InstallationId`, `JwksKeySet`, `EntitlementVerifier` (ES256) và hằng OIDC trong
   `ProContract`. Gõ lệnh cũ ⇒ báo một dòng "TsuDisk không còn tài khoản - dữ liệu chỉ ở máy bạn" + mã thoát 2 (không lỗi khó hiểu).
2. **Dọn dấu vết một lần** ở lần chạy đầu của bản mới (CLI hoặc GUI): xoá tệp phiên `*.dpapi`, `session.lock`, `installation-id`, trạng thái
   Pro cũ trong `%LOCALAPPDATA%\tsudev\tsudisk\`, xoá khoá CNG/TPM đã lưu bền của TsuDisk; thư mục rỗng thì xoá luôn. Đây là bí mật không
   còn dùng - giữ lại chỉ thêm rủi ro. KHÔNG gửi thu hồi token lên máy chủ (đó là một lượt mạng ngoài E1); token hết hạn tự nhiên và máy
   chủ xoá tài khoản theo mục 2.6. Lỗi dọn ⇒ bỏ qua, không chặn lệnh.
3. **Thư mục dữ liệu mới** `%LOCALAPPDATA%\tsumind\tsudisk\` (HD-0007 B8/DL1): chỉ còn bộ đệm bản kê `versions\` và tệp giấy phép
   `.tsulic` (mục 2.5). Bộ đệm bản kê tái tạo được ⇒ không chép từ thư mục cũ; thư mục cũ chỉ bị dọn theo điểm 2.
4. **Cổng phiên bản cho MỌI bản đã cài, không cần đăng nhập** (E1): GET bản kê có chữ ký lúc chạy lệnh (CLI, trừ `phien-ban`, `tro-giup`,
   `xuat-du-lieu`) và lúc mở + chu kỳ `GuiGateSchedule` (GUI). Header DUY NHẤT ngoài User-Agent chung: `X-Tsu-App: tsudisk/<phiên bản>/<kênh>`
   (khuôn hiện có; sai khuôn ⇒ không gửi). Không cookie, token, mã cài đặt, ngôn ngữ, múi giờ; `AllowAutoRedirect = false`; giới hạn byte;
   hết giờ ngắn (`VersionGate.FetchTimeout`). Có bản bắt buộc mới hơn ⇒ modal `UpdateRequiredWindow` (GUI) / mã thoát 6 (CLI). Không có
   mạng, bản kê lỗi, sai chữ ký, hết giờ ⇒ **chạy bình thường, không khoá** (dữ liệu ở thiết bị). Bộ đệm bản kê ĐÃ kiểm chữ ký dùng khi
   mất mạng như ADR-0012 mục 5.
5. **Pro = mã kích hoạt ngoại tuyến `.tsulic`** (ADR-0008 mục 2.4): lệnh `kich-hoat <tệp|chuỗi>` + nút "Nhập mã kích hoạt" ở cửa sổ
   Giới thiệu (chọn tệp hoặc dán chuỗi). Kiểm **ngoại tuyến**: JSON chuẩn hoá + Ed25519, `kid` = `tsu-lic-<năm>` trong tập khoá công
   khai ghim lúc dựng, `product` ∈ {`tsudisk`, `*`}, `kind` ∈ {`pro`, `donor`}, `pro_until` > bây giờ, giới hạn kích thước, từ chối trường lạ
   chứa định danh. `lic_id` nằm trong `revoked_lic` của bản kê đã kiểm ⇒ coi như không có Pro (không mạng thêm). Lưu bản sao tệp đã kiểm
   vào thư mục ở điểm 3; xoá được bằng `kich-hoat --go`. `ProRenewal` giữ nguyên hành vi, đọc `pro_until` từ `.tsulic`. Không có khoá
   công khai `tsu-lic-*` được ghim ⇒ mọi mã bị từ chối (fail-closed) - **khoá do chủ dự án cấp**, agent không tạo (khoá ký phát hành).
   Test dùng khoá test sinh trong test, không ghim vào bản phát hành.
6. **Máy chủ** (repo `tsumind-org/tsumind`, không sửa ở đây): ngừng nhận đăng nhập của client `tsudisk`, thông báo trước + cho xuất + xoá
   dữ liệu tài khoản theo Luật 91/2025/QH15, ghi nhật ký xoá; người đã mua Pro theo tài khoản ⇒ chủ dự án cấp `.tsulic` giữ `pro_until`.
   Repo này gửi phiếu cho repo đó. Bản gỡ hiện **một lần** thông báo (CLI in một dòng, GUI thanh thông báo) "Tài khoản TsuMIND không còn
   dùng trong TsuDisk; xem disk.tsumind.com/quyen-rieng-tu" - không mời đăng nhập/mua Pro.
7. **Khai và kiểm**: `network-egress.json` ở gốc (`update_hosts` = `tsumind.com`, `github.com`, `objects.githubusercontent.com`;
   `allow_open_in_browser` các trang tĩnh ở N6 + `docs.sigstore.dev`); `check-network-egress.sh` chạy trong `check-standards`/CI; test
   đơn vị "không đăng nhập vẫn kiểm" + "mạng lỗi không khoá"; test kiến trúc: không còn kiểu/hằng OIDC/DPoP trong assembly; E2E chế độ máy
   bay (chặn mạng tiến trình ⇒ đủ thao tác đĩa trên VHDX, 0 lượt mạng thành công); đo proxy trước phát hành: chỉ hai GET bản kê.
8. **Phát hành**: phần "Chưa phát hành" của CHANGELOG về cửa sổ Tài khoản + `xoa-tai-khoan` bị gỡ trước khi phát hành (chưa ai dùng).
   `/quyen-rieng-tu` + `PRIVACY.md`: "TsuDisk không thu thập, không gửi dữ liệu người dùng; mạng chỉ để kiểm phiên bản và tải cập nhật".

## 3. Phương án đã cân nhắc

| Phương án | Vì sao không chọn |
| --- | --- |
| Giữ đăng nhập tuỳ chọn, mặc định tắt | Trái ADR-0008 2.2 (cấm tài khoản kể cả tuỳ chọn); cổng NB1R không đóng |
| Cổng phiên bản vẫn chỉ khi đăng nhập | Bỏ tài khoản thì cổng không bao giờ chạy ⇒ mất khoá bản cũ (Q-I1); chủ dự án đã chốt 03/12 kiểm cho mọi bản |
| Mất mạng ⇒ khoá cho tới khi kiểm được | Trái "dữ liệu ở thiết bị" và quyết định 03/12; công cụ đĩa phải chạy được ngoại tuyến (máy cứu hộ) |
| Microsoft Store add-on cho Pro (E3) | TsuDisk phân phối qua GitHub/winget/Scoop, chưa lên Store; `.tsulic` là kênh chuẩn ngoài cửa hàng |
| Gọi thu hồi token khi dọn | Thêm một lượt mạng ngoài E1 gửi bí mật; máy chủ xoá tài khoản là đủ |

## 4. Hệ quả

- Tốt: bề mặt tấn công giảm mạnh (bỏ vòng lặp HTTP cục bộ, token, khoá thiết bị, ~1 800 dòng mã Pro/OIDC); hạng C "ngoại tuyến" đúng
  nghĩa; cổng phiên bản bảo vệ cả người chưa từng đăng nhập.
- Đổi: mọi bản đã cài của bản gỡ trở đi gửi một GET bản kê mỗi lần chạy lệnh / mở GUI khi có mạng (trước đây chỉ người đã đăng nhập). Được
  ADR-0008 E1 cho phép; nêu rõ ở `/quyen-rieng-tu`.
- Chấp nhận: mã `.tsulic` có thể bị chia sẻ (ADR-0008 2.4); Pro chỉ là huy hiệu/ủng hộ.
- Việc của chủ dự án (👤): duyệt ADR này; cấp khoá công khai `tsu-lic-<năm>` để ghim; cấp `.tsulic` cho người đã mua Pro; repo `tsumind`
  xoá tài khoản theo mục 2.6.

## 5. Kiểm chứng

- `dotnet test` xanh, gồm test mới ở mục 2.7; `check-network-egress.sh` đạt; `check-naming` đạt.
- E2E VHDX + E2E chế độ máy bay xanh trên CI Windows.
- Đo proxy: một lần chạy `tsudisk danh-sach` khi có mạng ⇒ đúng 2 yêu cầu GET tới `tsumind.com/.well-known/tsudev/versions.json(.sig)`,
  không header ngoài User-Agent + `X-Tsu-App`; khi rút mạng ⇒ lệnh chạy xong, mã thoát 0.
- Phiếu NB1R ĐÓNG, mục Kết quả có bảng 1.1.
