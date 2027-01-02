# Nhật ký: Quang Vinh

## 2027-01-02 · chore/dream-0102 (gộp vào main)
- Đã làm: chạy dream, người dùng duyệt cả 7 mục (xem `dream-log.md`). Commit luôn gói MCP for Unity v10.4.0, `.mcp.json` trống và các file cấu hình Unity tự ghi.
- Verify: `check_kit.py` OK, chạy lại script dream trên 4 phiên, thử hook với câu thật của người dùng.
- Chưa verify: không chạy lại test Unity, vì không đụng tới C#.
- Tiếp theo: mốc 2, chờ người dùng bảo.

## 2027-01-02 · feat/ice-grid (gộp vào main)
- Đã làm: mốc 1, đủ 8 bước: `IcyCups.Core` với `IceGrid` và ba cách duyệt, bản ghi điểm chạm, đối chiếu với bản HTML, `GridView`, `GridBench`, số đo trong `docs/benchmark.md`. Chọn cách C. Shader đá đủ, người dùng đã duyệt ảnh.
- Soát chéo (Astra, icycups-reviewer) tìm ra: C# lệch một nhịp so với bản HTML, và script xuất mẫu lệch y hệt nên test vẫn qua. Script giờ gọi thẳng `step()` của bản HTML.
- Bẫy đo: bài đo phần lớn chạy lúc đá đứng yên thì tôn cách B, C lên; cửa sổ Chrome bị che thì trang ngừng vẽ và bài đo đứng; mỗi ván mẫu phải có hạt trống cả hai bên; `ProfilerRecorder` đọc trong vòng `EditorApplication.Step()` luôn ra 0, kể cả khi cố ý tạo rác.
- Verify: `dotnet test` 46/46, EditMode 235/235, PlayMode 6/6; bản web và APK thường trên Chrome máy tính, Chrome Oppo, APK Oppo.
- Chưa verify: Profiler trên Android, Safari, file lưu sau khi tắt hẳn app.
- Tiếp theo: xem mục trên.

## 2027-01-01 · fix/minor-issues (gộp vào main)
- Đã làm: sửa 6 lỗi nhẹ: lưu khi mất focus, nhận ra định dạng lưu mới hơn, ba ngón lúc game khựng, phím Enter lúc chuyển màn, `ReducedMotion` giữa chừng, bộ nghe sự kiện web bị trùng. Siết ba test yếu ở `KitTests`, `TweensTests`, `MainSceneTests`.
- Không sửa: lỗi `fsync` bị Unity bỏ qua. Phải gọi thẳng `libc` mà chưa test được trên máy thật, gọi sai thì hỏng mọi lần lưu trên Android.
- Verify: `dotnet test` 149/149, EditMode 186/186, PlayMode 4/4, `node --test` 2/2.
- Chưa verify: bản web và APK có các sửa này, mất focus trên Android, hai tab trên trình duyệt thật, file lưu sau khi tắt hẳn app.
- Tiếp theo: build lại web và APK rồi thử các mục trên.

## 2027-01-01 · fix/save-safety (gộp vào main)
- Đã làm: review chéo toàn bộ code với Astra 6.3, rồi sửa 4 lỗi lưu game: hai tab ghi đè nhau, xóa thất bại làm mất bản dự phòng, ghi đè file hỏng khi chưa giữ được bản sao, ghi lỗi mà không báo (`ISave.Status`).
- Verify: `dotnet test` 142/142, EditMode 174/174, PlayMode 3/3; phá thử 15 chỗ trong `SaveService` đều bị test bắt.
- Chưa verify: hai tab trên trình duyệt thật, file lưu trên APK sau khi tắt hẳn app. Bản web và APK đang có chưa gồm các sửa này.
- Tiếp theo: các lỗi nhẹ, xem mục trên.

## 2026-12-31 · gộp K1 và K2 vào main
- Đã làm: reviewer soát phần bảng FPS, sửa 5 lỗi nhỏ (xóa file lưu, nút xóa, hai bài test yếu, `package.json` thiếu gói cần có); công khai 4 tài liệu.
- Verify: `dotnet test` 120/120, EditMode 152/152, PlayMode 2/2.
- Lưu ý: bản web trên GitHub Pages và APK build trước 5 sửa này.
- Tiếp theo: mốc 1 trên nhánh mới từ `main`, chờ người dùng bảo.

