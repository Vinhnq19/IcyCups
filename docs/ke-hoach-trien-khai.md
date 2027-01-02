# Kế hoạch triển khai: Icy Cups

Bắt đầu viết ngày 30/12/2026. Trạng thái: **đang làm bản Unity, mốc 0 đã xong ngày 31/12/2026**. Trước đó có bản thử HTML, nằm ngoài repo này.

Luật chơi và tính năng nằm ở [thiet-ke-da-bao.md](thiet-ke-da-bao.md). Số đo hiệu năng nằm ở [benchmark.md](benchmark.md).

## 1. Những điều m đã chọn

| Câu hỏi | M chọn |
|---|---|
| Vị trí ứng tuyển | Unity Developer: kiến trúc, mô phỏng hạt, test, hiệu năng, hiệu ứng, game feel, shader |
| Ai viết code | Claude viết, giải thích cho m |
| Thời gian | Không có hạn, cần thì đẩy nhanh sau |
| Nền tảng | Web và Android. Bản web chơi được đặt ở GitHub Pages, trang itch để trình bày ảnh và video (m chốt ngày 31/12/2026) |
| Kiểu hình | Ly và băng chuyền 3D, tranh đá là lưới hạt 2D |
| Nguồn hình | Dựng bằng code, AI vẽ, asset miễn phí |
| Âm thanh | Mẫu CC0, code biến tấu thêm |
| Chủ đề tranh | Mùa hè Việt Nam |
| Mô phỏng | C# thuần, kèm benchmark |
| Dung tích ly | Bằng nhau trong mỗi màn |
| Đá tan | Giữ, làm điểm nhấn |
| Ngôn ngữ | Tiếng Anh mặc định, tiếng Việt là tùy chọn |
| Tên game | Icy Cups |

Những phần dưới đây do t đề xuất dựa trên các lựa chọn đó. Chỗ nào m không thích thì nói, t sửa.

### Bản thử HTML đã có gì

Mở `prototype/da-bao.html` (ngoài repo này) là chơi được, không cần mạng. Có màn 1–8 và màn 13 (Đá tan).

| Kiểm chứng được | Kết quả |
|---|---|
| Lưới hạt bằng số nguyên, chạy lại y hệt | 21 bài test qua, gồm lời giải của cả 9 màn |
| Chỉ duyệt cột đang động | 0,05 ms mỗi nhịp, so với 0,20 ms khi duyệt cả lưới (Node, máy của m) |
| Dung tích bằng nhau | Tranh gốc giữ nguyên, chỉ nhích đường viền ở cỡ hạt, 0,3–5,8% lượng đá mỗi tranh |
| Bot đo độ khó | Số từng màn ở mục 8 của kế hoạch 50 màn (giữ riêng, không có trong repo) |
| Nút Bỏ qua | Bấm hai lần liền chỉ thưởng một lần |

Khi sang Unity, `src/engine.js` là bản mẫu để viết lại bằng C#, và chín bản ghi lời giải trong `levels/levels.json` dùng để so kết quả hai bên. Tiếng trong bản thử là tổng hợp bằng code; bản Unity vẫn dùng mẫu CC0 như m đã chọn. Cảm giác tay và âm thanh **chưa ai chơi thử ngoài máy**, nên các số ở mục 6 vẫn chờ m.

**Figma:** chỉ để xem. Giao diện gốc nằm trong bản HTML, xem đủ ở `prototype/bang-ui.html`, rồi lấy nó làm mẫu cho Unity. Bảng trên Figma còn là bản cũ vì tài khoản hết lượt đẩy.

## 2. Bốn thứ nhà tuyển dụng phải thấy

Mọi việc trong kế hoạch xếp theo bốn thứ này. Việc nào không phục vụ chúng thì làm sau.

1. **Mô phỏng 16.384 hạt chạy mượt trên web**, có bảng đo trước và sau khi tối ưu.
2. **Lõi game tách khỏi Unity**, chạy lại y hệt từ cùng seed và cùng thao tác, có test tự động.
3. **Bot chơi thử màn**, cho ra số liệu độ khó thay vì đoán.
4. **Cảm giác tay và shader**: đá sụp, siro dâng trong ly thủy tinh, đá tan.

## 3. Kiến trúc code

### Các khối

