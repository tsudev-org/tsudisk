# PLAN.md - Kế hoạch chuyển đổi TsuDEV → TsuMIND

> **Agent ở repo con đọc bản này trong `.standards/docs/`:** đây là kế hoạch TOÀN HỆ của repo bộ quy ước, không phải
> kế hoạch của repo bạn (kế hoạch của bạn là `docs/PLAN.md` ở gốc repo bạn). Việc của repo bạn đến qua phiếu `TM7`
> trong `logs/handover/` của chính repo bạn.

> Nguồn sự thật về tiến độ theo Phase (`AGENT_PROTOCOL.md` mục 4.2). Một ngữ cảnh làm MỘT Phase; xong Phase đánh `[x]`,
> cập nhật `logs/STATE.md`, commit, viết phiếu bàn giao rồi DỪNG.
> Đặc tả: [`TSUMIND_MIGRATION.md`](TSUMIND_MIGRATION.md) (mục 0.3 có quyết định + ánh xạ task P0-P11).
> Đặt tên: [`NAMING_CONVENTION.md`](NAMING_CONVENTION.md). Chủ dự án chốt làm ngay, 27/11/2026 (D-08).

Ký hiệu: **[OWNER]** chỉ chủ dự án làm được (đăng nhập, 2FA, tạo token, bấm Allow, thanh toán - R-05).
**[Gx]** cổng phê duyệt ở `TSUMIND_MIGRATION.md` R-04.

## Phase TM1 - Nền móng: quy ước đặt tên, kế hoạch, bộ logo

- [x] `docs/NAMING_CONVENTION.md` v1.1.0: danh mục mọi sản phẩm (mục 3.4), chốt mục 17
- [x] `docs/TSUMIND_MIGRATION.md` v1.1: mục 0.3 quyết định D-08..D-12, hạ tầng thật, ánh xạ Phase
- [x] `scripts/check-naming.sh` (cảnh báo mặc định, `NAMING_STRICT=1` chặn, `NAMING_LEGACY=1` quét tên cũ)
- [x] Bộ logo `assets/brand/tsumind/`: nguồn (ảnh gốc + SVG vẽ tay), `build.mjs` (tách nền giả + watermark, AVIF/WebP/PNG,
      favicon 7 lớp, PWA + maskable, icon app, og-image, avatar), `--check` không cần phụ thuộc chạy trong CI
- [x] `BRAND_ASSETS.md` mục 16, `AGENTS.md`, `00-INDEX.md`, `CHANGELOG.md`, `VERSION` 10.0.0, `MANIFEST.sha256`

**Nghiệm thu:** `check-standards.sh` + `build.mjs --check` xanh ở CI; PR merge; nhãn `v10.0.0`.

## Phase TM2 - Sổ tay nhận diện thương hiệu + quy chuẩn giao diện thống nhất

- [x] [OWNER] Bộ logo: chủ dự án giao **bộ logo chính thức + Sổ tay** 27/11/2026 (thay bộ thử TM1); nguồn ở
      `assets/brand/tsumind/source/`, `build.mjs` sinh 75 tệp. Chốt: văn bản giữ `TsuMIND`, phông theo Sổ tay
- [x] `v10.2.0` (28/11/2026): chuẩn hoá lại bộ logo từ **5 hình chủ dự án chốt** (bộ zip xén mất nửa dưới con cú):
      `source/original` → `tools/make_masters.py` (Real-ESRGAN x4, tách nền, squircle siêu elip) → `source/master` →
      `build.mjs` 122 tệp (AVIF/WebP/PNG, `.ico`, `.icns`, Linux hicolor, Android adaptive + themed, logo ngang nền sáng)
- [x] `docs/BRAND_GUIDELINES.md` v1.0.0: biến thể, vùng an toàn, cỡ tối thiểu, hệ màu Sổ tay (Midnight Navy `#0A1B3D`,
      Deep Circuit Blue `#13408A`, Electric Blue `#1E9BFF`, Neon Cyan `#3CD2F5`, Chrome Silver `#E4EAF4`, Slate Gray
      `#5B6B85`) + bảng WCAG đo được, phông Exo 2 / Inter / JetBrains Mono, giọng văn, điều cấm, bảo hộ, đa nền tảng
- [x] Token: `tokens/products/tsumind.json` (hue 249 Electric Blue, Exo 2); `tsudev.json` giữ với `supersededBy` tới
      Phase TM6 (repo `tsudev` đọc cứng tệp này); tên sản phẩm viết liền; `gen-product-palette` + `check-products` +
      `check-contrast` xanh
