# ARCHITECTURE - TsuDisk

> Bắt buộc theo `.standards/docs/PROJECT_STRUCTURE.md` và `.standards/docs/LANGUAGE_SELECTION.md` mục 6. Quyết định
> lớn có ADR riêng trong [`adr/`](adr/).

## 1. Tech Stack

| Thành phần | Chọn | Mức ở `LANGUAGE_SELECTION.md` | Lý do |
| --- | --- | --- | --- |
| Lõi + CLI | C# / .NET 10 LTS | ⭐ "Ứng dụng Windows" | API lưu trữ của Windows (Storage Management API qua WMI) dùng trực tiếp từ .NET; an toàn bộ nhớ; cùng stack với TsuSwico, TsuFiles |
| Giao diện (giai đoạn 2) | WPF trên .NET 10 | ⭐ | Bản đồ đĩa trực quan kiểu Disk Management, chỉ cần Windows |
| Website | Astro (trang tĩnh, TypeScript) | ✅ JS thuần cho trang tĩnh / TS | Cùng khung với swico.tsumind.com, files.tsumind.com |
| Hạ tầng web | Cloudflare Workers Static Assets | `FREE_TIER_STACK.md` | 0 đồng; Custom Domain tự tạo DNS + chứng chỉ |

**Phương án đã cân nhắc** (chi tiết [`adr/0001-chon-nen-tang.md`](adr/0001-chon-nen-tang.md)):

- *Rust (Tauri)*: an toàn bộ nhớ ngang C#, nhưng Storage Management API là COM/WMI - hệ sinh thái Rust phải tự bọc
  nhiều hơn; giao diện web trong Tauri không mang lại lợi ích cho công cụ chỉ chạy trên Windows.
- *PowerShell thuần* (như `extend-c.ps1` bản đầu): nhanh, nhưng không kiểm thử đơn vị được logic lập kế hoạch, khó
  phân phối, khó bảo đảm bất biến.
- *C++ + VDS/IOCTL trực tiếp*: VDS đã bị Microsoft đánh dấu lỗi thời từ Windows 8; IOCTL ghi bảng phân vùng trực
  tiếp bỏ qua mọi kiểm tra của hệ thống - rủi ro không cần thiết.

## 2. Mô hình: Ports & Adapters

| Tầng | Thư mục | Nền tảng | Test trên Linux |
| --- | --- | --- | --- |
| Nghiệp vụ thuần | `src/TsuDisk.Core/` | `net10.0` | ✅ test đơn vị + FakeBackend tiêm lỗi |
| Adapter hệ thống | `src/TsuDisk.Windows/` | `net10.0-windows10.0.17763.0` | ❌ - E2E VHDX trên Windows |
| Điểm vào | `src/TsuDisk.Cli/` | `net10.0-windows10.0.17763.0` | ❌ - E2E VHDX trên Windows |
| Giao diện (ADR-0008; ghi duy nhất: đổi tên, ADR-0009) | `src/TsuDisk.Gui/` | `net10.0-windows10.0.17763.0` (WPF) | Build ✅; chạy ❌ - CI Windows chụp Sáng/Tối (chỉ tiếng Việt, ADR-0021) |

`TsuDisk.Core` gồm:

| Thư mục | Trách nhiệm |
| --- | --- |
| `Model/` | `DiskInfo`, `PartitionInfo`, `DiskLayout` (chia đoạn, tìm vùng trống), bảng GUID/byte loại phân vùng, `WinReStatus` + bộ phân tích `reagentc /info` |
| `Planning/` | `ExtendPlanner` (lập kế hoạch), `LayoutAnalyzer` (vùng trống nào gộp được vào đâu), `Plan`/`PlanStep`/`Refusal` |
| `Safety/` | `LayoutSimulator` (chạy kế hoạch trên mô hình), `SafetyGuard` (bất biến), `LayoutFingerprint` |
| `Execution/` | `IDiskBackend` (cổng ra hệ điều hành), `PlanRunner` (chạy + kiểm từng bước + hoàn tác), `RunJournal`, `RecoveryAdvisor` |
| `Scripts/` | `DiskpartScript` - kịch bản diskpart sinh thuần, test từng dòng |
| `Serialization/` | JSON sinh lúc biên dịch (an toàn khi cắt tỉa) |
| `Presentation/` | Phần test được của giao diện: gộp token, chọn giao diện Sáng/Tối, phân trang, khối bản đồ đĩa, chữ mô tả kế hoạch (CLI dùng chung) |

