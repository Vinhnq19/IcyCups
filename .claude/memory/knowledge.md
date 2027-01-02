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
- Phạm vi: mọi lớp chạy `ISaveStore`, hiện có `FileSaveStore` và `WebSaveStore`.

### Bản web: đã đo và còn hở
- `webGLExceptionSupport` 1 là đủ: lỗi null trong bước nâng cấp file lưu có vào `catch`, ngăn bị khóa đúng (thử bằng bản build riêng, 31/12/2026).
- Lưu còn nguyên sau khi đăng bản mới lên GitHub Pages (thử 31/12/2026). Itch chưa thử; đặt bản chơi được lên đó thì phải thử lại.
- ~~Hai tab cùng mở game thì tab ghi sau đè tab trước. Chưa xử lý, xem lại trước mốc 5.~~ -> Đã xử lý (01/01/2027): trước khi ghi, game đọc lại file; thấy tab khác vừa lưu thì ngừng ghi và báo `ChangedElsewhere`. Hai tab ghi đúng cùng lúc vẫn có thể lọt.

### Repo công khai, một phần `docs` giữ riêng trên máy
- Luật: chỉ commit tài liệu thiết kế, kế hoạch và số đo. Giữ lại phân tích game gốc, `ke-hoach-50-man.md` (có số liệu game gốc), hỏi đáp, `docs/hoc` và `DOC-TRUOC.md`; chúng nằm trong `.git/info/exclude`, đừng dùng `git add -f`.
- Vì sao: người dùng chọn ngày 31/12/2026. Đẩy lên rồi thì khó thu lại.
- Lưu ý: file giữ lại không có trên GitHub, clone về sẽ thiếu.

### Bản chơi được ở GitHub Pages, itch để trình bày
- Luật: đẩy nội dung `Build/Web` cùng file `.nojekyll` lên nhánh `gh-pages`. Người dùng chọn ngày 31/12/2026.
- Vì sao: địa chỉ cố định nên file lưu không mất; link chơi ngay cho nhà tuyển dụng.
- Lưu ý: trang được trình duyệt giữ 10 phút (`max-age=600`), nên tên file game có mã hash.
- Nguồn: người dùng, và `curl -I` trang thật.

### Bẫy: khung trình duyệt của AI làm game WebGL chỉ còn 1 đến 2 FPS khi bị ẩn
- Luật: không lấy FPS đo ở đó làm số liệu; so với một trang WebGL trống trước khi kết luận game chậm.
- Vì sao: trang WebGL không có Unity cũng bị ghìm 1.000 ms mỗi khung.
- Nếu vi phạm: đi tối ưu một lỗi không có thật.
- Nguồn: đo ngày 31/12/2026.

### Đo FPS và tìm chỗ chậm
- Luật: số FPS lấy ở bản thường qua bảng debug (`?debug`, ba ngón một giây, F1). Bản `web-dev`, `android-dev` chỉ để nối Profiler.
- Vì sao: bản Development chậm hơn. Bản web thường không đo được rác bộ nhớ, bản Development thì đo được (thử 31/12/2026).
- Bẫy: Android mặc định thường chạy 30 FPS; `Kit` xin tốc độ qua `FrameRate.For`, vì xin 60 trên màn 90 Hz bị làm tròn xuống 45.
- Nguồn: tài liệu `Application.targetFrameRate`; đo qua `adb` trên Oppo A78 ngày 31/12/2026 thấy APK chạy 60 FPS. Số đo ở `docs/benchmark.md`.

### Bẫy: tạo asset trước `EditorSceneManager.NewScene` thì mất tham chiếu
- Luật: trong script Editor, mở scene mới trước, tạo `ScriptableObject` sau.
- Vì sao: mở scene mới làm Unity gỡ asset chưa ai dùng khỏi bộ nhớ, ô trong scene thành trống mà không báo lỗi.
- Nguồn: test PlayMode của K2 bắt được.

### Lõi hạt đá phải khớp bản HTML, và đáp án mẫu phải do bản HTML sinh ra
- Luật: đổi `IceGrid` thì chạy `PrototypeMatchTests`. Mẫu mới xuất bằng `export-golden.cjs`, script này gọi `step()` của bản HTML, không tự đếm nhịp.
- Vì sao: C# từng lệch một nhịp, script cũng lệch y hệt nên test vẫn xanh. `FallModeTests` không bắt được lỗi luật, vì ba cách cùng sai giống nhau.
- Nếu vi phạm: chín lời giải của bản HTML không chạy lại được ở mốc 2.
- Nguồn: Astra và icycups-reviewer, 02/01/2027, đã tái hiện.

### Bẫy khi đo hiệu năng
- Bài đo phải cho đá rơi suốt. Đá nằm yên phần lớn thời gian thì cách B, C trông nhanh hơn thật cả chục lần.
- Cửa sổ Chrome bị che thì trang ngừng vẽ, bài đo đứng. Mở Chrome với `--disable-features=CalculateNativeWinOcclusion`.
- Rác bộ nhớ: `ProfilerRecorder` đọc giữa các lần `EditorApplication.Step()` luôn ra 0; đọc cả khung trong test thì lẫn rác của Editor. Dùng `Is.Not.AllocatingGCMemory()` quanh đúng đoạn cần đo, và bỏ lần đo đầu vì nó tự sinh rác.
- Sau `mcp__UnityMCP__refresh_unity`, test có thể vẫn chạy code cũ. Nhìn thông báo lỗi xem có đúng bản vừa sửa không.
- Nguồn: mốc 1, 02/01/2027, mỗi bẫy đã gặp thật.

## Còn lệch, chưa ai chốt

- ~~Tên khối code `DaBao.*`~~ -> `IcyCups.*` (31/12/2026, khớp tên game).
- **Bảng chữ:** đã chốt CSV, tên màn và câu mẹo đã ở `strings.csv`; chữ giao diện còn ở `vi.json`, chuyển dần theo từng màn hình.
