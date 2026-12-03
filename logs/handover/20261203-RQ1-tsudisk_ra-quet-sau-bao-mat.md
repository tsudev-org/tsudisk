# PHIẾU TRAO ĐỔI LIÊN DỰ ÁN - RQ1: rà quét sâu + dọn sạch cảnh báo bảo mật repo `tsumind-org/tsudisk`

- **Mã phiếu**: 20261203-RQ1-tsudisk (`HD` + yêu cầu chủ dự án; phiếu mẹ `20261203-RQ1` ở bộ quy ước)
- **Từ**: `tsumind-org/tsumind-standards` (phiên điều phối `tsudev-standards-87`) - **Đến**: `tsumind-org/tsudisk` (`~/projects/tsudisk`)
- **Thời điểm**: 10:44 03/12/2026
- **Trạng thái**: ĐÓNG (phía tsudisk; ruleset chờ phiên điều phối áp)
- **Ưu tiên / hạn**: cao - chủ dự án yêu cầu trực tiếp 03/12/2026; báo về trong 48 giờ (ADR-0011 mục 2.5)
- **AKB**: `tsudisk#LES-20261203-0154`

## 1. Bối cảnh

Chủ dự án (03/12/2026) yêu cầu agent MỌI repo trên máy rà quét sâu và dọn sạch cảnh báo an ninh/bảo mật của repo mình, vá/chặn mọi lỗ hổng
đang tồn tại; đồng thời ủy quyền agent mỗi repo **tự xử lý PR Dependabot và cảnh báo bảo mật** của repo mình. Hai quyết định toàn hệ cùng ngày
(bộ quy ước `v13.0.0`, ADR-0011): (1) ruleset nhánh mặc định MỌI repo đòi **1 người duyệt**, 0 bypass; (2) **bảo mật chi phí 0** - không mua
GitHub Secret Protection/Code Security, dùng công cụ miễn phí.

## 2. Việc cần làm (chỉ repo này) - quy trình `SECURITY_BASELINE.md` mục 4.5

Script: `.standards/scripts/gh-ra-quet.sh` sau khi sync `v13.0.0`; trước đó dùng
`~/projects/tsudev-standards/tsudev-standards/scripts/gh-ra-quet.sh` (bản `main` của bộ quy ước).

- [x] 1. Kiểm kê chỉ đọc: `gh-ra-quet.sh --sau` (thêm `npm/cargo audit`, `dotnet list package --vulnerable`, `flutter pub outdated`,
      `gitleaks` binary ghim sha256 toàn lịch sử, `tsuguard scan --history --all` - chỉ đếm). Ghi số "trước" vào mục 7.
- [x] 2. PR Dependabot: vá/minor đủ rào chắn ADR-0004 2.3 ⇒ gom vào MỘT PR của máy (`git cherry-pick -x`, KHÔNG cài/chạy gói), đóng PR bot
      kèm liên kết; MAJOR ⇒ PR nâng cấp riêng + sửa mã.
- [x] 3. Lỗ hổng bắc cầu gói cha chưa nâng ⇒ `overrides`/`resolutions`/`[patch]` lên bản vá, ghi lý do trong PR, `audit` = 0.
- [x] 4. Code scanning: sửa nguyên nhân thật (CodeQL; Scorecard Pinned-Dependencies, Token-Permissions). Cảnh báo quy trình không sửa
      được ở mức repo ⇒ ghi `docs/THREAT_MODEL.md` mục rủi ro chấp nhận RỒI mới dismiss "won't fix" kèm trích dẫn. Code-Review/
      Branch-Protection KHÔNG dismiss (ADR-0011 sẽ sửa).
- [x] 5. Secret scanning / gitleaks / tsuguard có phát hiện ⇒ HARD STOP `SECURITY_BASELINE.md` 12.1 điểm 4(c): báo chủ dự án, phiếu `XK`,
      không tự xoá lịch sử, không in giá trị.
- [x] 6. Cấu hình: secret scanning + push protection + Dependabot alerts/security updates + private vulnerability reporting BẬT (repo
      Public; Private theo lớp bù ADR-0006); CodeQL default setup HOẶC workflow riêng. **KHÔNG tự sửa ruleset**: báo điều kiện ADR-0011
      mục 2.4 (tài khoản `nguoi-duyet` có quyền `write`? PR nào đang mở sẽ bị chặn?) để phiên điều phối áp.
- [x] 7. Điền mục 7 (số trước/sau từng loại, PR), rồi `SendMessage` một dòng cho phiên điều phối `tsudev-standards`.

## 3. Bằng chứng - số "trước" do phiên điều phối đo (chỉ đọc, từ xa, 10:44 03/12/2026)

| repo | workflow đỏ | code scanning mở | Dependabot mở | secret scanning mở | PR Dependabot (quá 7 ngày) | số người duyệt bắt buộc | bypass_actors | audit cục bộ | gitleaks | tsuguard | số vi phạm ngưỡng |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `tsumind-org/tsudisk` | 0 | 0 | 0 | - | 0(0) | 0 | ? | - | - | - | 0 |

