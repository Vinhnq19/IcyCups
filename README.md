# Icy Cups

Game puzzle xếp ly hứng đá bào, làm bằng Unity cho web và Android.

**Chạy thử bản web:** https://vinhnq19.github.io/IcyCups/. Thêm `?debug` vào cuối địa chỉ để xem FPS.

Hiện mới có bộ khung MiniKit (lưu game, đổi màn hình, chuyển động, bảng FPS) với hai màn thử. Luật chơi chưa có.

- Kế hoạch và các mốc: [docs/ke-hoach-trien-khai.md](docs/ke-hoach-trien-khai.md)
- Thiết kế game: [docs/thiet-ke-da-bao.md](docs/thiet-ke-da-bao.md)
- Thiết kế bộ khung MiniKit: [docs/thiet-ke-bo-khung.md](docs/thiet-ke-bo-khung.md)
- Số đo hiệu năng: [docs/benchmark.md](docs/benchmark.md)
- Bộ AI kit: [.claude/README.md](.claude/README.md)

## Chỗ nào có gì

| Thư mục | Có gì |
|---|---|
| `Packages/com.vinhnq.minikit` | MiniKit, bộ khung tự viết để dùng lại cho game khác. `Runtime/Core` là C# thuần, không gọi Unity |
| `Assets/Scripts/View` | Phần của game. Bắt đầu đọc từ `GameRoot.cs` |
| `Assets/Scripts/Tools` | Lệnh build web và Android |

## Chạy test và build

Đóng Unity trước, trừ lệnh đầu.

```powershell
dotnet test "Packages/com.vinhnq.minikit/Tests/Dotnet~/MiniKit.Core.Tests.csproj"
```

```powershell
powershell -ExecutionPolicy Bypass -File .claude/skills/icycups-mcp/scripts/unity-batch.ps1 -Mode editmode
```

Thay `editmode` bằng `playmode`, `web`, `android`, `web-dev` hoặc `android-dev`. Bản build nằm trong `Build/`.

## Cài máy lần đầu

1. Cài [Git for Windows](https://git-scm.com/download/win) và Python 3.10 trở lên. Nếu gõ `python` mà Microsoft Store mở ra thì tắt `python.exe` trong App execution aliases của Windows.
2. Cài đúng bản Unity ghi trong `ProjectSettings/ProjectVersion.txt`, kèm Web Build Support và Android Build Support.
3. Clone repo rồi mở bằng Unity Hub.
4. Chạy `python .claude/tools/check_kit.py`, thấy `OK` là bộ AI kit chạy được.
5. Muốn AI điều khiển Unity Editor thì cài thêm gói MCP for Unity vào project, rồi bấm **Window > MCP for Unity > Start Server** mỗi lần mở Editor. Gói này chưa có trong project.
6. Unity nằm ngoài thư mục mà Unity Hub biết thì đặt biến môi trường `UNITY_EXE` trỏ tới `Unity.exe`.