```
IcyCups.Core    C# thuần, không tham chiếu gì
                IceGrid · CupBoard · Belt · Obstacles · GameSession · Rng · Replay
IcyCups.Meta    C# thuần, dùng MiniKit
                Thưởng theo độ khó · Đơn hàng · Đối thủ · IGameLog
IcyCups.View    Unity: hạt, ly, băng, HUD, bảng, hiệu ứng, GameRoot
IcyCups.Tools   Editor: nhập tranh, sửa màn, chạy bot, báo cáo độ khó
IcyCups.Tests   Test cho Core, Meta và mọi file màn

MiniKit         Khung dùng chung cho nhiều game, trong Packages/
                Nền: lưu game, cài đặt, ngôn ngữ, âm thanh, popup, màn hình
                Module: Economy · Levels · Offers · Daily · Events
```

MiniKit có bản thiết kế riêng, gồm cả thứ tự làm từ K1 tới K10: [thiet-ke-bo-khung.md](thiet-ke-bo-khung.md).

`Core` đặt cờ `noEngineReferences`, nên nếu ai lỡ gọi `UnityEngine` trong lõi thì không biên dịch được. Nhờ vậy test và bot chạy được bằng `dotnet`, không phải mở Unity.

### Dữ liệu đi một chiều

```
Chạm ly ──► PlayerCommand(tick, ô) ──► GameSession.Step()
                                          │
                      ┌───────────────────┴──────────────┐
                      ▼                                  ▼
              Lưới hạt (byte[])                 Danh sách sự kiện
                      │                    CupLaunched · GrainsTaken · CupFilled
                      ▼                    IceThawed · BeltFull · Won · Lost
              Texture 128×128                           │
                                                        ▼
                                         Hình, tiếng, rung, HUD
```

- Lõi không biết hình ảnh tồn tại. View chỉ nghe sự kiện, không tự sửa luật.
- Hiệu ứng chạy chậm hay bị tắt cũng không đổi kết quả ván.
- Sự kiện ghi vào mảng struct dùng lại, không tạo rác bộ nhớ mỗi khung hình.

### Các lựa chọn và lý do

| Chọn | Thay vì | Vì sao |
|---|---|---|
| Một lớp `GameRoot` tự nối các khối | VContainer, Zenject | Đọc một file là hiểu ai dùng ai. Chấm lại đầu mỗi mốc, đủ hai dấu hiệu thì đề xuất chuyển |
| Struct sự kiện | Event bus toàn cục | Biết rõ thứ tự, chạy lại được |
| Màn chơi là file JSON | ScriptableObject | Bot chạy ngoài Unity đọc được, xem thay đổi trên Git được |
| uGUI và TextMeshPro | UI Toolkit | Dễ làm hoạt cảnh nảy, phóng, lắc |
| Bảng chữ CSV tự viết | Gói Localization | Chỉ hai ngôn ngữ, bản web nhẹ hơn |
| Shader HLSL viết tay | Shader Graph | Đọc và giải thích được từng dòng khi phỏng vấn |
| Unity 6000.3.15f1, URP 17.3 | 6000.7.1f1 | Dòng 6.3 là bản LTS; lõi C# thuần không cần tính năng mới hơn |

### Mẫu code đáng kể khi phỏng vấn

- `IRewardGate`: bản demo dùng `SkipAdGate`, muốn quảng cáo thật thì viết thêm một lớp, phần còn lại giữ nguyên.
- `IClock`: đồng hồ mạng và quà hằng ngày giả lập được trong test.
- `GameSession` là máy trạng thái: Chờ → Chơi → Kẹt → Thắng hoặc Thua. Không có biến cờ rải rác.
- File lưu có số phiên bản và bước nâng cấp, để bản mới không làm mất tiến trình cũ.

## 4. Thuật toán

### 4.1 Lưới hạt đá

- 128 × 128 ô, mỗi ô một byte: 0 là trống, 1–9 là vị. Mảng thứ hai giữ sắc độ của hạt và cờ đông cứng.
- Chạy 60 nhịp cố định mỗi giây. Mỗi nhịp duyệt từ dưới lên: rơi thẳng, không được thì trượt chéo.
- Hướng trượt trái hay phải là mã băm của seed, bước rơi và vị trí hạt, không rút lần lượt từ bộ sinh số: cách B, C bỏ qua một ô thì các hạt sau vẫn phải nhận đúng hướng cũ. Lõi chỉ dùng số nguyên để web, Android và máy tính ra cùng kết quả.
- Mỗi nhịp 2 bước rơi, hạt đi từ đỉnh xuống đáy mất khoảng 1,1 giây. Đã chơi thử và chốt ở mốc 1.