## 2026-12-31 · feat/minikit-k2 (bảng FPS)
- Đã làm: `DebugPanel`, `FrameStats`, `FrameRate`, xóa file lưu (`SaveService.Erase`), lệnh build `web-dev` và `android-dev`; đăng bản web 3 có `?debug`.
- Verify: `dotnet test` 118/118, EditMode 149/149, PlayMode 2/2; bảng và nút xóa chạy trên web.
- Verify thêm: Oppo A78 chạy web 90 FPS (người dùng đọc), APK 60 FPS (đo qua `adb`). Đã xóa `SampleScene`, `Readme.asset`, `TutorialInfo`.
- Chưa verify: ba ngón tay, file lưu trên APK sau khi tắt hẳn app, nối Profiler với Editor.
- Tiếp theo: mốc 1, chờ người dùng bảo.

## 2026-12-31 · feat/minikit-k2
- Đã làm: K2 của MiniKit (`Kit`, `ScreenFlow`, `Tweens`, lưu ra file và `localStorage`), `GameRoot` với hai màn thử, lệnh build web và Android, bản web trên GitHub Pages. Sửa 6 lỗi reviewer nêu.
- Verify: `dotnet test` 103/103, EditMode 124/124, PlayMode 2/2. Trên web thật: lưu, đổi màn, file hỏng, bị chặn lưu, đăng bản mới vẫn giữ số.
- Chưa verify: APK trên điện thoại, FPS thật, Safari, chạm thật trên điện thoại.
- Lưu ý: `docs/` và `DOC-TRUOC.md` vẫn cố ý chưa commit. Nhánh code chưa push, chỉ `gh-pages` đã push.
- Tiếp theo: người dùng thử theo `docs/hoc/minikit-k2.md`, rồi mốc 1.

## 2026-12-31 · feat/minikit-k1
- Đã làm: K1, phần lõi MiniKit (đồng hồ, số ngẫu nhiên, state machine, lưu game, bảng chữ), `AI.md`, `strings.csv`. Sửa các lỗi reviewer tìm ra, có hai lỗi mất dữ liệu.
- Verify: `dotnet test` 68/68, Unity EditMode 71/71, `check_kit.py` OK. Chưa verify: bản web, Android, chỗ lưu thật.
- Lưu ý: `docs/` và `DOC-TRUOC.md` cố ý chưa commit, vì repo công khai và người dùng chưa quyết.
- Tiếp theo: K2 (`GameRoot`, màn hình, chuyển động, chỗ lưu thật).

## 2026-12-31 · main (thiết kế bộ khung và kế hoạch K1, chưa commit)
- Đã làm: phỏng vấn người dùng, viết `docs/thiet-ke-bo-khung.md`; người dùng chọn DI nối tay, xu và mạng là phần gắn thêm.
- Thêm: tính năng tách thành module chép rời được, `AI.md` để đề xuất VContainer, module Ads (Icy Cups không dùng), `docs/hoc/quang-cao.md`.
- Chưa verify: chưa có code; `localStorage` trên itch có còn sau khi đăng bản mới hay không.
- Thiết kế đã duyệt: cập nhật kế hoạch mục 3 và rule kiến trúc, đổi `DaBao.*` thành `IcyCups.*`. Bỏ 3 skill `challenge`, `clarify`, `code-style`, chuyển phần riêng của dự án sang `CLAUDE.md` và `rules/csharp.md`.

## 2026-12-31 · chore/ai-kit
- Đã làm: cài bộ AI kit, tiền tố `icycups-`, chỉnh theo kế hoạch bản Unity.
- Verify: `check_kit.py` OK, 3 hook chạy đúng lệnh trong `settings.json`, `unity-batch.ps1 -Mode compile` qua. Chưa verify: chạy test thật (project chưa có test), MCP for Unity (chưa cài gói).
- Lưu ý: lượt chạy test làm Unity tự nâng `Assets/Settings/PC_RPAsset.asset` từ bản 12 lên 13, đây là thay đổi bình thường.
- Tiếp theo: gộp nhánh này vào `main`; chốt tên khối code trước mốc 0.
