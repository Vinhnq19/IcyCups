# Nhật ký: Quang Vinh

## 2026-12-31 · main (thiết kế bộ khung và kế hoạch K1, chưa commit)
- Đã làm: phỏng vấn người dùng, viết `docs/thiet-ke-bo-khung.md`; người dùng chọn DI nối tay, xu và mạng là phần gắn thêm.
- Thêm: tính năng tách thành module chép rời được, `AI.md` để đề xuất VContainer, module Ads (Icy Cups không dùng), `docs/hoc/quang-cao.md`.
- Chưa verify: chưa có code; `localStorage` trên itch có còn sau khi đăng bản mới hay không.
- Thiết kế đã duyệt: cập nhật kế hoạch mục 3 và rule kiến trúc, đổi `DaBao.*` thành `IcyCups.*`. Bỏ 3 skill `challenge`, `clarify`, `code-style`, chuyển phần riêng của dự án sang `CLAUDE.md` và `rules/csharp.md`.
- Vướng: `guard.py` cấm sửa `Packages/`, người dùng phải tự mở cho MiniKit.
- Tiếp theo: chờ duyệt `plans/2026-12-31-minikit-k1.md`.

## 2026-12-31 · chore/ai-kit
- Đã làm: cài bộ AI kit, tiền tố `icycups-`, chỉnh theo kế hoạch bản Unity.
- Verify: `check_kit.py` OK, 3 hook chạy đúng lệnh trong `settings.json`, `unity-batch.ps1 -Mode compile` qua. Chưa verify: chạy test thật (project chưa có test), MCP for Unity (chưa cài gói).
- Lưu ý: lượt chạy test làm Unity tự nâng `Assets/Settings/PC_RPAsset.asset` từ bản 12 lên 13, đây là thay đổi bình thường.
- Tiếp theo: gộp nhánh này vào `main`; chốt tên khối code trước mốc 0.