## 3. Luật bất di bất dịch

| Luật | Vì sao |
| --- | --- |
| Logic quyết định (chạm phân vùng nào, kích thước bao nhiêu, bước nào, hoàn tác ra sao) **chỉ nằm trong Core** | Test được trên Linux bằng `FakeBackend` có tiêm lỗi |
| Adapter Windows **không quyết định gì**: chỉ đọc, hoặc thực hiện đúng một thao tác Core yêu cầu | Một chỗ duy nhất để rà soát bảo mật |
| Mọi bước ghi đĩa phải có trong `LayoutSimulator` và qua `SafetyGuard.CheckPlan` | Không có bước ghi "ngoài sổ" |
| Danh tính phân vùng là **offset**, không phải số thứ tự | Số thứ tự đổi được (MBR, tạo/xóa) - offset thì không |
| Công cụ hệ thống: đường dẫn tuyệt đối System32, `ArgumentList`, không shell | Chống chiếm quyền thực thi khi chạy với quyền quản trị |
| Không mã mạng trong ứng dụng | Hạng C; không có kênh cập nhật để bị chiếm |
| Không bật `PublishTrimmed`/NativeAOT | `System.Management` dùng COM/reflection - TsuSwico đã mất dữ liệu WMI âm thầm vì cắt tỉa |

## 4. Luồng `tsudisk mo-rong C:`

```
ListDisks/ReadLayout ──> ExtendPlanner.Plan ──> LayoutSimulator ──> SafetyGuard.CheckPlan ──> in kế hoạch
                                                                                              │ xác nhận
PlanRunner.Run: fingerprint ─> [Scan] ─> [Backup] ─> [DisableWinRe] ─> [Delete Recovery]* ─> [Extend]* ─> [Create Recovery]* ─> [EnableWinRe] ─> [Verify]
                 (* kiểm lại tiền điều kiện trên bố cục đọc mới; mỗi chuyển trạng thái ghi journal.json)
lỗi ở bước k ─> chạy bước bù (ngược) ─> RolledBack | NeedsAttention ─> RecoveryAdvisor
```

Vì sao từng bước như vậy: [`adr/0002-mo-hinh-ke-hoach-an-toan.md`](adr/0002-mo-hinh-ke-hoach-an-toan.md).

## 5. Phân loại dữ liệu

**D1 - Nội bộ kỹ thuật** (`SECURITY_BASELINE.md` mục 2): tên thiết bị đĩa, bố cục phân vùng, chữ cái ổ, nhãn ổ. Không
có dữ liệu cá nhân, không đọc nội dung tệp. Lưu cục bộ ở `%ProgramData%\TsuDisk\nhat-ky`, không truyền đi.

## 6. Hạn mức 0 đồng đang dùng

| Dịch vụ | Dùng cho | Hạn mức miễn phí | Mức dùng dự kiến |
| --- | --- | --- | --- |
| GitHub (repo công khai) | Mã, CI Linux + Windows, Releases | Phút CI không giới hạn cho repo công khai | ~10 phút/PR |
| Cloudflare Workers Static Assets | disk.tsumind.com (+ disk.tsudev.com tới TM11) | Tệp tĩnh không giới hạn yêu cầu | Nhỏ |

## 7. Ràng buộc bên ngoài