**Tối ưu, làm và đo từng bước:**

| Bước | Cách | Dự đoán |
|---|---|---|
| A | Duyệt cả lưới | Mốc so sánh |
| B | Chỉ duyệt cột vừa có hạt di chuyển và hai cột bên cạnh | Rẻ hơn nhiều khi tranh đứng yên |
| C | Mỗi cột nhớ hàng thấp nhất còn phải xem | Rẻ hơn nữa khi chỉ đáy sụp |

Mỗi bước phải ra **đúng kết quả** của bước A trên cùng bộ ván ghi lại, rồi mới được tính là tối ưu. Đã đo và chọn C, số đo ở [benchmark.md](benchmark.md).

### 4.2 Băng chuyền và cách ly hứng đá

Số khởi đầu lấy từ bộ mô phỏng t dùng để chơi bản gốc, nó đã thắng được phần lớn màn 6–19:

| Thông số | Giá trị |
|---|---|
| Chiều dài một vòng | 170 ô, trong đó 128 ô nằm dưới tranh |
| Khay trên băng | 5 khay cố định, cách đều 34 ô. Ly nhận khay trống sắp tới cửa vào rồi nhảy lên sau 20 nhịp |
| Thời gian một vòng | Khoảng 5 giây, tức 144/256 ô mỗi nhịp |
| Bề rộng miệng ly | 9 ô |
| Tốc độ hứng tối đa | Khoảng 10 hạt mỗi nhịp |
| Hứng từ | 3 hàng dưới cùng |

- Vị trí ly lưu bằng số nguyên chia 256, không dùng số thực.
- Hai ly cùng vị đi sát nhau: ly đi trước hứng trước.
- Khi lưới ly đã hết, băng tự chạy nhanh để kết màn, giống bản gốc.
- Bản gốc có nút 2× (thấy ở màn 20). Game của m cũng có, bằng cách chạy hai nhịp mỗi khung.

### 4.3 Dung tích bằng nhau

Đây là chỗ khác bản gốc, nên phải tính trước:

> số ly × dung tích = số ô tranh có đá

Tranh có 1.024 ô (32 × 32), mỗi ô 16 hạt. Ví dụ 36 ly, mỗi ly 28 ô là 1.008 ô, tranh để trống 16 ô ở mép trên.

Công cụ nhập tranh tự lo ba việc:

1. Đếm số ô từng vị, chọn dung tích để phải bù ít nhất. Vị nào ít ô mà bị phình thì phạt nặng, vì dễ lộ.
2. Nhích **đường viền giữa hai vị** ở cỡ hạt (một ô tranh là 4 × 4 hạt), rải đều dọc viền, chừa lõi cho nét mảnh. Hai vị không giáp nhau thì đi vòng qua vị ở giữa.
3. Ghi phần nhích vào `tune` của màn. `pic` luôn là đúng tranh đã vẽ, nên hình thu nhỏ và thực đơn không bị lem.

Bản đầu đổi cả ô pixel nên làm lem những chỗ vừa chỉnh sạch, ví dụ đuôi diều và viền ly nước mía. Đó là lý do chuyển xuống cỡ hạt.

### 4.4 Ly nào chạm được

Tìm theo chiều rộng từ mép trên qua các ô trống, giống hệt thuật toán bot đã dùng đúng ở bản gốc. Chỉ tính lại khi lưới thay đổi. Khi một ly mở, lõi trả luôn đường đi để View cho ly chạy theo.

### 4.5 Đá tan

- Ô đông cứng không rơi và chặn ô phía trên. Đá xung quanh sụp vòng qua nó.
- Khi đủ số ly đầy, bỏ cờ đông cứng. Luật rơi có sẵn tự làm phần còn lại.
- Bot phải kiểm tra không có màn nào mà mảng băng giữ mất hạt cần dùng để làm tan chính nó.

### 4.6 Khi nào thua

Băng đầy, đá đứng yên và không ly nào hứng được hạt nào suốt một vòng. Trong vòng đó viền băng đỏ dần để người chơi kịp dùng booster. Bảng thua ghi rõ vị đang chặn.

