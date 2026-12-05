# STATE.md - Trạng thái project

> Agent đọc file này ở đầu mỗi phiên và cập nhật ở cuối mỗi phiên.
> Quy trình: `.standards/docs/AGENT_PROTOCOL.md`.

> **Phiên kế tiếp**: WR1 XONG (PR #124, ADR-0015, phiếu WR1-DISK ĐÓNG). PR #125 gộp (HD-0029.tsudisk: ghim thêm khoá bản kê
> `tsu-versions-2026b`); phát hành bản kế để điền mục 7 phiếu HD-0029, rồi bản sau gỡ khoá cũ khi tsumind báo.
> HD-0018 (chỉ tiếng Việt) mã xong, PR chờ duyệt. NB1 chỉ còn chờ phiếu `tsumind` XD-0005 (máy chủ). Việc tiếp theo trong PLAN: TK1-0 (👤 token CI). HD-0025.tsudisk: còn chờ lượt Environment `packages`/`versions` kế tiếp để duyệt
> qua `duyet-moi-truong.py`. Câu hỏi giao diện chờ chủ dự án: GUI thêm ô gõ xác nhận ổ dưới 15% (ADR-0015 mục 7) hay giữ chặn + lệnh CLI.
> DD2/DD3 ĐÓNG (sự cố VHDX 27-28/11 do phiên điều phối khắc phục, phiếu WR1-DISK).

## Hàng đợi task (làm từ trên xuống)

- [ ] 👤 Cấp `.tsulic` (ký bằng khoá riêng `tsu-lic-2026` trên máy chủ dự án) cho người đã mua Pro theo tài khoản.
- [ ] Phiếu `tsumind` XD-0005 (MỞ, 05/12): máy chủ ngừng client OIDC `tsudisk`, thông báo + xoá dữ liệu tài khoản (không có phiên repo
      `tsumind` đang chạy để nhắn - phiếu là nguồn sự thật).
- [ ] HD-0019 (bộ quy ước, chủ dự án chốt phương án A 04/12/2026): URL website tiếng Anh thuật ngữ ngành (`/download/`, `/docs/`,
      `/changelog/`, `/privacy/`, `/terms/`, `/security/`, `/license/`) + bảng thuật ngữ giao diện. Chờ phiếu con khi bộ quy ước phát hành
      ⇒ PR riêng: đảo các 301 của WEB1, sửa liên kết trong exe/README/ADR-0014 (`/quyen-rieng-tu` → `/privacy/`). KHÔNG làm trước phiếu con.
- [ ] HD-0018 (ADR-0021, chỉ tiếng Việt): mã XONG 05/12 nhánh `refactor/i18n-chi-tieng-viet` (PR mở, chạm workflow ⇒ chủ dự án duyệt);
      gộp rồi phát hành cùng bản kế, điền số bản vào phiếu HD-0018 mục 5 rồi ĐÓNG. Lưu ý: PR winget-pkgs#497063 (26.11.2702) còn locale
      mặc định en-US - bản kế sinh manifest `vi-VN`.
- [ ] 👤 [OWNER] HD-0017 (bộ quy ước, xếp sau HD-0015/0016): khi phiên bộ quy ước gộp mẫu quyền mới, chạy MỘT dòng
      `! python3 ~/projects/tsudev-standards/tsudev-standards/scripts/agent-hooks/ap-mau-quyen.py --ghi` (attribution rỗng + hook chặn dấu
      vết AI + deny bổ sung). Agent không tự sửa `settings.json` (SECURITY_BASELINE 12.9, HD-0002).
- [ ] Đo lại SSL Labs + Observatory cho `disk.tsumind.com` rồi đổi `docs/security/trust.json` (website đã deploy 04/12, thẻ
      `deploy-2026.12.04.2`).
- [ ] HD-0007 còn lại: B8 (làm cùng NB1);  dòng bản quyền LICENSE/NOTICE còn `tsudev` (👤 tệp bản quyền, mục 21.2 cho giữ).
- [ ] 12 phiếu MỞ 03-04/12 chưa xử lý (đã commit vào `logs/handover/`): DP-0005/DP-0006
      (khoá ký, gói winget/Scoop tsumind - TM7b B10), DP-0003 (cập nhật một chạm), DP-0001 (sổ định danh), HD3/KN9R/XD1 (tự duyệt/gộp,
      PR tài khoản `cam`), HH1/HD4R/HD9R (kế hoạch huy hiệu), KN5R (một target x64), FM1 (phông Chivo Mono).
- [ ] 👤 Ổ C còn 37 GB (9%), VHDX WSL 262 GB. KHÔNG bật sparse hay thu nhỏ VHDX lúc này (trái `DISK_AND_WSL_SAFETY.md` D1, D2.3, D2.4).
      Cần ổ ngoài trống >= 300 GB để `wsl --export` trước, rồi mới bàn chuyển hoặc thu nhỏ VHDX.

- [ ] Sau khi phiên điều phối áp ruleset ADR-0011 (1 người duyệt): PR của agent cần `nguyentrangtinhsu` Approve theo ADR-0005 trước khi gộp;
      kiểm lại `gh-ra-quet.sh --cong` + cảnh báo #7/#11 tự đóng.