- [x] Quy chuẩn bố cục chung: `DESIGN_SYSTEM.md` mục 3.1 (header, nội dung, chân trang, nút, overlay một lớp, thang
      z-index, không chồng lấn) + `ECOSYSTEM_IDENTITY.md` mục 4.4 (khối "Thuộc hệ sinh thái TsuMIND")

**Nghiệm thu:** chủ dự án duyệt sổ tay; cổng tương phản xanh; PR merge (MINOR).

## Phase TM3 - Hồ sơ pháp lý và công bố hệ sinh thái số

- [x] Tra văn bản HIỆN HÀNH (nguồn chính thức): Luật Bảo vệ dữ liệu cá nhân 2025 + nghị định hướng dẫn (thay phần lớn
      NĐ 13/2023), NĐ 52/2013 + 85/2021 (TMĐT, thông báo website với Bộ Công Thương), Luật An ninh mạng, Luật ATTT mạng,
      NĐ 147/2024 (dịch vụ Internet), cơ quan quản lý sau sáp nhập (Bộ KH&CN thay Bộ TT&TT)
- [x] `docs/LEGAL_COMPLIANCE.md` + `templates/legal/`: thông tin chủ sở hữu (chân trang), chính sách bảo vệ DLCN,
      điều khoản sử dụng, chính sách an toàn thông tin, hồ sơ đánh giá tác động xử lý DLCN (Bộ Công an - A05), mẫu
      thông báo website (online.gov.vn), quy trình xử lý yêu cầu của chủ thể dữ liệu
- [x] Phiếu sang repo `tsudev` đưa khung nội dung vào chân trang, `/terms`, `/privacy`, `/security`
- [x] Ghi rõ: tài liệu mẫu không thay tư vấn pháp lý; [OWNER] ký, nộp, khai MST

**Tiến độ 28/11/2026:** [OWNER] còn treo ký/nộp/khai MST, luật sư rà soát, đóng mục "cần xác minh" (`LEGAL_COMPLIANCE.md` mục 8).

**Nghiệm thu:** mỗi nghĩa vụ có trích dẫn điều khoản + ngày tra; chủ dự án duyệt; PR merge.

## Phase TM4 - Kiểm kê + zone `tsumind.com` + `tsumind-infra`

- [x] [OWNER] Tạo API token Cloudflare có hạn, lưu `~/.config/tsudev/cloudflare-tsumind.env` (`KEY=VALUE`, 600, khoá
      `CLOUDFLARE_API_TOKEN`, `CLOUDFLARE_ACCOUNT_ID`, `TSUMIND_CF_ZONE_ID`) - kiểm 28/11/2026: `active`, hết hạn
      27/12/2026, đọc được zone `tsumind.com` (active, đúng account, 0 bản ghi DNS). Đầu TM4 dò quyền ghi thật
- [ ] [OWNER] **Cấp token Cloudflare mới** ở `~/.config/tsumind/cloudflare.env`, quyền theo `TSUMIND_MIGRATION.md` mục 0.7
      (tệp cũ `~/.config/tsudev/cloudflare-tsumind.env` bị thu hồi trong đợt xoay 29/11, kiểm 30/11: `Invalid API Token`).
      **Chặn mọi việc Cloudflare của TM4/TM6/TM10**
- [ ] [OWNER] 2FA passkey; auto-renew + transfer lock; xác minh email ICANN
- [x] Repo `tsumind-infra` dựng xong trên máy (commit `ada13dd`, 30/11/2026): `iac/zone-tsumind`, `iac/zone-tsudev`,
      `scripts/` (apply-zone kế hoạch/áp, inventory che IP gốc, verify-public, gh-snapshot/url-audit/rename-repos), test API
      giả, CI, runbook `zone-tsumind`/`org-rename`, ADR-0001 (IaC JSON + script, không xoá, gộp rule theo `ref`)
