# Bộ AI kit của Icy Cups

Claude Code tự đọc thư mục này. Antigravity, Codex và các agent khác đi vào qua `AGENTS.md` ở gốc repo.

## Có gì

| Phần | Việc |
|---|---|
| `CLAUDE.md` | Luật chung, nạp ở mọi phiên |
| `rules/` | Luật riêng, chỉ nạp khi đụng đúng loại file |
| `skills/` | 10 quy trình `icycups-*` |
| `agents/` | `icycups-explorer` tìm kiếm, `icycups-reviewer` soát diff |
| `hooks/session_start.py` | Đầu phiên đưa nhánh, mục lục memory và log gần nhất vào |
| `hooks/skill_router.py` | Gợi ý skill hợp với câu vừa gõ |
| `hooks/guard.py` | Chặn sửa tay scene, prefab, file sinh tự động; chặn số thực và UnityEngine trong lõi |
| `memory/` | Quyết định, kế hoạch đang làm, nhật ký phiên |
| `tools/check_kit.py` | Tự kiểm tra bộ kit |

Hook chỉ chạy trong Claude Code, và `guard.py` chỉ xem các lệnh sửa file, không xem lệnh shell.

## Dùng hằng ngày

1. Tạo nhánh: `git checkout -b feat/<tên-việc>`.
2. Mở phiên mới cho mỗi việc, nói rõ muốn gì và thế nào là xong. Ví dụ: "Làm mốc 1, bước A của lưới hạt. Xong khi test bảo toàn hạt chạy qua."
3. Việc lớn thì duyệt kế hoạch trước. AI viết nó vào `memory/plans/`.
4. Trước khi gộp: "Dùng icycups-reviewer soát nhánh này".
5. Hết phiên: "Ghi log". Một hai ngày một lần, mở phiên mới và gõ `dream` để AI rút kinh nghiệm; nó chỉ ghi những mục được duyệt.

Đừng để hai agent cùng sửa một file hoặc cùng điều khiển Unity Editor.

## Riêng từng máy, không lên git

- `CLAUDE.local.md`: chỉ dẫn riêng của máy.
- `.claude/settings.local.json`: tắt bớt skill hay plugin cá nhân.
- `.claude/memory/local/`: đường dẫn, ghi chú riêng.

## Sửa bộ kit

Sửa xong chạy `python .claude/tools/check_kit.py`, ra `OK` mới commit. Thêm luật vào hook thì thêm ca kiểm tra vào file đó.