- [ ] Bản phát hành kế tiếp mang `quet-rac` + cửa sổ Tài khoản + `xoa-tai-khoan` (CHANGELOG "Chưa phát hành") - phát hành SAU Phase
      NB1 (bỏ tài khoản, cổng phiên bản không cần đăng nhập) để không phát hành rồi lại gỡ.
- [ ] 👤 Token CI Cloudflare cho Phase TK1-0 (Workers Scripts + Routes:Edit, Environment `production` chỉ `main`, hạn <= 30 ngày).
- [ ] winget-pkgs#497063 (`tsumind.TsuDisk` 26.11.2702, PR DUY NHẤT; CLA pass) chờ moderator ⇒ gộp thì đổi `WINGET_DA_DUYET = true` ở
      `website/goi-cai.mjs` + deploy website.
- [ ] Phase TM7b, NB1 (⚠ chủ dự án duyệt ADR-0014), WR1, WEB1, TK1-0 (👤 token CI) - `docs/PLAN.md`.
- [ ] 👤 GitHub Scorecard + 77 nhánh cũ trên remote (DD2, lệnh xoá bị chặn quyền).
- [ ] E2E GUI ca G6 (tạo exFAT trên ổ ảo) chập chờn: lần 1 ở #81; **lần 2 ở #99** (PR chỉ sửa tài liệu, run 45967653422,
      27/11 08:48 UTC): "Het 240s cho: nhat ky tao phan vung ket thuc" sau "go so dia 2 -> nut xac nhan bat". Run lỗi KHÔNG
      có artifact nhật ký ⇒ việc tiếp: `ci.yml` tải `--thu-muc-nhat-ky` + ảnh màn hình lên artifact khi E2E GUI đỏ
      (`if: failure()`), rồi điều tra (Format-Volume exFAT treo? hộp thoại?). AKB ISS-G6.
- [ ] Pro - đồng bộ: chờ .NET `TsuSync` (PRO-D3, repo tsusync) + chủ dự án duyệt phạm vi (ADR-0007 "Việc còn chờ").
- [ ] GUI tiếp (cần chủ dự án duyệt từng bước): thu nhỏ, xoá phân vùng theo rủi ro - mỗi cái ADR bổ sung +
      `AllowedOperations` + ca E2E GUI; màn Pro/Ủng hộ + hộp thoại nhắc gia hạn.
- [ ] Chuyển MBR -> GPT: ADR-0006 Đề xuất - chờ duyệt + kiểm Hyper-V Gen 1 -> Gen 2.
- [ ] Giai đoạn 3: bộ cài, ký SignPath (D5).
- [ ] Nợ thương hiệu: biến thể 16px đơn giản hóa; ảnh gốc lớn hơn/SVG (`docs/BRAND.md`).

## Đang thực hiện

| Task | Agent | Bắt đầu |
| --- | --- | --- |

## Đã hoàn thành (mới nhất trên cùng)

- 05/12/2026 (phiên 29) - Phase NB1 XONG: chủ dự án duyệt + gộp PR #121 (`9012481`), đóng PR #120 (đã nằm trong #121), phiếu NB1R HOÀN
  THÀNH. Ghim khoá công khai `tsu-lic-2026` (chủ dự án cấp) + test giữ giá trị ghim.
- 05/12/2026 (phiên 29) - NB1 đo proxy trên máy chủ dự án: `danh-sach` = 1 kết nối `tsumind.com:443`, không đích khác. Phiếu gửi bộ quy ước
  LO-0014 (`kiem-tai-khoan-may.sh` gọi `License*.cs` là "bản quyền"). AKB `LES-20261205-0934-ceea` (đo exe Windows từ WSL: lần đầu chậm do
  Defender + 9P, không phải lỗi). Mẫu quyền bộ quy ước (`ap-mau-quyen.py`) đã áp sẵn trên máy - không còn mục mới.
- 05/12/2026 (phiên 29) - Phase NB1 phần mã (nhánh `refactor/nb1-bo-tai-khoan`, ADR-0014 Chấp nhận - chủ dự án ủy quyền 04/12): gỡ
  OIDC/DPoP/mã cài đặt/426, cổng phiên bản cho mọi bản (chỉ `X-Tsu-App`), Pro = `.tsulic` (vector chuẩn bộ quy ước, `revoked_lic`),
  CLI `kich-hoat`, GUI cửa sổ Mã kích hoạt, dọn dấu vết bản cũ, thư mục `tsumind\tsudisk` (TM7b B8), `network-egress.json` (5f ĐẠT),
  E2E ca 16 + G12 mới. 529 test, build CLI/GUI, website, check-standards, check-naming đạt.
- 04/12/2026 (phiên 29) - Phase NB1 bước 1: kiểm kê đường mạng (7 đường, N1-N4 + N7 gỡ, N5 = E1 giữ), soạn ADR-0014 bản Đề xuất, ghi
  kết quả vào phiếu NB1R (ĐANG XỬ LÝ). Cổng egress chạy thử với tệp khai nháp: 1 vi phạm (liên kết `docs.sigstore.dev`).
- 04/12/2026 (phiên 29) - Chủ dự án yêu cầu: gửi phiếu HD-0019 sang bộ quy ước (quy ước URL + thuật ngữ menu/bố cục/modal/nút toàn hệ);
  phiên `tsudev-standards-22` nhận, chủ dự án chốt phương án A.

