# Quyết định và bẫy

Quyết định về game và kiến trúc đã có ở `docs/ke-hoach-trien-khai.md` mục 1 và 3, không chép lại ở đây.

### Không dùng event bus, service locator, DI
- Luật: `GameRoot` tự nối các khối, View đọc danh sách sự kiện dạng struct.
- Vì sao: đọc một file là hiểu; thứ tự sự kiện rõ nên chạy lại được. Người dùng chọn lại DI nối tay cho MiniKit ngày 31/12/2026; đủ hai dấu hiệu ở mục 10 của `docs/thiet-ke-bo-khung.md` thì đề xuất VContainer, không tự đổi.
- Nếu vi phạm: khó giữ kết quả giống nhau khi chạy lại bản ghi.
- Nguồn: `docs/ke-hoach-trien-khai.md` mục 3. Mẫu Unity chung của bộ kit có `Services` và `EventBus`, ở đây bỏ.
- Phạm vi: toàn bộ code.

### Giữ Unity 6000.3.15f1
- Luật: không nâng Editor khi người dùng chưa đồng ý, dù máy có bản mới hơn.
- Vì sao: 6.3 là bản LTS, lõi C# thuần không cần tính năng mới.
- Nếu vi phạm: Unity chuyển đổi project, khó quay lại; một số API trong `guard.py` cũng đổi.
- Nguồn: `docs/ke-hoach-trien-khai.md` mục 3.
- Phạm vi: `ProjectSettings/`, `Packages/`.

### Bẫy: `.gitignore` bỏ qua mọi `*.csproj`
- Luật: khi tạo project `dotnet test` cho lõi, thêm ngoại lệ `!<đường dẫn>.csproj`.
- Vì sao: `.gitignore` của Unity coi `.csproj` là file sinh tự động.
- Nếu vi phạm: test chạy trên máy này nhưng clone về thì thiếu.
- Nguồn: đọc `.gitignore` ngày 31/12/2026.
- Phạm vi: mốc 0, project test ngoài Unity.

### Bẫy: lưu game, "đọc lỗi" không phải "không có file"
- Luật: `ISaveStore.Read` trả `Failed` khi không chắc; chỉ trả `Missing` khi biết chắc không có file.
- Vì sao: coi lỗi đọc là người chơi mới thì lần ghi sau đè mất tiến trình.
- Nếu vi phạm: người chơi mất dữ liệu mà không có cảnh báo.
- Nguồn: reviewer soát nhánh K1 ngày 31/12/2026, đã tái hiện bằng test trong `SaveDamageTests`.
- Phạm vi: mọi lớp chạy `ISaveStore`, trước mắt là `FileSaveStore` và `WebSaveStore` ở K2.

### Còn phải thử ở K2 trên bản web
- `webGLExceptionSupport` đang là 1: lỗi null trong bước nâng cấp file lưu có thể không vào `catch`. Chưa thử.
- Hai tab cùng mở game thì tab ghi sau đè tab trước. Chưa xử lý.

## Còn lệch, chưa ai chốt

- ~~Tên khối code `DaBao.*`~~ -> `IcyCups.*` (31/12/2026, khớp tên game).
- **Bảng chữ:** đã chốt CSV, tên màn và câu mẹo đã ở `strings.csv`; chữ giao diện còn ở `vi.json`, chuyển dần theo từng màn hình.