| Ràng buộc | Hệ quả |
| --- | --- |
| Ký số qua SignPath Foundation (D5 của hệ sinh thái) | Repo công khai + Apache-2.0 |
| Máy dev là Linux + WSL | Test đơn vị chạy trên Linux; E2E chạy trên Windows của máy dev (UAC) và CI `windows-latest` |
| Ghi đĩa cần quyền quản trị | Manifest `asInvoker`; lệnh ghi tự kiểm quyền và báo rõ, không tự nâng quyền ngầm |

## 8. Nền tảng (ADR-0009 bộ quy ước, `LANGUAGE_SELECTION.md` 5.3)

Loại sản phẩm: **chỉ Windows** (công cụ quản lý phân vùng gọi Storage Management API của Windows). Thứ tự: **Website → Windows**.

| Nền tảng | Trạng thái | Ghi chú |
| --- | --- | --- |
| Website `disk.tsumind.com` | ✅ Có (từ 16/11/2026; host `disk.tsumind.com` từ 03/12/2026) | Mục 9 |
| Windows 10 1809+ / 11 x64 | ✅ Đã phát hành (26.11.2702), **chưa đạt cổng "hoàn thiện"** | Còn thiếu ở dưới |
| Android, iOS | Không áp dụng | Điện thoại không cho ứng dụng quản lý phân vùng ổ đĩa; không có lõi tương ứng để chuyển |
| Linux, macOS | Tạm dừng - chờ chủ dự án ấn định | Chưa từng phát hành; lõi `TsuDisk.Core` build + test được trên Linux (CI), không có backend đĩa. Không job dựng/đóng gói (cổng 5g) |

Cổng Windows "hoàn thiện" (5.3 điểm 3 + bảng "Chỉ Windows"), trạng thái 03/12/2026:

- [x] Release GitHub ổn định, SHA256SUMS + Sigstore + attestation, `.exe` một tệp (bản di động).
- [x] Scoop `tsumind-org/scoop-bucket` (tự nâng phiên bản qua `kenh-phat-hanh.yml`).
- [ ] winget: `winget-pkgs` #489979/#490479/#490487 chờ moderator.
- [ ] Cổng phiên bản theo `APP_INTEGRITY.md` 8.1 khai bằng `app-integrity.json` + `network-egress.json` đạt `check-network-egress.sh` -
      Phase NB1 (bỏ tài khoản, cổng phiên bản không cần đăng nhập - chủ dự án chốt 03/12/2026).
- [ ] Tệp cài `.exe` theo người dùng + ký Authenticode - giai đoạn 3 (SignPath, D5).

Ngày đạt cổng Windows: _chưa đạt_ (ghi DD/MM/YYYY khi đủ các ô trên). Lịch nền tảng (ADR-0009): chưa có - không tự chọn ngày.

## 9. Website sản phẩm (`PRODUCT_POLICY.md` 5.1)

- **Host**: `disk.tsumind.com` (chuẩn, canonical từ 04/12/2026, LO-0006); `disk.tsudev.com` song song tới TM11. Astro tĩnh trên
  Cloudflare Workers Static Assets (`website/wrangler.jsonc`, `account_id` ghim), deploy `npm run deploy` (token tầng 1).
- **Kiểu hero**: *bảng thao tác dòng lệnh* - tiêu đề một câu + bảng "Bắt đầu trong 3 bước" mỗi bước có nút/lệnh thật, nằm trên hoạ
  tiết chữ ký `khoi-phan-vung` (thanh chia phân vùng SVG tĩnh); từ 1024px ảnh GUI Sáng/Tối (cắt phần bản đồ đĩa, khung tỉ lệ cố định)
  đứng cạnh bảng, màn hẹp xếp xuống dưới. Không thiết bị đặt nghiêng.
- **Thứ tự khối trang chủ**: hero bảng thao tác → "Một lần chạy thật" (bản ghi terminal của `ke-hoach C:`) → "Làm được gì" (lưới thẻ,
  hoạ tiết nền theo thể loại) → "An toàn trước hết" (4 cam kết) → "Câu hỏi thường gặp" (`<details>` không JS, nguồn README) → "Nền tảng" (trạng thái 3 nhóm + lệnh Scoop có nút sao chép + tải
  `.exe`) → chân trang (pháp lý + khối hệ sinh thái).