- 04/12/2026 (phiên 28) - PR #119 (WEB1) chủ dự án duyệt, gộp squash `2ad0170`; deploy website `deploy-2026.12.04.2` (Version
  `cfc3d446`). Kiểm trên disk.tsumind.com: không `hreflang`, 2 JSON-LD, 8 câu hỏi thường gặp, `lang="vi"`; 301 `/privacy`, `/terms`, `/en`,
  `/en/download`, `/download`, `/changelog` đúng đích; HSTS + CSP có.
- 04/12/2026 (phiên 28) - DP-0006 G8: chủ dự án chạy `packaging/tools/winget-g8.sh` ⇒ nộp winget-pkgs#497063 (`tsumind.TsuDisk` 26.11.2702),
  đóng 8 PR mã cũ `tsudev.TsuDisk` (#486490-#490487) kèm bình luận trỏ PR mới.

- 04/12/2026 (phiên 28) - Phase WEB1 xong phần repo: lệnh winget trên website bật bằng cờ `website/goi-cai.mjs` (`check-dist` giữ khớp, build
  thử cả hai trạng thái); script chủ dự án `packaging/tools/winget-g8.sh` (G8 DP-0006). build + a11y/theme/biểu tượng/knip/tốc độ, 15 test
  worker, 12 test đóng gói, check-naming đạt.

- 04/12/2026 (phiên 28) - Dấu vết AI: chủ dự án chốt bỏ hoàn toàn. Đã bỏ dòng "Generated with Claude Code" khỏi mô tả 38 PR đã gộp
  (#7-#46, `gh pr edit`, còn 0); release + issue sạch; nội dung công khai trong repo sạch. 40 commit cũ trên `main` mang trailer: GIỮ (viết lại
  lịch sử bị cấm, phiếu HD-0017 mục 2.5). Phiếu HD-0017 gửi bộ quy ước (cưỡng chế 3 lớp), phiên `tsudev-standards-22` đã nhận.

- 04/12/2026 (phiên 28) - WEB1 ngôn ngữ: theo HD-0018/ADR-0021 (chỉ tiếng Việt) gỡ `hreflang` vừa thêm, `/en/*` + `/download`, `/changelog`
  301 về trang tiếng Việt (worker 4c, 16 test); `check-dist` chặn `hreflang`. Phần còn lại HD-0018 (GUI bỏ EN, manifest `vi-VN`, đồng bộ
  bộ quy ước 13.37.0) = PR riêng `refactor(i18n)` ở lần phát hành kế.

- 04/12/2026 (phiên 27) - Phase WEB1 5/7 mục: `tsconfig` strictest + `astro check` trong `npm run build` (6 lỗi kiểu, dist trước/sau
  giống hệt); JSON-LD `SoftwareApplication` (trang chủ + `/tai-ve/`) + `FAQPage`; khối "Câu hỏi thường gặp" (nguồn README mới);
  hero có ảnh GUI Sáng/Tối; 301 `/privacy`, `/terms` (+ test). `check:toc-do` (LCP `/` 2,22 s), a11y, theme, knip, biểu tượng, 15 test
  worker đạt. Còn: `hreflang` (chờ chủ dự án chốt phạm vi bản tiếng Anh), winget (chờ winget-pkgs merge). Website CHƯA deploy.

- 04/12/2026 (phiên 26) - TM7b B10 (phần repo, phiếu DP-0006): mã winget `tsumind.TsuDisk` ở `packaging/package.json`, gợi ý cập nhật,
  `raise-latest`, CI; manifest 26.11.2702 `winget validate` đạt; Scoop đã là `tsumind/tsudisk`. 639 test .NET + 12 test packaging +
  `check-naming` xanh. Còn 👤 G8 trên winget-pkgs.

- 04/12/2026 (phiên 25) - Phase TM7a XONG (gộp HD-0007): TsuDEV -> TsuMIND ở CLI, GUI vi/en, website, tài liệu, gói; logo master TsuMIND; OIDC,
  quyền lợi, bản kê phiên bản gọi `tsumind.com` (issuer mới ⇒ phiên cũ đăng nhập lại); bộ quy ước v13.29.1; cổng
  `NAMING_LEGACY=full NAMING_STRICT=1` trong `standards.yml`. 639 test xanh. Website CHƯA deploy.
  PR #117, làn B, đã rà: workflow chỉ thêm bước check-naming và đổi chú thích, cổng không nới, `.standards` trùng MANIFEST v13.29.1, khoá không đổi.

- 04/12/2026 (phiên 24) - LO-0006 + TM7b B9 (phần host website): địa chỉ chuẩn `disk.tsumind.com` gom ở `website/site.mjs` +
  `TsuDisk.Core.ProductLinks` (test đối chiếu hai nơi); worker 301 `disk.tsudev.com` SANG host mới; canonical/robots/security.txt kiểm
  bằng `check-dist` theo `SITE`; liên kết CLI/GUI/README/PRIVACY đổi. 639 test + mọi `check:*` xanh. PR #114 (`9ffae04`, làn B: check-dist chỉ chặt hơn), deploy-2026.12.04.1
  18:55 +07, curl đạt; phiếu LO-0006 ĐÓNG; PR #115 thử lại lỗi tạm GitHub lúc build. Agent Approve PR CHỈ qua `duyet-pr.py`
  (ADR-0015 bộ quy ước). Ngoài repo: phiếu KN-0016, `tsu-don-build.timer`; script bật sparse VHDX đã RÚT vì không an toàn, chưa ai chạy.

- 03/12/2026 (phiên 23) - Phase RQ1 XONG: bộ quy ước **v13.0.0** (ADR-0011, `gh-ra-quet.sh`); quét sâu: 0 Dependabot/secret/PR/workflow
  đỏ, audit npm + dotnet 0, gitleaks 0, tsuguard 0; code scanning #22 (Pinned-Dependencies trong `ci-cho.sh` v12.3.0) hết nhờ sync;
  Reopen #7 Branch-Protection, #11 Code-Review, `THREAT_MODEL.md` 3.4 cập nhật. ADR-0011 2.4 đạt (`nguyentrangtinhsu` admin, 0 PR mở).
  Phiếu RQ1-tsudisk ĐÓNG phía repo.

- 03/12/2026 (phiên 22) - Phase NN1-UT1 XONG: #110 (`e28a44a`, tự merge ADR-0002, CI 9/9 xanh) - bộ quy ước **v12.3.0** (ba lượt sync,
  thay script sync cũ); `ARCHITECTURE.md` mục 8 Nền tảng (Website -> Windows, cổng hoàn thiện CHƯA đạt: winget, NB1, bộ cài ký; Android/iOS
  không áp dụng; Linux/macOS tạm dừng), 9 Website sản phẩm, 10 đối chiếu 5.2; `AGENTS.md` B.1 ba dòng mới; website khối "Nền tảng" + lệnh
  Scoop `tsumind/tsudisk` có nút sao chép (deploy-2026.12.03.2, hai host 200). CI đỏ lần đầu: 4 test nguyên văn sau sync (TsuMIND + mất
  tiêu đề APP_INTEGRITY 2.2) ⇒ sửa test, phiếu LO3 cho bộ quy ước, AKB LES-20261203-1035. Phase WEB1 mới (TS strict, JSON-LD, FAQ, hero
  ảnh, `/privacy` `/terms`, hreflang). Phiếu NN1, UT1 ĐÓNG; phiếu WEB2 gửi website chính.