- [x] Đẩy `tsumind-infra` lên GitHub bằng tài khoản admin org `tsudev-tsudev` đã đăng nhập trên máy (30/11/2026, CI xanh, PR #1 ảnh chụp admin).
  Repo private gói Free không tạo được ruleset (403 "Upgrade to GitHub Pro") - giống `agent-kb`; chấp nhận, chỉ admin org ghi được
- [ ] `inventory/` P0-T02..T06 sinh bằng API (`scripts/inventory.sh`) - chờ token
- [ ] Phần A: DNSSEC, Full (strict), TLS 1.2+/1.3, Always HTTPS, CT monitoring, WAF free + custom rules (Log trước),
      rate limit `id.`, Bot Fight, header bảo mật, `security.txt`, Email Routing + SPF/DMARC (`p=reject` ngay vì chưa có nguồn
      gửi - giống `tsudev.com`; khai ở `iac/zone-tsumind/zone.json`), Resend gửi đi,
      `v=spf1 -all` cho subdomain không gửi thư, Web Analytics, Notifications, CAA sau khi đối chiếu CA
- [x] IaC: chọn JSON khai báo + script đối chiếu thay OpenTofu (ADR-0001 của `tsumind-infra`: không state, không phụ thuộc mới)
- [ ] Workflow lệch định kỳ (`apply-zone.sh` mã thoát 2) + sao lưu DNS tuần - sau khi có secret `CLOUDFLARE_API_TOKEN` chỉ-đọc ở repo
- [ ] Trang giữ chỗ `tsumind.com` (Worker tĩnh, header bảo mật đủ) cho tới TM6

**Nghiệm thu:** danh mục cuối Phần A đạt (trừ HSTS preload - G4); chi phí 0 đồng.

## Quyết định chủ dự án 28/11/2026 (D-11, D-12, D-13)

- **D-11 Đổi tên repo bộ quy ước.** Làm phẳng thư mục máy (bỏ lớp `~/projects/tsudev-standards/` trùng tên, thư mục dự án
  `MUST` trùng slug repo - `NAMING_CONVENTION.md` mục 6.2) là việc riêng **Phase TM-L**, chỉ làm khi cả ba phiên đã dừng
  (đổi đường dẫn làm mất thư mục memory/lịch sử phiên gắn theo đường dẫn). Đổi tên repo GitHub
  `tsudev-standards` → `tsumind-standards` **gộp vào quyết định TM8** (một ADR chung với org), KHÔNG đổi lẻ trước đó: đổi lẻ rồi
  đổi org là hai tầng chuyển hướng. Khi đổi, `tsudev-standards` vào danh sách tên bất khả xâm phạm (`AGENTS.md` mục 4,
  `~/.claude/CLAUDE.md`).
- **D-12 Mọi agent bám kế hoạch TM.** Ba kênh: (1) cổng kiểm đặt tên chặn tên `tsudev` mới (`check-naming.sh`, phiên B);
  (2) phiếu `TM7` có checklist + tiêu chí nghiệm thu gửi từng repo (phiên B); (3) bảng theo dõi `logs/TM7_TRACKER.md`
  đo định kỳ. Repo nào đang có phiên Claude khác thì `SendMessage`, không sửa hộ.
- **D-13 Ba phiên song song, tự chủ đến 00:00 ngày 29/11/2026 (giờ VN).** Chủ dự án ủy quyền cả ba phiên tự chọn phương án
  chuyên nghiệp/hiện đại/tối ưu và KHÔNG dừng hỏi lại; chỉ dừng ở HARD STOP bảo mật (`~/.claude/CLAUDE.md`), việc [OWNER]
  (ghi lại, làm việc khác), hoặc đúng giờ chốt. **Ngoại lệ có thời hạn** cho "xong Phase thì DỪNG chờ /clear"
  (`AGENT_PROTOCOL.md` mục 4.2): trong cửa sổ này xong Phase thì chốt tệp rồi tự sang mục kế, ngữ cảnh nặng thì tự nén
  (`/compact` tự động ở 300K) và đọc lại tệp làn của mình. Phân công + chống giẫm chân: [`logs/lanes/README.md`](../logs/lanes/README.md).

| Phiên | Tên | Làn (Phase) | Prompt |
| --- | --- | --- | --- |
| A | `TM-A-ha-tang` | TM4 (zone, `tsumind-infra`, IaC), sở hữu PLAN/STATE/VERSION/CHANGELOG/MIGRATION, phát hành | `logs/lanes/A_ha-tang.md` |
| B | `TM-B-phieu-repo` | TM5/TM6/TM7: phiếu sang repo sản phẩm, `check-naming.sh`, `TM7_TRACKER.md` | `logs/lanes/B_phieu-repo.md` |
| C | `TM-C-to-chuc-phan-phoi` | TM8/TM9/TM10: ADR org + đổi tên repo, cầu nối gói, redirect/SEO/email, phiếu gói | `logs/lanes/C_to-chuc-phan-phoi.md` |

## Quyết định chủ dự án 30/11/2026 (D-14..D-18) - chi tiết `TSUMIND_MIGRATION.md` mục 0.4-0.7

- **D-14** ủy quyền toàn phần, phiên điều phối làm liên tục TM4-TM11 không dừng hỏi (trừ HARD STOP bảo mật, [OWNER]); ngoại lệ
  "xong Phase thì DỪNG" của D-13 kéo dài tới hết TM11. Việc của repo nào thì phiếu sang repo đó.
- **D-15** đổi toàn bộ `*.tsudev.com` → `*.tsumind.com`; cũ chỉ còn 301 vĩnh viễn.
- **D-16** đổi định danh app/gói đã phát hành (`com.tsudev.<x>` → `com.tsumind.<x>`, winget/Scoop/APT/Homebrew theo cầu nối); khoá giữ.
- ~~D-17~~ thay bằng **D-18**: mọi tên `tsudev` → `tsumind`, kể cả **đổi tên org** `tsudev-org` → `tsumind-org` và repo `tsudev*`
  → `tsumind*` (quy trình an toàn mục 0.6); token chủ dự án cấp đặt ở `~/.config/tsumind/` (mục 0.7).

## Phase TM5 - Danh tính `id.tsumind.com`

- [ ] P3-T01..T12: đa issuer, chung kho người dùng, cookie `__Host-`, OAuth Google/GitHub/Apple thêm redirect URI mới
      (giữ cũ), WebAuthn Related Origins hoặc đăng ký lại passkey (ADR), CORS/CSP, email xác thực
- [x] Phiếu sang repo `tsudev`: `logs/handover/20261130-TM56_tsumind-com-id-website-chuyen-huong.md` (TM5 + TM6 + TM10 phần web)

## Phase TM6 - Website gốc `tsumind.com`

- [ ] Repo `tsudev`: `config/topology.json` thêm domain mới, rebrand hiển thị, SEO, logo TM1, trang pháp lý TM3,
      `/security` có Tuyên bố liên tục khoá (P7-T03), danh bạ `/apps` dùng tên chuẩn
- [ ] Chạy song song `tsudev.com` ↔ `tsumind.com`; nghiệm thu `curl` từng subdomain (P1-T40)

## Phase TM7 - Từng repo sản phẩm

- [x] Phiếu `TM7` **bản 3** (D-15..D-18: thêm tên miền, định danh app/gói, cầu nối gói, URL GitHub sau đổi tên org) ghi đè bản 1-2 - phát 30/11/2026 (phiếu gốc `20261130-TM7R`, chủ dự án yêu cầu đẩy nhanh, áp mọi repo hệ):
      26 repo nhận `logs/handover/20261130-TM7_doi-ten-tsudev-tsumind.md` (17 repo sản phẩm/thư viện/gói/org + 7 repo
      TsuGameLabs; mẫu `docs/templates/TM7_PHIEU_REPO.md`). Dự án riêng/khách hàng: không đổi (chủ dự án 30/11/2026)
- [x] `check-naming.sh`: `NAMING_LEGACY=full` quét mọi dạng tên cũ, bỏ qua `.standards/`, sửa lỗi dừng sớm khi > 50 dòng (`v10.5.0`)
- [x] Bảng theo dõi: [`logs/TM7_TRACKER.md`](../logs/TM7_TRACKER.md)
- [ ] Mỗi repo: PR TM7 merge, `NAMING_LEGACY=full NAMING_STRICT=1` xanh trong CI (đo lại vào tracker)
- [ ] Phần chờ của mỗi repo (URL `tsumind.com`, `id.`, updater cầu nối, gói) mở khoá theo TM4/TM5/TM6/TM9

**Nghiệm thu TM7:** mọi dòng tracker `XONG`; phần chờ đã ghi `Phase TM7b` trong `docs/PLAN.md` của từng repo.

## Phase TM8 - Tổ chức GitHub + CI/CD

- [x] Chọn phương án: **đổi tên org** `tsudev-org` → `tsumind-org` (D-18), quy trình 6 bước `TSUMIND_MIGRATION.md` mục 0.6
- [x] `sync-standards.sh` chịu được đổi tên repo (tarball `*-standards-*`) + đồng bộ `check-naming.sh` (`v10.6.0`)
- [x] Bước 0 bỏ qua theo đường ngắn (`tsumind-infra/runbooks/org-rename.md`): tên `tsumind-org` còn trống, đổi tên thẳng chiếm tên tức thì
- [x] Quyền GitHub: dùng tài khoản admin org `tsudev-tsudev` đã đăng nhập `gh` (`GH_TOKEN=$(gh auth token --user tsudev-tsudev)`), không cần `github.env`;
  ảnh chụp đầy đủ trước đổi tên (20 repo `tsudev-org`, TsuGameLabs) đã commit `tsumind-infra` 1d7e3b1
- [x] [OWNER] Bước 2: chủ dự án đổi tên org trên web `tsudev-org` → `tsumind-org` (30/11/2026, giữ id 354357974, 2FA bắt buộc giữ nguyên)
- [x] Bước 1 (điều phối, 30/11/2026): chụp ruleset GitHub trước đổi tên + kiểm kê URL `github.com/tsudev-org` (1717 dòng / 31 repo)
      ở `tsumind-infra/inventory/github/`; công cụ bước 3-5 sẵn: `gh-rename-repos.sh`, `gh-snapshot.sh --diff`, `gh-url-audit.sh`
- [x] Bước 3a (điều phối, 30/11/2026): đổi tên 11 repo (`tsudev`, `tsudev-standards`, `tsudev-ui-flutter`, 8 repo `TsuGameLabs/tsudev-*`),
      chạy lại 0 thay đổi; URL cũ (trang, codeload, raw, Releases, `releases/latest` của updater) kiểm còn chuyển hướng
- [x] Bước 3b: bộ quy ước `v10.7.0` mặc định `tsumind-org/tsumind-standards` (`sync-standards.sh`, README, SYNC, schema token)
- [x] Bước 3d: đổi `git remote` trên máy cho 28 repo trong `~/projects` + `~/agent-kb`, `ls-remote` từng repo đạt
- [x] Bước 3c: ghi mục 8 "THÔNG BÁO B11" vào phiếu TM7 của 26 repo (số dòng + dòng GÃY thật: 86 dòng `certificate-identity-regexp`, `uses: tsudev-org/.github`, `--repo` ở 13 repo); không có phiên repo con đang chạy
- [x] Bước 4: `gh-snapshot.sh --diff` trước/sau: tsumind-org (20 repo) và TsuGameLabs đều "Không lệch"; không thấy OIDC subject ghi cứng tên org
- [ ] [OWNER] Render: mở dịch vụ › Settings kiểm repo nối đúng, deploy thử (tích hợp gắn theo ID cài đặt nên dự kiến chạy tiếp)
- [ ] [OWNER] Bước 5: khi `grep github.com/tsudev-org` = 0 và CI xanh - tạo lại org trống `tsudev-org` chặn chiếm tên
- [ ] ADR gộp D-11: đổi tên repo `tsudev-standards` → `tsumind-standards` cùng org (kế hoạch nâng tag script đồng bộ,
      giữ chuyển hướng, thêm tên cũ vào danh sách bất khả xâm phạm). Làm ở phiên C; thực thi sau khi chủ dự án chốt org

## Phase TM9 - Khoá ký liên tục + phân phối gói

- [ ] Tuyên bố liên tục khoá ký bằng khoá hiện tại; KHÔNG xoay khoá (D-06)
- [ ] winget `tsumind.*` mới + cầu nối ID cũ (G8), Scoop/Homebrew/APT-RPM gói `tsumind-*` + gói chuyển tiếp

## Phase TM10 - Chuyển hướng, SEO, email, thông báo

- [ ] Redirect Rules `tsudev.com` → `tsumind.com` theo từng host đã ổn định, ngoại lệ API/JWKS/`.well-known`;
      Search Console Change of Address; email `@tsumind.com` (giữ forwarding `@tsudev.com` vĩnh viễn)

## Phase TM11 - Nghiệm thu + ngừng dần

- [ ] P10-T01..T08; sau tối thiểu 30 ngày (D-10) gỡ tài nguyên thay thế; GIỮ VĨNH VIỄN `tsudev.com` + redirect + khoá
      công khai cũ

## Phase TM-L - Làm phẳng thư mục bộ quy ước (D-11)

- [ ] CHỈ làm khi cả ba phiên A/B/C đã dừng và không còn nhánh/worktree mở. Kiểm kê đường dẫn cứng (`grep` `~/projects/tsudev-standards`
      trong `~/.claude`, `~/agent-kb`, script cục bộ, repo con, hook, slug `akb`)
- [ ] Chuyển tệp lạc ở thư mục vỏ (`.claude`, logo, zip, spec AKB) vào `~/projects/_archive/tsudev-standards-vo/`, đưa repo
      lên `~/projects/tsumind-standards/` (hoặc tên theo ADR TM8), cập nhật mọi đường dẫn cứng, `akb` slug, memory phiên
- [ ] Nghiệm thu: `check-standards.sh` + `sync-standards.sh --check` ở một repo con chạy đạt từ đường dẫn mới