- **Điểm nhấn riêng**: bản ghi terminal thật thay ảnh minh hoạ; màu nhấn `disk`; trang `/an-toan/` giải thích bất biến an toàn.

Đối chiếu khối bắt buộc (5.1 điểm 4) và kỹ thuật (điểm 5), 03/12/2026:

| Yêu cầu | Trạng thái |
| --- | --- |
| Hero có hình | ✅ ảnh GUI Sáng/Tối cạnh bảng thao tác (WEB1), `check:toc-do` đạt |
| Tính năng · bảo mật/quyền riêng tư (`/an-toan/`, `/quyen-rieng-tu/`, `/security/`) · nhật ký (`/nhat-ky/`) · `/dieu-khoan/` · hệ sinh thái | ✅ |
| Nền tảng + tải về, nút sao chép | ✅ Scoop; winget sẵn sàng sau cờ `website/goi-cai.mjs` `WINGET_DA_DUYET` (bật khi winget-pkgs gộp, `check-dist` giữ khớp) |
| Câu hỏi thường gặp | ✅ `<details>` không JS, một nguồn: README mục "Câu hỏi thường gặp" (+ JSON-LD `FAQPage`) |
| Ngân sách tốc độ, CSP/HSTS/`nosniff`/`frame-ancestors`, `canonical`, `/og-image.png`, `sitemap.xml` | ✅ (`check-dist`, `check-toc-do`) |
| JSON-LD `SoftwareApplication` | ✅ trang chủ + `/tai-ve/` (`components/JsonLd.astro`, chuỗi thoát `<`/`>`/`&`) |
| Ngôn ngữ (`hreflang`) | ✅ chỉ tiếng Việt theo ADR-0021 (bộ quy ước 13.37.0, phiếu HD-0018): `lang="vi"`, không `hreflang`, `/en/*` 301 về trang tiếng Việt (`worker/chuan-hoa-url.mjs` 4c); `check-dist` giữ |
| Đường dẫn `/privacy`, `/terms`, `/download`, `/changelog` | ✅ 301 -> `/quyen-rieng-tu/`, `/dieu-khoan/`, `/tai-ve/`, `/nhat-ky/` (`worker/chuan-hoa-url.mjs` `BI_DANH`, có test) |

## 10. Đối chiếu `LANGUAGE_SELECTION.md` 5.2 (03/12/2026)

| Quy tắc | Trạng thái |
| --- | --- |
| 1. Kiểu tĩnh chặt | C# `Nullable=enable` (Directory.Build.props) ✅; website TypeScript: `tsconfig.json` kế thừa `astro/tsconfigs/strictest`, `astro check` chạy trong `npm run build` (CI) ✅ |
| 2. Mã đọc dữ liệu không tin cậy an toàn bộ nhớ + fuzz | C# ✅; bộ đọc GPT thô có fuzz cấu trúc `GptFuzzTests` (5000 vòng, seed cố định) + rác ngẫu nhiên ✅; MBR không tự phân tích (đọc qua Windows, `mbr2gpt`) |
| 3. Rust `forbid(unsafe_code)` | Không áp dụng (không có Rust) |
| 4. Cảnh báo = lỗi | `TreatWarningsAsErrors` + `EnforceCodeStyleInBuild` ✅; website: Phase WEB1 (cùng mục 1) |
| 5. Kiến trúc bảo mật | `docs/THREAT_MODEL.md` ✅; Ports & Adapters ✅; lockfile NuGet/npm, SBOM, Sigstore, attestation ✅ |
| 6. Định dạng mang phiên bản + thuật toán | `tsudisk-export/1` + `sha256` từng tệp ✅; JSON đầu ra mang `ToolVersion` ✅; không có định dạng/giao thức mật mã mới |