- 03/12/2026 (phiên 21, chủ dự án ủy quyền) - Dọn sạch bảo mật repo: Dependabot #101 gộp, #102/#103/#107 gom vào #108 (một vòng CI);
  vá GHSA-37g9-w4hg-h9qr (`overrides.ws = 8.23.1`, `npm audit` 0); Scorecard Pinned-Dependencies (`deploy.sh` bỏ `curl | node`); 4 cảnh
  báo quy trình dismiss có lý do (`docs/THREAT_MODEL.md` 3.4). Kết quả: 0 code scanning / 0 Dependabot / 0 secret / 0 PR mở. Secret
  scanning non-provider + validity checks: cần gói GitHub Secret Protection (trả phí) - chưa bật. Phiếu toàn hệ `tsumind-standards`
  `20261203-RQ1` (điều phối nhận, PR #197).

- 03/12/2026 (phiên 21) - Phase UI2-B XONG: #100 (`650e313`, tự merge theo ADR-0002, CI xanh) gồm `quet-rac` ADR-0013, hoạ tiết nền
  thẻ, deploy token tầng 1 (`website/scripts/deploy.sh --kiem`, `account_id` ghim) + gắn `disk.tsumind.com`; E2E GUI giữ ảnh/nhật ký khi
  đỏ (G6). Website `deploy-2026.12.03.1`: hai host 200, nội dung trùng (TMD1). DD2/DD3/UI2 ĐÓNG; Phase mới NN1-UT1..TK1-0 vào PLAN.
  Chủ dự án chốt: cổng phiên bản không cần đăng nhập. GitHub Actions sự cố ~1 giờ (AKB LES-20261203-0154).

- 27/11/2026 (phiên 20) - Phase UI2-B: hoạ tiết nền thẻ theo thể loại (lưới chấm/sọc chéo/giấy kẻ, CSS thuần) + rà 3 khổ × Sáng/Tối; cổng a11y/theme/tốc độ đạt. Chờ deploy. DD3: đã dọn 67 GB đầu ra build trong Ubuntu (142 -> 83 GB); chờ 👤 chạy `thu-nho-wsl.cmd` để co VHDX.

- 27/11/2026 (phiên 19) - Rà quét rác Ubuntu + Windows (chỉ đọc) + lệnh `quet-rac` chỉ báo cáo (ADR-0013, 637 test đạt;
  chưa commit). Phiếu `20261127-DD2`: ổ C chỉ lấy lại được bằng co VHDX (👤); phát hiện token thô + `.jks` bản rõ cần 👤.

- 27/11/2026 (phiên 18) - Phase QR4-UI1 XONG (#98): bộ quy ước v9.0.0 (sync + lượt ba vì script cũ;
  `check-central-login --strict` trong CI; phiếu `20261127-LOGIN1` ĐÓNG). QR4 theo một cổng: GUI `AccountWindow` (chỉ
  nút, mở không gọi mạng), CLI `xoa-tai-khoan`, `ProAccountFactory` dùng chung, dấu hiệu TsuDEV trước liên kết tsudev.com.
  UI1: viền vùng trống 1,5:1 -> `border-control`; `IconContrastTests` + website `check-bieu-tuong`. Clean Codebase:
  IDE0051/52 lỗi build, knip 6.45.1; ngân sách `check-toc-do` (LCP tối đa 1,89 s). E2E GUI G12 (khởi động 807 ms).
  Test 588 -> 600. Phiếu QR1 phần tsudisk ĐÓNG.

- 27/11/2026 (phiên 17) - Phase INT7 XONG: phát hành **26.11.2701** (#95; bản đầu có cổng phiên bản; `DebugType=none`;
  VT 0/74 hai exe; SHA256SUMS + attestation đã kiểm; website deploy-2026.11.27.1; Scoop scoop-bucket#35;
  winget-pkgs#490479) rồi **26.11.2702** (#96, N+1; Scoop scoop-bucket#36). Thử thật: 26.11.2701 đã đăng nhập bị khoá
  (CLI mã 6, GUI modal không đóng được), `xuat-du-lieu` vẫn chạy. Bản kê từng 503 do backend Render ngủ (phiếu tsudev
  VS1, không mất khoá). Phiếu INT1: dòng tsudisk ✅.

- 27/11/2026 (phiên 16) - Phase INT6 (#93): DPoP desktop theo tsudev ADR-0004 mục 6 - `Core/Pro/Dpop.cs`,
  `Windows/DpopKeyStore.cs` (CNG, TPM trước), JWS phải có `cnf.jkt` đúng khoá, thử lại một lần (nonce/lệch giờ). Test
  572 -> 588; thử khoá CNG trên Windows thật (TPM). Nghiệm thu đăng nhập
  thật ĐẠT 27/11 (chủ dự án chạy, JWS gắn khoá máy).

- 27/11/2026 (phiên 15) - Phase INT5 XONG: #89 (raise-latest + job `nang-latest` + `kenh-phat-hanh.yml`, gia cố CodeQL
  `js/file-access-to-http`), #90 (env `versions`: chỉ `TSU_VERSIONS_TOKEN`, main + tag `v*`; `WINGET_TOKEN` vẫn chỉ tag).
  Dispatch 26.11.2601: bản kê github + scoop = 26.11.2601, winget bỏ qua đúng. Bẫy: biến trong tệp khoá là
  `VERSIONS_RAISE_TOKEN`, không phải `TSU_VERSIONS_TOKEN`.

- 26/11/2026 (phiên 14) - Phase INT4: GUI `UpdateRequiredWindow` (toàn màn, không đóng được, hai nút nguyên văn, tương
  phản cao) + `GuiGate` (mở / 6 giờ / quay lại >= 30 phút, chờ thao tác đĩa xong); `426` từ `ProAccount` -> dấu
  `ServerLockStore` khoá CLI + GUI; `DataExport.StandardSources` dùng chung; ảnh modal vi/en x Sáng/Tối; E2E GUI G11.
  Test 543 -> 572.

- 26/11/2026 (phiên 13) - Phase INT3: cổng phiên bản CLI (`Core/Integrity/CommandGate` mặc định chặn, chỉ
  `phien-ban`/`tro-giup`/`dang-xuat`/`xuat-du-lieu`; chưa đăng nhập = 0 lượt mạng; `CliGate` trước mọi lệnh, mã thoát 6,
  `--json`), lệnh `xuat-du-lieu`, PRIVACY/README/CHANGELOG ("Chưa phát hành"), E2E ca 15. Test 477 -> 543.

- 26/11/2026 (phiên 12) - Phase INT2: Core `Integrity/` (kiểm bản kê JWS EdDSA tách nội dung bằng BouncyCastle 2.7.0,
  khoá ghim `tsu-versions-2026`, đệm + chống phát lại, chốt chặn theo kênh, `426` từ `ProHttp`, `DataExport` zip +
  SHA-256, nguyên văn modal vi/en). Test 391 -> 477, bao phủ `Integrity/` 91,7%. Chủ dự án duyệt PLAN + ADR-0012.

- 26/11/2026 (phiên 12) - Phase INT1: `docs/PLAN.md` + ADR-0012 (Đề xuất). Chủ dự án chốt: chỉ kiểm bản kê khi đã
  đăng nhập; CLI khoá mọi lệnh trừ `phien-ban`/`tro-giup`/`dang-xuat`/`xuat-du-lieu`. Sự cố PAT winget 26/11 ĐÓNG.
  Phiếu XK1 ĐÓNG (chấp nhận rủi ro). Phối hợp dọn đĩa: phiếu DD1.

- 26/11/2026 (phiên 11) - SEC3: NuGet lock file (#79), đóng CodeQL #3 #4 có bằng chứng, gitleaks toàn lịch sử sạch.
  Bộ quy ước v8.0.0; LG4 (gỡ `ProNotice`), SYN1/PRO3 (nội dung Pro mới), `X-Tsu-App`, SEC2 `/security/`, UI2 A (CLS
  0,076 -> 0, lề điện thoại) - #80, test 391. Website deploy-2026.11.26.1 (SSL Labs A+, Observatory A+ 150). Phát hành
  **26.11.2601** (#81): VirusTotal 0/74 hai exe, SHA256SUMS + attestation đã kiểm; job winget lỗi 422 (thiếu scope
  `workflow`), script đã sửa; sau khi thay token đã nộp winget-pkgs#489979 và cập nhật Scoop (scoop-bucket#34). Còn 77 nhánh cũ trên remote (lệnh xoá bị chặn quyền, chờ chủ dự án).

- 24/11/2026 (phiên 10) - Không có PR Dependabot. GUI mở rộng ổ (#74, ADR-0011, `ExtendForm`, test 377 -> 392, E2E GUI
  58/58 G1-G10 trên CI). Phát hành **26.11.2401** (#75; đổi từ 2304 vì sang ngày 24/11): release.yml mọi job xanh,
  SHA-256 + attestation hai exe đã kiểm, winget-pkgs#487347; website deploy-2026.11.24.1; Scoop scoop-bucket#33 (tay).
  LicenseUrl winget -> disk.tsudev.com/ban-quyen/ (#76). Đồng bộ Pro: tsusync .NET vẫn chưa có máy khách HTTP.

- 23/11/2026 (phiên 9) - Gộp Dependabot #59, #60. GUI tạo phân vùng trong vùng trống (#70, ADR-0010, test 349 -> 377,
  E2E GUI 35/35 trên CI). Phát hành **26.11.2303** (#71): mọi job release xanh (VT, cong-bo, winget-pkgs#487246);
  website deploy-2026.11.23.3; SHA-256 + attestation hai exe đã kiểm; Scoop scoop-bucket#32 (tay). winget: 3 PR cũ vẫn chờ moderator (license/cla success).

- 23/11/2026 (phiên 8, đợt 3, chủ dự án ủy quyền) - E2E GUI chạy trên Windows 11 máy dev với quyền quản trị (VHDX,
  UAC) 17/17. Phát hành **26.11.2302** (#68): GUI đổi chữ cái/nhãn; VT 0/73 cả hai exe, SHA-256 + attestation đã kiểm;
  winget-pkgs#487205; website deploy-2026.11.23.2 (ảnh GUI mới); Scoop scoop-bucket#31. Phiếu SEC1 áp dụng, ĐÓNG.

- 23/11/2026 (phiên 8, đợt 2) - E2E lái GUI `tests/e2e/run-e2e-gui.ps1` (#66): UI Automation trên VHDX trong CI
  Windows, 17/17 kiểm tra đạt lần đầu (chỉ thấy ổ ảo; gõ sai/Hủy không đổi gì; đổi chữ cái + nhãn Succeeded, SHA-256
  khớp). GUI thêm `--chi-o-ao`/`--dia`/`--thu-muc-nhat-ky`. Test 349. winget 26.11.2301 nộp: winget-pkgs#487170.

- 23/11/2026 (phiên 8) - Phát hành **26.11.2301** kèm `tsudisk-gui.exe` (#62; thử trước bằng `v26.11.2301-beta.1`;
  VT 0/73 cả hai exe, SHA-256 + attestation GUI đã kiểm); job winget 401 (secret cũ). Website deploy-2026.11.23.1
  (trang Tải về có gói + ảnh GUI). Scoop 26.11.2301 + GUI (scoop-bucket#30; Excavator kẹt vì tsudev-contact). GUI đổi
  chữ cái/nhãn qua `PlanExecution` dùng chung CLI (#63, ADR-0009, test 328 -> 348) - chưa phát hành.

- 23/11/2026 (phiên 7) - GUI WPF bản đầu CHỈ ĐỌC `tsudisk-gui.exe` (#57, ADR-0008): bản đồ đĩa, bảng + chân vùng bản
  ghi, phân tích, xem trước kế hoạch mở rộng; vi/en + Sáng/Tối theo hệ thống; token nhúng từ `.standards`; CI Windows
  chụp vi/en × Sáng/Tối (mẫu + ổ thật). Core/Presentation, test 285 -> 328. winget-pkgs#486490 Validation-Completed.
  Đăng nhập thật: chủ dự án chưa thử. TsuSync .NET mới có lớp mã hoá (chưa có máy khách HTTP) + phạm vi chưa duyệt.

- 22/11/2026 (đợt 2, chủ dự án ủy quyền) - CLA Microsoft đã ký (winget-pkgs); client OIDC `tsudisk` chèn vào CSDL
  production (phiếu tsudev DK1 ĐÓNG). Đăng nhập `tai-khoan`/`dang-nhap`/`dang-xuat` + THREAT_MODEL (#52, test 285).
  STD50 PR 2 bố cục `cong-cu` + hoạ tiết (#53, phiếu ĐÓNG). Phát hành 26.11.2202 (#54; VT 0/74, sha256/attestation/
  Sigstore OK), winget-pkgs#486490. Website deploy-2026.11.22.2.

- 22/11/2026 - Phát hành 26.11.2201 (#48; gộp 1802): VirusTotal 0/74, SHA256SUMS + attestation + Sigstore đã kiểm; job
  winget mở microsoft/winget-pkgs#486465 (Needs-CLA). Bản sắc `disk` v5.0.0 PR 1 (#49, bộ quy ước v5.0.0). Pro nhắc gia
  hạn + nhiều thiết bị, ADR-0007 (#50; test 165 -> 204). Website deploy.

- 19-21/11/2026 - OpenSSF Scorecard (#43), sửa bộ kiểm GPT + fuzz (#44), hồ sơ Best Practices 16949 passing +
  CONTRIBUTING (#45, #46), bộ quy ước v4.2.0 (#47).

- 18/11/2026 - Release qua NHÁP -> VirusTotal (workflow dùng chung) -> xuất bản; thẻ beta/rc là Pre-release - #35,
  kiểm bằng `v26.11.1802-beta.1` (xanh). Environment `packages` (chỉ thẻ `v*`). Job winget + `winget-submit.mjs` ở #36
  (mở, CI xanh, chờ đóng cảnh báo CodeQL). ADR-0006 MBR -> GPT ở trạng thái Đề xuất.

- 18/11/2026 - 26.11.1801: `xoa-phan-vung` (ADR-0005) - #31; test 151 -> 163, E2E ca 14. Phát hành theo quy trình mới
  (#30): SBOM SPDX, SHA256SUMS ký Sigstore, attestation exe + SBOM - đã kiểm cả ba. `packaging/package.json` + manifest
  winget (#32). Bộ quy ước v3.7.0 (#29, phiếu P0 đóng). Website deploy, thẻ `deploy-2026.11.18.1`.

- 17/11/2026 - 26.11.1705: `kiem-tra-mbr2gpt` (chỉ đọc, mbr2gpt /validate + setupact.log) - #27; test 150 -> 151, E2E
  ca 13 đạt trên mbr2gpt thật (mã 7 "Wrong boot partition count"). Website đã deploy (đo 200, có thẻ mới).
- 17/11/2026 - Phiếu toàn hệ 20261117-V1: tsudisk đã đọc; tên tệp đổi `tsudisk_{ver}_windows-x64-portable.exe` (#26,
  scoop-bucket#19), bản đầu tiên 26.11.1705. Chờ tsudev-standards v3.7.0 để sync.

- 17/11/2026 - 26.11.1704: `thu-nho` (thu nhỏ NTFS tổng quát, ADR-0004) - #24; E2E 63/63.
- 17/11/2026 - 26.11.1703: `tao-phan-vung` (tạo + định dạng trong vùng trống) - #23.
- 17/11/2026 - 26.11.1702: `doi-ten` (đổi chữ cái + nhãn ổ) - #22. Cả ba bản: SHA256SUMS + attestation đã kiểm,
  website đã deploy. Test đơn vị 89 -> 137.
- 17/11/2026 - tsudev#294 (logo riêng TsuDisk trên tsudev.com) đã MERGED.
- 17/11/2026 - Org `tsudev-org` có Actions event policy 15243 cho `pull_request_target` (phiên tsudev); tsudisk không cần thêm.
- 17/11/2026 - Phiếu tsudev 20261117-D3 ĐÓNG (tsudev#295): tsudev.com/apps có `scoop install tsudev/tsudisk` (đo 200).
- 17/11/2026 - Gói Scoop `tsudisk` merge (scoop-bucket#15); trang Tải về + README có khối cài bằng Scoop.
- 17/11/2026 - 26.11.1701: logo riêng TsuDisk (một ảnh gốc, favicon/PWA/og/icon exe/AVIF+WebP), `docs/BRAND.md`.
- 16/11/2026 - 26.11.1603: `mo-rong-winre` sửa lỗi 0x80070643 (KB5034441), ADR-0003; E2E VHDX 32/32.
- 16/11/2026 - 26.11.1602: `suc-khoe` (chặn ghi khi ổ hỏng), `kiem-tra-gpt`, `sao-luu` GPT thô.
- 16/11/2026 - Gộp 8 PR Dependabot (#13), nội dung website khớp đầu ra thật + test đối chiếu (#12).
- 16/11/2026 - Phiếu tsudev 20261116-D1 ĐÓNG: tsudev#291 thêm thẻ TsuDisk vào tsudev.com/apps (đo 200, có thẻ).
- 16/11/2026 - Repo `tsudev-org/tsudisk` công khai, ruleset "Bao ve main" (PR + 6 check bắt buộc, 0 bypass), secret
  scanning + push protection + private vulnerability reporting + Dependabot. Website https://disk.tsudev.com (Worker
  chuẩn hóa URL #7). Phát hành v26.11.1601 (SHA256SUMS + attestation đã kiểm chứng).
- 16/11/2026 - Khởi tạo repo: Core (lập kế hoạch, mô phỏng, bất biến, chạy + hoàn tác), Windows adapter, CLI,
  57 test đơn vị (bao phủ Core 89% dòng), E2E VHDX 19/19 trên Windows thật, CI Linux + Windows, website.

## Quyết định quan trọng

> Quyết định kiến trúc lớn thì viết ADR riêng theo `docs/templates/ADR.md` và chỉ
> ghi một dòng tham chiếu ở đây.

- 16/11/2026 - C# / .NET 10 + Storage Management API: `docs/adr/0001-chon-nen-tang.md`
- 16/11/2026 - Mô hình kế hoạch an toàn: `docs/adr/0002-mo-hinh-ke-hoach-an-toan.md`
- 16/11/2026 - Thu nhỏ chỉ cho WinRE: `docs/adr/0003-thu-nho-chi-cho-winre.md`
- 17/11/2026 - Thu nhỏ NTFS tổng quát (mở rộng ADR-0003): `docs/adr/0004-thu-nho-o-tong-quat.md`
- 18/11/2026 - Xóa phân vùng dữ liệu, không tự tạo lại (Windows xóa trắng đầu phân vùng mới): `docs/adr/0005-xoa-phan-vung-du-lieu.md`
- 18/11/2026 - (Đề xuất) Chuyển MBR -> GPT bằng mbr2gpt chính thức, không tự viết bộ chuyển: `docs/adr/0006-chuyen-mbr-sang-gpt.md`
- 22/11/2026 - TsuDEV Pro: lưu cục bộ, CLI chỉ in nhắc gia hạn, đăng nhập/đồng bộ chờ: `docs/adr/0007-pro-luu-cuc-bo-nhac-gia-han.md`
- 23/11/2026 - Giao diện WPF bản đầu chỉ đọc, `tsudisk-gui.exe` riêng (phát hành từ 26.11.2301): `docs/adr/0008-giao-dien-wpf-chi-doc.md`
- 23/11/2026 - GUI áp dụng đổi chữ cái/nhãn qua đường chạy chung CLI, xác nhận hai lần: `docs/adr/0009-giao-dien-ap-dung-doi-ten.md`
- 23/11/2026 - GUI tạo phân vùng trong vùng trống, xác nhận lần hai bằng số đĩa: `docs/adr/0010-giao-dien-tao-phan-vung.md`
- 23/11/2026 - GUI mở rộng ổ, không tuỳ chọn riêng, chỉ áp dụng khi đọc được WinRE: `docs/adr/0011-giao-dien-mo-rong-o.md`
- 26/11/2026 - (Đề xuất) Cổng phiên bản: bản kê ký Ed25519 (BouncyCastle), chỉ kiểm khi đã đăng nhập, khoá CLI/GUI, nâng `latest` theo kênh, DPoP: `docs/adr/0012-cong-phien-ban-ban-ke-ky-ed25519.md`

- 03/12/2026 - Chủ dự án chốt: cổng phiên bản KHÔNG cần đăng nhập - mọi bản đã cài, có internet ⇒ kiểm bản kê ký (E1) và hiện modal yêu cầu cập nhật khi có bản mới; ngoại tuyến chạy bình thường. Thay quyết định 26/11 "chỉ kiểm khi đã đăng nhập" (ADR-0012). Thực hiện ở Phase NB1 (ADR-0014).

## Sự cố bảo mật

> Ghi theo `.standards/docs/SECURITY_BASELINE.md` mục 9. Để trống nếu chưa có.

- 26/11/2026 - **Lộ PAT winget** (classic, `public_repo`, tài khoản `nguyentrangtinhsu`): agent chạy
  `cut -d= -f1 ~/.config/tsudev/winget.env` để xem tên biến, nhưng tệp chứa token trần nên cả giá trị hiện trong phiên
  Claude (transcript cục bộ + phiên mô hình). Không vào git, không công khai; D1. Agent ngừng dùng token. Chủ dự án
  tạo token mới, nạp qua `tsu-nhan-bi-mat` 18:14 26/11 (`~/.config/tsudev/winget.env` + secret `WINGET_TOKEN`; kiểm:
  scope `public_repo`, hết hạn 24/02/2027). Chủ dự án xác nhận đã xoá token cũ (26/11/2026, phiên 12). **ĐÓNG**. Phòng ngừa: tệp
  trong `~/.config/tsudev/` coi như chỉ chứa bí mật - KHÔNG `cat/cut/head/grep` in nội dung; chỉ `< tệp` vào lệnh nhận.
- 18/11/2026 - **Lộ PAT winget** (classic, `public_repo`, tài khoản `nguyentrangtinhsu`): khi nạp `WINGET_TOKEN`, token
  được dán vào terminal và hiện đầy đủ trong ảnh chụp gửi vào phiên Claude, đồng thời có thể đã vào `~/.bash_history`.
  Lộ khoảng vài phút trước khi thay. Đã làm: tạo token mới (hết hạn 17/12/2026), ghi lại `~/.config/tsudev/winget.env`,
  nạp lại secret (Environment `packages`), xóa dòng `ghp_` khỏi `~/.bash_history`. Không nằm trong git (không cần
  filter-repo). Token không chạm dữ liệu người dùng (D1). Token CŨ (hết hạn 17/12/2026 18:36 UTC) đã bị xóa - đối
  chiếu danh sách github.com/settings/tokens 18/11/2026: chỉ còn token mới (hết hạn 18/12/2026) và một token
  `winget tsudev` khác chưa từng dùng. Chủ dự án đã xem security-log: không có thao tác lạ trong lúc lộ. ĐÓNG.
  Phòng ngừa (cập nhật SEC1 23/11/2026): nhận token bằng `tsu-nhan-bi-mat` (clipboard, xoá lịch sử Win+V), ví dụ
  `tsu-nhan-bi-mat --tiento ghp_ --stdout | gh secret set WINGET_TOKEN -R tsudev-org/tsudisk --env packages`; KHÔNG dán
  token vào chat/terminal/tệp. Phiếu `logs/handover/20261123-SEC1_nhan-bi-mat-qua-clipboard.md`.
- 17/11/2026 (ghi bổ sung) - Phiên 4 in giá trị `~/.config/tsudev/{winget,virustotal}.env` ra transcript (phiếu
  20261118-01 mục 2). PAT winget cũ đã thay ở sự cố trên. Khóa VirusTotal: tài khoản miễn phí, chủ dự án
  không đổi được khóa - CHẤP NHẬN rủi ro (khóa chỉ lộ trong transcript cục bộ/phiên Claude, không công khai; gói miễn
  phí không tính tiền, hậu quả tệ nhất là người khác dùng hết hạn mức 4 lượt/phút, 500 lượt/ngày). Theo dõi: job
  `virustotal` báo lỗi hạn mức (HTTP 429/`QuotaExceededError`) bất thường => nghi khóa bị dùng, tạo tài khoản mới.