### 4.7 Bot đo độ khó

| Bot | Cách chơi | Đóng vai |
|---|---|---|
| Tham lam | Chọn ly có vị nhiều nhất ở đáy | Người chơi mới |
| Nhìn trước | Thử nhiều nước đi bằng Monte Carlo, chọn nước tốt nhất | Người chơi giỏi |
| Tìm lời giải | Chạy lâu, thấy hết lưới | Chứng minh màn giải được |

Bot nhìn trước tính trên mô hình cột rút gọn cho nhanh, rồi chơi thật trên lõi. Mỗi màn ra một dòng báo cáo: tỷ lệ thắng, kẹt ở bao nhiêu %, băng đầy bao nhiêu lần, vị nào hay chặn. Ván thắng được lưu thành bản ghi, dùng làm test chạy lại cho mỗi lần sửa code.

## 5. Hình ảnh

### Phân nguồn

| Thứ | Nguồn |
|---|---|
| Ly, băng chuyền, quầy, vật cản | Dựng khối bằng code. Ly là biên dạng xoay tròn, sửa vài con số là đổi dáng |
| Tranh các màn | Vẽ PNG 32 × 32 bằng LumaSprite Studio (công cụ của m), khóa bảng 9 vị, tối đa 7 màu mỗi tranh. **Đã đủ 50 tranh** ở `art/png` |
| Nền quầy, khách hàng, món topping | AI vẽ, m duyệt từng tấm |
| Biểu tượng nút, phông chữ | Asset miễn phí. Phông phải đủ dấu tiếng Việt |

Mọi file có một dòng trong `CREDITS.md`: tên, nguồn, giấy phép, có dùng AI hay không. Trang itch sẽ khai báo phần dùng AI.

### Giữ cho đồng bộ

Ba nguồn trộn nhau dễ thành chắp vá. Trước khi làm hàng loạt, t dựng **một màn hình mẫu** hoàn chỉnh cho m duyệt: ánh sáng, độ bo góc, viền, bảng màu. Sau đó mọi thứ theo màn mẫu này.

Màn hình đọc từ xa phải theo thứ tự: tranh đá, ly chạm được, số chỗ trên băng, còn lại chìm xuống.

### Shader

| Shader | Làm gì | Điểm kỹ thuật |
|---|---|---|
| Đá bào | Đổi số vị thành màu, thêm lấp lánh và bóng ở mép dốc | Một texture 128 × 128 một kênh, một lần vẽ |
| Ly thủy tinh | Siro dâng theo %, mặt nước nghiêng khi ly chạy | Giả khúc xạ, tránh đọc lại màn hình vì nặng trên web và điện thoại |
| Băng chuyền | Vân chạy, viền đỏ khi sắp đầy | Cuộn tọa độ, không di chuyển vật thể |
| Đá đông | Lớp sương, vết nứt theo số còn lại, tan theo nhiễu | Dùng chung cho Đá tan và Khối đá cứng |
| Giấy bọc | Xé từ mép khi lộ vị | Cắt theo nhiễu |

## 6. Hiệu ứng và cảm giác tay

Số dưới đây là điểm bắt đầu, sẽ chỉnh khi cầm máy chơi.

| Lúc | Hình | Tiếng | Rung (Android) |
|---|---|---|---|
| Chạm ly | Ly lún 0,06 giây rồi bật lên, chạy cong tới băng 0,35 giây | "Cộc" nhẹ | Nhẹ |
| Chạm ly bị chặn | Lắc ngang 3 lần, ly đang chặn sáng viền | "Tịt" trầm | Không |
| Đá rơi vào ly | Hạt bay từ đáy tranh vào miệng ly, siro dâng | Xào xạo, cao dần theo % | Không |
| Ly đầy | Phóng 1,25 lần, cắm ô, rắc topping, bay lên khay | "Ting", đầy liên tiếp thì lên từng nốt | Vừa |
| Đá sụp mạnh | Bụi lạnh ở chân dốc | Ào nhẹ, to theo lượng hạt | Không |
| Đá tan | Nứt, khựng 0,1 giây, đổ xuống, camera rung nhẹ | Rắc, rồi ào | Mạnh |
| Băng còn 1 chỗ | Viền hồng nhấp nháy | Nhịp trầm | Không |
| Thắng | Khay lên giữa, khách reo, xu bay về ví | Đoạn nhạc 2 giây | Vừa |

