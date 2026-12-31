# Quyết định và bẫy

Quyết định về game và kiến trúc đã có ở `docs/ke-hoach-trien-khai.md` mục 1 và 3, không chép lại ở đây.

### Không dùng event bus, service locator, DI
- Luật: `GameRoot` tự nối các khối, View đọc danh sách sự kiện dạng struct.
- Vì sao: dự án nhỏ, đọc một file là hiểu; thứ tự sự kiện rõ nên chạy lại được.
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

## Còn lệch, chưa ai chốt

- **Tên khối code:** kế hoạch ghi `DaBao.*`, game đã đổi tên thành Icy Cups. Bộ kit đang theo kế hoạch. Nên chốt trước khi tạo asmdef đầu tiên.
- **Bảng chữ:** kế hoạch ghi CSV, `Assets/Localization` đang là JSON.