"-" = không đọc được (tính năng tắt / không quyền / repo Private không GHAS); "?" = không đủ quyền đọc `bypass_actors`. Các cột cục bộ
(audit, gitleaks, tsuguard) để repo tự đo bằng `--sau`.

## 4. Bài học rút ra (từ tsudisk, phiếu mẹ mục 4)

- `gh pr create ... | tail -1` che thông báo "already exists" - luôn `gh pr list --head <nhánh> --state all` trước.
- PR không có lượt CI: kiểm `githubstatus.com` trước khi đóng/mở PR hay đẩy commit rỗng (`GIT_WORKFLOW.md` 4.6, `scripts/ci-cho.sh`).
- Repo chỉ cho squash: `gh pr merge --merge` bị từ chối ⇒ đọc cài đặt repo trước (ADR-0002 mục 2 đã sửa).
- Scorecard Pinned-Dependencies báo `downloadThenRun` cả với `curl ... | node -e` chỉ đọc JSON ⇒ giữ phản hồi trong biến rồi phân tích.
- `secret_scanning_non_provider_patterns`/`validity_checks` `disabled` là trạng thái chấp nhận (chi phí 0) - không phải cảnh báo.

## 6. Tiêu chí xong

- 0 cảnh báo code scanning/Dependabot/secret mở chưa có lý do trong `docs/THREAT_MODEL.md`; 0 PR Dependabot mở > 7 ngày; workflow nhánh
  mặc định xanh; `gh-ra-quet.sh --cong` thoát 0 (trừ dòng ruleset nếu điều phối chưa áp).

## 7. Kết quả (phiên nhận điền)

- **Trước / sau** (code scanning · Dependabot · secret · PR Dependabot · workflow đỏ · audit · gitleaks · tsuguard):
  trước `1 · 0 · 0 · 0 · 0 · 0 (npm + dotnet) · 0 · 0` ⇒ sau gộp PR: `2 · 0 · 0 · 0 · 0 · 0 · 0 · 0`. Code scanning #22 (Scorecard
  Pinned-Dependencies, `.standards/scripts/ci-cho.sh:89` bản v12.3.0 dùng `curl | python3`) hết nhờ sync v13.0.0; 2 cảnh báo còn mở là
  #7 Branch-Protection + #11 Code-Review đã Reopen theo mục 8 - tự đóng khi ruleset ADR-0011 được áp. Không có PR Dependabot.
- **PR**: #112 (`816dd61`, gộp 03/12/2026, CI xanh). Sau gộp + Scorecard trên `main`: #22 đã đóng; `gh-ra-quet.sh --cong` thoát 4 CHỈ vì
  #7/#11 (Scorecard high, ngày tạo cũ nên bị tính quá hạn) - đúng ngoại lệ mục 6 "trừ dòng ruleset"; hết khi ruleset được áp.
- **Dismiss có lý do**: không dismiss thêm. Giữ dismiss cũ: Fuzzing #10, Maintained #12 (`THREAT_MODEL.md` 3.4), CodeQL #1-#4
  (đã giải trình 03/12). Đã Reopen #7, #11.
- **Điều kiện ADR-0011 2.4**: `nguyentrangtinhsu` (`nguoi-duyet`) quyền **admin** trên repo ⇒ đạt. PR mở: 0 ⇒ không PR nào bị chặn.
  Ruleset `Bao ve main` id 27380272 (deletion, non_fast_forward, pull_request 0 người duyệt, required_status_checks; bypass 0); repo cho
  squash + rebase (không merge commit). Không có CODEOWNERS. Phiên điều phối áp được ngay sau khi PR này gộp.
- **Cấu hình**: secret scanning + push protection BẬT, Dependabot alerts + security updates BẬT, private vulnerability reporting BẬT,
  CodeQL bằng workflow riêng `.github/workflows/security.yml` (không bật default setup). non-provider/validity checks `disabled` - chấp
  nhận (ADR-0011 2.6).
- **Ngày**: 03/12/2026
- **Ghi chú cho phiên gửi**: `gh-ra-quet.sh --sau` chưa chạy `npm audit` khi `package.json` nằm ở thư mục con (`website/`) - tsudisk
  chạy tay (0). Đề xuất script tìm `package-lock.json` cấp 1-2.

## 8. Ghi chú riêng cho tsudisk (phiên điều phối)

- tsudisk đã làm phần lớn quy trình (phiếu mẹ mục 3). Theo ADR-0011 mục 2.3 và `SECURITY_BASELINE.md` 4.5 bước 4, Code-Review và
  Branch-Protection KHÔNG dismiss nữa: mở lại hai cảnh báo đó (Reopen), sửa `docs/THREAT_MODEL.md` mục 3.4 cho khớp (ruleset sẽ đòi
  1 người duyệt), báo điều kiện ADR-0011 2.4.