**Nguyên tắc:** thao tác của người chơi phản hồi trong khung hình kế tiếp; hiệu ứng không bao giờ chặn thao tác; có tùy chọn giảm chuyển động.

## 7. Âm thanh

- Tìm mẫu CC0 trên Freesound và Kenney, lưu link và giấy phép vào `CREDITS.md`.
- Khoảng 25 tiếng và 2 bản nhạc: quầy ban ngày, màn Khó.
- Tiếng đá là một vòng lặp chạy liên tục, âm lượng theo số hạt mỗi giây. Phát một tiếng cho mỗi hạt sẽ rè và nặng.
- Mỗi tiếng có 3–4 biến thể, đổi cao độ ngẫu nhiên khoảng ±4%, giới hạn số tiếng cùng lúc.
- Trình duyệt chặn âm thanh cho tới lần chạm đầu, nên màn hình mở đầu có nút "Chạm để vào quầy".
- **T không nghe được.** Mỗi mốc t gửi m một cảnh thử có nút phát từng tiếng, m chấm giữ hay đổi.

## 8. Màn chơi

### Cách dựng một màn

```
Ý đồ một câu → tranh 32×32 → khớp dung tích → xếp lưới ly → bot chơi thử
                                   ▲                               │
                                   └──── sai khoảng độ khó ◄───────┤
                                                                   ▼
                                              m chơi thử → khóa màn, lưu bản ghi
```

Mỗi màn có một câu ý đồ viết **trước** khi xếp lưới. Bot chỉ nói màn khó bao nhiêu, còn vui hay không thì phải người chơi.

### Danh sách màn

Tranh, độ khó và ý đồ của cả 50 màn nằm trong một kế hoạch riêng, không có trong repo.

## 9. Test và hiệu năng

### Test

| Loại | Kiểm tra |
|---|---|
| Luật | Đường ra, máy nhả, khối đá, đá tan, thắng thua, từng booster |
| Bảo toàn hạt | Hạt trong tranh cộng hạt trong ly luôn bằng tổng ban đầu, thử trên hàng nghìn ván ngẫu nhiên |
| Chạy lại | Cùng bản ghi ra cùng mã băm trạng thái ở máy tính, web và Android |
| Dữ liệu màn | Tổng ô mỗi vị chia hết cho dung tích, lời giải đã lưu vẫn thắng |
| Kinh tế | Bỏ qua chỉ thưởng một lần dù bấm liên tiếp, mạng hồi đúng giờ |

### Mục tiêu đo được

| Thứ | Mục tiêu | Đo ở |
|---|---|---|
| Tốc độ khung | 60 FPS | Chrome máy tính, điện thoại của m |
| Một nhịp mô phỏng | Dưới 2 ms trên web | Lúc đá sụp mạnh nhất |
| Rác bộ nhớ khi chơi | 0 byte mỗi khung | Profiler |
| Lượt vẽ | Dưới 60 | Frame Debugger |
| Bản web tải về | Dưới 30 MB | Trang itch |

Mỗi con số ghi lại ở `docs/benchmark.md` kèm máy, trình duyệt và ngày đo. Con số nào chưa đo thì không đưa vào CV.

## 10. Các mốc

Mỗi mốc kết thúc bằng một bản chạy được và một bài giải thích.

