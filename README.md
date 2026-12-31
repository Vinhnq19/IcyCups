# Icy Cups

Game puzzle xếp ly hứng đá bào, làm bằng Unity cho web và Android.

- Tình hình dự án: [DOC-TRUOC.md](DOC-TRUOC.md)
- Kế hoạch bản Unity: [docs/ke-hoach-trien-khai.md](docs/ke-hoach-trien-khai.md)
- Bộ AI kit: [.claude/README.md](.claude/README.md)

## Cài máy lần đầu

1. Cài [Git for Windows](https://git-scm.com/download/win) và Python 3.10 trở lên. Nếu gõ `python` mà Microsoft Store mở ra thì tắt `python.exe` trong App execution aliases của Windows.
2. Cài đúng bản Unity ghi trong `ProjectSettings/ProjectVersion.txt`, kèm Web Build Support và Android Build Support.
3. Clone repo rồi mở bằng Unity Hub.
4. Chạy `python .claude/tools/check_kit.py`, thấy `OK` là bộ AI kit chạy được.
5. Muốn AI điều khiển Unity Editor thì cài thêm gói MCP for Unity vào project, rồi bấm **Window > MCP for Unity > Start Server** mỗi lần mở Editor. Gói này chưa có trong project.
6. Unity nằm ngoài thư mục mà Unity Hub biết thì đặt biến môi trường `UNITY_EXE` trỏ tới `Unity.exe`.