| Mốc | Làm | Xong khi |
|---|---|---|
| **0. Dựng xưởng** | Cài hỗ trợ Web và Android, tạo project, Git, các khối code, test chạy ngoài Unity | Ô vuông trống chạy được trên web và điện thoại. *Xong ngày 31/12/2026: web chạy 90 FPS, APK chạy 60 FPS trên Oppo A78* |
| **1. Hạt đá** | Lưới hạt, tối ưu A → B → C, shader đá | Chạm đâu đá sụp đó, 60 FPS, có bảng đo. *Xong ngày 02/01/2027: trên Oppo A78, lúc đá sụp, web chạy 90 FPS, APK chạy 60 FPS* |
| **2. Luật lõi** | Lưới ly, băng, hứng đá, thắng thua, bản ghi | Chơi trọn 3 màn bằng hình khối thô, chạy lại trùng khớp |
| **3. Màn hình mẫu** | Ly thủy tinh, quầy, hiệu ứng, 8 tiếng đầu tiên | M nhìn, nghe, chơi và nói "được" |
| **4. Công cụ màn** | Nhập tranh, sửa màn, ba bot, báo cáo | Dựng một màn mới mà không sửa code |
| **5. Hai mươi màn** | Vật cản và booster tới màn 20 | **Bản đầu công khai**: chơi ở GitHub Pages, trang itch có ảnh, video và link |
| **6. Kinh tế** | Xu, mạng, bảng thua, nút Bỏ qua, cửa hàng demo | Đi hết luồng thua và cứu |
| **7. Năm mươi màn** | Vật cản còn lại | Mọi màn đạt khoảng độ khó |
| **8. Giữ chân** | Vé mùa hè, thẻ tích điểm, đơn khách, thi quầy | Thử được bằng cách chỉnh đồng hồ giả |
| **9. Ra mắt** | Video, README, bài phân tích, trang itch | Gửi link cho nhà tuyển dụng được |

Mốc 3 đứng trước công cụ và số lượng màn vì cảm giác đá sụp là thứ quyết định game này đáng chơi hay không. Nếu mốc 3 chưa đã tay, sửa ở đó, đừng làm thêm màn.

### Bài giải thích sau mỗi mốc

Vì t viết code còn m đi phỏng vấn, mỗi mốc có file `docs/hoc/moc-N.md`:

- Code chạy thế nào, đọc theo thứ tự file nào.
- Vì sao chọn cách này, đã bỏ cách nào.
- Năm câu nhà tuyển dụng có thể hỏi, để m tự trả lời rồi t chấm.
- Một thay đổi nhỏ cho m tự làm, ví dụ đổi luật trượt của hạt.

## 11. Rủi ro

| Rủi ro | Cách xử |
|---|---|
| Đá sụp không đã mắt | Biết ngay ở mốc 1 và 3, trước khi tốn công làm màn |
| Web chậm hơn máy tính nhiều | Mỗi mốc đều build web và đo |
| Hình ba nguồn chắp vá | Duyệt màn hình mẫu trước khi làm hàng loạt |
| Dung tích bằng nhau làm tranh méo | Nhích viền ở cỡ hạt, tranh gốc không bị sửa |
| Bị nói là chép game | Tranh, lưới, tên, hình, âm thanh đều mới; README ghi rõ học luật từ Sand Loop và khác ở đâu |
| Nhiều tính năng, bỏ dở | Từ mốc 5 trở đi, dừng ở đâu cũng có bản để đăng |

## 12. Còn phải hỏi m

T ghi sẵn cách t sẽ làm nếu m không có ý khác.

| Câu hỏi | Nếu m không nói gì |
|---|---|
| Tên Icy Cups có trùng nhãn hiệu không | Mới tìm nhanh trên mạng, tra kỹ trước mốc 5 |
| Mã nguồn có công khai không | Công khai trên GitHub từ mốc 5, vì m xin việc lập trình |
| Màn hình dọc hay ngang trên web | Dọc, hai bên là cảnh quầy mờ |
| Nhạc nền phong cách nào | T đưa 3 bản CC0 ở mốc 3 cho m chọn |
| Ai chơi thử ngoài m | Nhờ 3–5 người bạn ở mốc 5 |

## 13. Tham khảo mã nguồn mở

| Dự án | Giấy phép | Dùng để |
|---|---|---|
| [UniSand](https://github.com/etopuz/UniSand) | MIT, đã ngừng phát triển | Đọc cách chia vùng cập nhật |
| [Sand Flow Puzzle](https://ragendom69.github.io/sand-flow/documentation.html) | Bán kèm mã nguồn, không phải mã mở | Chỉ đọc tài liệu: lưới 80 × 80, màn JSON, tự sinh màn từ ảnh |
| [Granular](https://alinlucian.itch.io/granular) | Chưa kiểm tra | So sánh cách dùng Burst |

T không thấy bản Sand Loop mã nguồn mở nào. Lõi sẽ tự viết, vì phần khó là chạy lại y hệt, đá đông cứng và ly hứng ở đáy, các dự án trên không có.

**Về Burst trên web:** tài liệu bản 6.7 nói Burst chạy đa luồng được trên web, t không tìm thấy xác nhận cho 6.3. Lõi C# thuần không phụ thuộc vào chuyện này.
