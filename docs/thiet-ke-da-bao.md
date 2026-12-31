# Bản thiết kế: Icy Cups (Tiệm Đá Bào)

Ngày 30/12/2026. Trạng thái: **đang dùng**, đã làm một phần trong bản HTML. Đã sửa theo số đo khi chơi trực tiếp bản 1.21.0 tới màn 43. Cách làm từng phần ở [ke-hoach-trien-khai.md](ke-hoach-trien-khai.md).

Game puzzle theo luật Sand Loop, đổi sang concept đá bào siro. Bản này gồm mọi tính năng t tìm thấy ở bản gốc, kể cả phần kiếm tiền. Mọi chỗ xem quảng cáo được thay bằng nút **Bỏ qua**, bấm là nhận thưởng ngay.

Nhãn nguồn: **[Thấy]** nhìn trong video hoặc ảnh; **[Đọc]** trang cửa hàng hoặc người chơi kể; **[Đoán]** suy ra; **[Đề xuất]** quyết định cho game của m, sửa được.

## 1. Mục tiêu

- Học cách làm trọn một game puzzle thương mại: luật, màn chơi, cảm giác, kinh tế, giữ chân.
- Đăng itch.io, quay video, đưa vào CV.
- Người xem chơi được ngay trên web, không mất tiền, không xem quảng cáo thật.

**Ngoài phạm vi:** quảng cáo thật, thanh toán thật, máy chủ, tài khoản, thu thập dữ liệu cá nhân.

**Coi là hỏng nếu:** hạt đá sụp không đã mắt, web giật, hoặc màn khó không giải được nếu thiếu booster.

## 2. Concept

Bức tranh ghép từ đá bào nhiều vị siro. Ly chạy trên băng chuyền của quầy, hứng đá cùng màu. Ly đầy được cắm ô, rắc topping và chuyển lên **khay phục vụ**. Hết màn, cả khay đá bào do người chơi làm ra được mang cho khách.

Khay phục vụ lấp chỗ yếu của bản gốc: thắng xong chỉ còn khung tranh trống.

### Bảng vị

| Vị | Màu | Biểu tượng trên ly |
|---|---|---|
| Dâu | `#E8323C` | Quả dâu |
| Cam | `#FF8A1F` | Lát cam |
| Xoài | `#FFD21F` | Quả xoài |
| Trà xanh | `#3FA535` | Lá trà |
| Bạc hà | `#2FD3C9` | Lá bạc hà |
| Việt quất | `#2456D6` | Quả việt quất |
| Nho | `#8A2FD0` | Chùm nho |
| Dưa hấu | `#FF6FB0` | Miếng dưa |
| Dừa | `#FFF6E3` | Quả dừa |

Biểu tượng giúp người mù màu chơi được, điều App Store ghi là bản gốc chưa khai báo hỗ trợ. Đá phải tô đậm, không trong nhạt, nếu không dâu với dưa hấu và bạc hà với việt quất sẽ lẫn nhau. Mỗi màn dùng tối đa 7 vị.

## 3. Luật chơi

1. Chạm ly ngửa để đưa lên băng chuyền. Ly chỉ chạm được khi có đường trống ra mép trên của lưới.
2. Ly chạy trái sang phải, đi dưới tranh thì hút đá cùng vị ở đáy.
3. Đá phía trên sụp xuống, tạo dốc và trộn màu.
4. Ly chưa đầy thì vòng lại, giữ nguyên %. Một vòng 5 giây.
5. Ly đầy thì bật lên khay, trả một chỗ trên băng. Nút 2× cho băng chạy nhanh, bản gốc có từ khoảng màn 20.
6. Hết đá là thắng.

### Khi nào thua [Thấy]

Ở màn 17 của bản gốc, băng 5/5, đáy tranh toàn màu xanh dương mà không xô nào trên băng nhận xanh dương. Băng đầy từ khoảng giây 428 của video. Các xô còn hứng lác đác tới giây 436, băng dừng ở giây 437 và bảng "Out of Slot" hiện ở giây 439. Phía trên vẫn còn cát vàng và cam, chỉ là không chạm đáy. Đây có thể là lý do nhiều người than "cát còn chảy mà đã thua".

[Đề xuất] Luật cho game của m: băng đầy **và** không ly nào hứng được hạt nào suốt một vòng trọn vẹn. Bản gốc xử thua sớm hơn, khoảng một giây sau lần hứng cuối. Cho thêm một vòng, viền băng đỏ dần, để người chơi thấy mình kẹt thật và kịp dùng booster.

### Số liệu gốc

| Thứ | Giá trị | Nguồn |
|---|---|---|
| Sức chứa băng | 5 | [Thấy] |
| Lưới hạt | 128×128, tranh 32×32 | [Thấy] |
| Dung tích mọi ly | Bằng nhau trong một màn. Bản gốc lấy tổng hạt chia số xô cùng màu, nên có màn xô này gấp gần 40 lần xô kia | [Đề xuất], m đã chọn |
| Ly hút từ | 3 hàng hạt dưới cùng | [Đề xuất], sửa lỗi lớp mỏng của bản gốc |
| Lưới ly | Tối đa 7 cột × 7 hàng | [Đề xuất] |

## 4. Vật cản

| Bản gốc | Đá bào | Luật |
|---|---|---|
| Xô "?" | **Ly bọc giấy** | Giấu vị tới khi có đường ra |
| Tường | Mặt quầy | Không đi qua được |
| Ống nhả có số | **Máy nhả ly** | Ô trước mặt trống thì nhả ly kế, số là ly còn lại |
| Băng đếm số | **Khối đá cứng** | Giảm 1 mỗi khi một ly **rời lưới**, không đợi ly đầy. Bọc một ly bên trong, vỡ ra mới biết vị [Thấy] |
| Thanh chắn tay cầm vàng | **Thanh quầy** | Chiếm cả một hàng hoặc cột ô. Lấy ly nằm phía sau đầu thanh thì rút ra ngay, ly bên hông không tính [Thấy, màn 21 và 25] |
| Khóa và chìa cùng màu | **Tủ khóa** | Có lối trống tới chìa là tự nhặt, tủ cùng màu mở ngay [Thấy, màn 31] |
| Hai xô buộc dây | **Khay đôi** | Chạm một lần, cả hai lên băng, tốn hai chỗ. Chỉ cần một ly trong cặp có lối ra [Thấy, màn 43] |
| Rèm đỏ đếm số, che 2×2 | **Khăn phủ** | Giảm 1 mỗi khi một ly đầy, che các ly bên dưới |
| Picture Lock | **Nắp kính** | Một mảng tranh không hút được tới khi có chìa |
| Puffer Fish | **Mèo quầy** | Đi theo đường vẽ sẵn, mỗi lần một ô khi có ly đầy |
| (không có) | **Đá tan**, cơ chế riêng | Xem bên dưới |

Khóa, dây buộc, ống nhả và thanh chắn đều là [Thấy] khi chơi. Rèm đỏ giảm theo số xô đầy là [Thấy] trong video. Băng giảm khi xô rời lưới là [Thấy] khi chơi. Hai kiểu đếm khác nhau: khối đá bắt tốn chỗ trên băng, khăn phủ và Đá tan bắt làm đầy ly. Đánh giá của người chơi còn nhắc "shell" và "pot marker", t chưa thấy nên chưa đưa vào.

Mèo thay cá nóc vì người chơi chê cá nóc phá kế hoạch. Mèo đi theo đường hiện sẵn nên tính trước được.

### Đá tan

Một mảng tranh bị đông cứng, có số trên mặt. Mảng này đứng yên, đá xung quanh sụp quanh nó. Khi đủ số ly đầy, mảng tan và đổ xuống một lượt.

- Người chơi thấy trước màu nào sắp đổ, nên chuẩn bị ly từ sớm.
- Nó làm khó phần **cầu**, phần bản gốc ít động tới nhất.
- Dễ làm: chỉ cần đánh dấu các ô hạt không rơi.

## 5. Booster

| Bản gốc | Mở ở màn | Đá bào | Tác dụng |
|---|---|---|---|
| Clear | 6 | **Rót đầy** | Chọn một ly trên băng, đổ đầy ngay bằng đúng vị |
| Magnet | 8 | **Kẹp gắp** | Chọn bất kỳ ly nào trong lưới, kể cả bị chặn, đưa lên băng |
| Shuffle | 11 | **Xáo quầy** | Đổi chỗ các ly còn lại |
| Extra Slot | 16 | **Nối băng** | Sức chứa 5 thành 6 trong màn này |

Tên, mốc mở và mô tả booster của bản gốc là [Thấy]. Mỗi booster tặng 1 cái khi mở, có tay chỉ dẫn dùng thử ngay. Riêng Nối băng dạy bằng thế bí dựng sẵn: màn 16 mở đầu với 4 ly 0% đã nằm trên băng. Hết thì huy hiệu số đổi thành dấu [+] xanh.

Rót đầy phải trừ đúng số hạt cùng vị trong tranh, nếu không cuối màn sẽ thừa đá.

## 6. Kinh tế

| Thứ | Bản gốc | Đá bào |
|---|---|---|
| Xu lúc đầu | 1.000 [Thấy] | 1.000 |
| Thưởng Thường / Khó / Cực khó | 25 / 50 / 75 [Thấy], bản mới giảm còn khoảng 10 / 30 [Đọc] | 25 / 50 / 75 |
| Chơi tiếp khi thua | 900 xu [Thấy] | 900 |
| Thêm chỗ | 900 xu [Đọc] | 900 |
| Gói 3 booster | 1.800 xu [Đọc] | 1.800 |
| Mạng | 5 [Thấy] | 5 |
| Hồi một mạng | 30 phút [Thấy], có người kể 20 phút [Đọc] | 30 phút |
| Mất mạng khi | Thua [Thấy] | Thua hoặc chơi lại giữa màn |

**Đọc vị bảng này:** một lần chơi tiếp bằng 36 màn Thường. 1.000 xu ban đầu vừa đủ cho đúng một lần, tức là lần cứu đầu tiên "miễn phí" để người chơi quen tay tiêu xu. Sau đó xu luôn thiếu.

## 7. Màn khó và kinh tế

Phần phân tích game gốc, gồm tám đòn bẩy nhắc tới bên dưới, được giữ riêng và không có trong repo.

### Áp dụng, nhưng giữ công bằng

[Đề xuất] Dùng cả tám đòn bẩy, thêm ba luật chặn:

1. **Mọi màn đều giải được không cần booster.** Bot phải tìm ra ít nhất một lời giải, nếu không màn bị loại.
2. **Không can thiệp ngầm.** Không đổi seed hay tốc độ dựa vào số lần thua.
3. **Nói đúng lý do thua.** Bảng thua ghi vị nào đang chặn, ví dụ "Đáy tranh toàn việt quất, băng không có ly việt quất".

Mục tiêu độ khó, đo bằng bot, lần thử đầu, không trợ giúp:

Thang độ khó 1–10 và tỷ lệ thắng mục tiêu của từng màn nằm ở [ke-hoach-50-man.md](ke-hoach-50-man.md).

Số này là điểm khởi đầu, chỉnh lại sau khi có người chơi thử.

**Công thức dựng một màn Khó:** chọn vị nằm thành dải ở đáy tranh vào khoảng 70% tiến độ; đặt hai ly vị đó sau lớp ly bọc giấy hoặc khối đá; để ba vị khác xen kẽ mỏng phía trên cho nhiều ly dở dang; chạy bot, xem điểm kẹt có rơi vào khoảng mong muốn không; màn kế tiếp là màn giải tỏa.

## 8. Quảng cáo thay bằng nút Bỏ qua

### Một thẻ dùng chung

```
┌────────────────────────────┐
│  📺 Chỗ này là quảng cáo    │
│  Bản thương mại sẽ chiếu    │
│  video 30 giây tại đây.     │
│                            │
│  Phần thưởng: Chơi tiếp     │
│  [  Bỏ qua và nhận thưởng ] │
│          Không, cảm ơn      │
└────────────────────────────┘
```

- Nút dùng được ngay, không đếm ngược. Bấm là nhận thưởng.
- Không có video, không gọi mạng, không có SDK quảng cáo.
- Thẻ nói rõ đây là chỗ quảng cáo, để nhà tuyển dụng thấy m hiểu điểm đặt.

### Các điểm đặt

| Điểm | Bản gốc | Đá bào: bấm Bỏ qua thì được | Giới hạn |
|---|---|---|---|
| Thua, hết chỗ | Xu hoặc gói tiền; người chơi kể quảng cáo từng có rồi bị bỏ | Rót đầy một ly và chơi tiếp | 1 lần mỗi màn |
| Nút Nối băng | Xu; quảng cáo từng có rồi bị bỏ [Đọc] | +1 chỗ | 1 lần mỗi màn |
| Hết booster | Chỉ mua bằng xu, không có quảng cáo [Thấy] | +1 booster đó | 3 lần mỗi ngày |
| Hết mạng | Xem quảng cáo được 1 mạng [Thấy] | +1 mạng | 5 lần mỗi ngày |
| Thắng màn | Nút x2 từ màn 17, có huy hiệu đếm lượt từ 10 xuống [Thấy] | Nhân đôi xu | 10 lần mỗi ngày |
| Quà hằng ngày | Có quà [Đọc], nhân đôi là t thêm | Nhân đôi quà | 1 lần mỗi ngày |
| Quầy xu miễn phí | T thêm, phổ biến ở game cùng loại | 100 xu | 3 lần mỗi ngày |
| Xen giữa màn | Có màn "take a break"; trước mỗi màn mới từ sau màn 6 [Thấy] | Thẻ "Nghỉ tay", +10 xu, vào màn tiếp | Từ màn 8, cứ 3 màn |

Vẫn giữ giới hạn lượt để phần kinh tế có ý nghĩa. Riêng thẻ Nghỉ tay, bản gốc không thưởng gì; t thêm 10 xu cho đúng ý "bỏ qua và thưởng luôn".

### Mua bằng tiền thật

Gói xu, gói đặc biệt và vé mùa vẫn có trong cửa hàng, ghi giá mẫu kèm nút **"Bản demo: nhận miễn phí"**. Không có thanh toán, không hỏi thông tin gì. Mỗi gói nhận một lần mỗi ngày.

### Màn hình thua

```
        HẾT CHỖ TRÊN BĂNG
   [hình băng chuyền, ly 97% rung nhẹ]
   Đáy tranh toàn việt quất.
   Rót đầy một ly để có chỗ chơi tiếp.

   [ Chơi tiếp      900 xu ]
   [ 📺 Bỏ qua quảng cáo · Miễn phí ]
   ┌ GÓI CỨU NGUY  2.400 xu + 3 booster ┐
   └ 4,99 USD · Demo: nhận miễn phí     ┘
   (✕)          Giữ để xem bàn chơi
```

Nút ✕ hiện ngay từ đầu, khác bản gốc. Nhật ký ở mục 12 ghi người chơi bấm nút nào.

## 9. Tính năng giữ chân

Tất cả chạy trên máy người chơi, không cần máy chủ.

| Bản gốc | Đá bào | Cách làm trong bản demo |
|---|---|---|
| Nhãn Hard, Super Hard | Khó (đỏ), Cực khó (tím) | Hiện ở đầu màn và nút chơi |
| Thắng: cúp, xu, thanh sự kiện | Khay đá bào, xu, thanh sự kiện | Mục 2 |
| Sự kiện gom chìa, thưởng theo mốc | **Gom ô giấy** | 3 / 5 / 10 ô theo độ khó, 5 mốc rương |
| Sandy Pass | **Vé mùa hè** | 15 bậc, hàng miễn phí và hàng vé |
| Quà hằng ngày | **Thẻ tích điểm** | 7 ngày. Chỉ cần mở game, không cần qua màn |
| Chuỗi ngày | Dấu trên thẻ tích điểm | Lỡ một ngày thì giữ nguyên, không về 0 |
| Nhiệm vụ | **Đơn của khách** | 3 đơn mỗi ngày, ví dụ làm 10 ly dâu |
| Đua, xếp hạng | **Thi quầy đắt khách** | 4 đối thủ giả lập, ghi rõ là máy |
| Sự kiện theo mùa | Tết, Trung thu | Đổi màu quầy và topping theo ngày trên máy |
| Ưu đãi có hạn | Gói cuối tuần | Hiện trong cửa hàng, không tự bật |
| Xin đánh giá sau màn 5 | Hỏi thích game không | Dẫn tới trang itch |
| Chơi không mạng | Có | Mặc định |
| Bộ sưu tập (t thêm) | **Thực đơn** | Mỗi tranh thắng thành một món |

Người chơi bản gốc than bị popup nhiệm vụ, cuộc đua, bảng xếp hạng dồn khi mở game. Game của m **tối đa một popup mỗi lần mở**, còn lại là chấm đỏ trên nút.

## 10. Màn hình

```
Tải → Trang chủ → Chơi → Thắng → màn kế
          │         └→ Thua → chơi tiếp / chơi lại
          ├ Thực đơn (chọn màn)   ├ Cửa hàng
          ├ Vé mùa hè             ├ Đơn của khách
          ├ Thẻ tích điểm         ├ Thi quầy
          └ Cài đặt: nhạc, tiếng, rung, biểu tượng vị, tốc độ hiệu ứng,
                     mở mọi màn, xóa tiến trình
```

Trên web, game giữ khung dọc 9:19,5 ở giữa. Trang chủ có nút **"Dành cho người xem CV"** dẫn tới năm màn tiêu biểu: đá sụp đẹp, đá tan, màn Cực khó, đủ booster, luồng thua.

## 11. Năm mươi màn

Danh sách tranh, độ khó, ý đồ và mốc mở luật nằm ở [ke-hoach-50-man.md](ke-hoach-50-man.md). Mỗi vật cản có một màn dạy, một màn luyện, rồi mới trộn. Đá tan đặt sớm ở màn 13 để người xem gặp cơ chế riêng trước khi thoát.

## 12. Kỹ thuật

### Ba cách làm hạt đã cân nhắc

| Cách | Được | Mất |
|---|---|---|
| **Lưới cellular automata trên CPU** (chọn) | Chạy lại y hệt, bot dùng được, nhẹ trên web | Phải tự viết |
| Vật lý Rigidbody2D | Có sẵn | Hàng nghìn vật thể sẽ nặng, kết quả khó lặp lại |
| Compute shader | Rất nhiều hạt | Phụ thuộc hỗ trợ của trình duyệt, khó test, thừa sức cho 16.000 ô |

### Các khối

```
Core (C# thuần)   IceGrid · CupBoard · Belt · Obstacles · GameSession
Meta (C# thuần)   Wallet · Lives · Boosters · Events · Pass · Daily · Orders
Services          IRewardGate → SkipAdGate     IStore → DemoStore
                  IClock · ISaveStore · IAnalytics → LocalLog
View (Unity)      Hạt, ly, băng, HUD, bảng thua/thắng, âm thanh
Tools (Editor)    Nhập ảnh · Sửa màn · Bot · Báo cáo độ khó
```

`IRewardGate` là chỗ thay quảng cáo. Bản demo dùng `SkipAdGate` luôn trả về "đã nhận". Muốn gắn quảng cáo thật thì viết một lớp mới, không sửa phần còn lại. Đây là chi tiết nên kể khi phỏng vấn.

Mọi con số ở mục 6, 8, 9 nằm trong một file cấu hình.

### Nhật ký để cân bằng

Ghi vào máy, xuất ra CSV: bắt đầu màn, thắng, thua (vị chặn, % đã dọn, % từng ly), dùng booster, bấm nút nào ở bảng thua, bấm Bỏ qua ở điểm nào.

### Phải có test

- Tổng hạt mỗi vị bằng số ly nhân dung tích, ở cả 50 màn.
- Mọi màn có lời giải không booster.
- Cùng seed và cùng thao tác cho cùng kết quả.
- Rót đầy, Đá tan, Nắp kính không làm lệch tổng hạt.
- Đường ra của ly đúng khi có tường, thanh quầy, khay đôi.
- Bỏ qua chỉ thưởng một lần dù bấm liên tiếp, và đúng giới hạn lượt.

### Mục tiêu hiệu năng

Xem mục 9 của [ke-hoach-trien-khai.md](ke-hoach-trien-khai.md). Unity 6000.3.15f1, cần cài Web Build Support.

## 13. Âm thanh và hiệu ứng

| Lúc | Hiệu ứng |
|---|---|
| Đá rơi vào ly | Tiếng xào xạo, cao dần theo % |
| Ly đầy | Bật lên, cắm ô, rắc topping, tiếng "ting" |
| Đá sụp | Bụi lạnh mờ ở chân dốc |
| Đá tan | Nứt, nhỏ giọt, rồi đổ một mảng |
| Băng đầy | Viền đỏ, nhịp tim nhẹ |
| Thắng | Khay đá bào lên giữa, khách reo, pháo giấy |
| Màn Khó | Quầy đổi sang chiều tối |

## 14. Thứ tự làm

Tính năng đầy đủ nên rủi ro lớn nhất là dở dang. Mỗi mốc là một bản chơi được.

| Mốc | Gồm | Dừng ở đây vẫn dùng được cho CV? |
|---|---|---|
| 1. Hạt đá | Tranh sụp mượt trên web | Chưa |
| 2. Luật lõi | Lưới ly, băng, thắng thua, 3 màn thô | Chưa |
| 3. Cảm giác | Mục 13, bảng thắng có khay | Quay được video ngắn |
| 4. Công cụ | Nhập ảnh, sửa màn, bot | Chưa |
| 5. Hai mươi màn | Bọc giấy, máy nhả, đá tan, khối đá, booster | **Có, bản đầu lên itch** |
| 6. Kinh tế | Xu, mạng, bảng thua, nút Bỏ qua, cửa hàng demo | **Có, kể được chuyện kiếm tiền** |
| 7. Năm mươi màn | Các vật cản còn lại | Có |
| 8. Giữ chân | Mục 9 | Có |
| 9. Ra mắt | Video, README, bài phân tích | Bản cuối |

Nếu thiếu thời gian, cắt từ mốc 8 trước.

## 15. Phần còn chưa chắc

- Khăn phủ, nắp kính, mèo quầy: dựa vào video và mô tả, chưa gặp khi chơi.
- Bên trong Sandy Pass, Teams (màn 50) và màn hình sự kiện: t chưa thấy.
- Âm thanh: t không nghe được, cần m nghe bản gốc.
- Có game đá bào nào trùng luật không: một lượt tìm không thấy, nên tìm lại trước khi đăng.

## Nguồn

- [Video màn 11–20](https://www.youtube.com/watch?v=2AIrf3q4NjE): luồng thua ở khoảng 7:05–7:30, thưởng 25/50/75
- [Video màn 1–10](https://www.youtube.com/watch?v=ouj5Wv67TTg): mốc mở và tên booster, màn hình thắng
- [Video màn 266–269](https://www.youtube.com/watch?v=Y6pGyuF9mHA): rèm đếm số, thanh sự kiện
- [Video màn 1–50](https://www.youtube.com/watch?v=-WRW_TczHYI), [màn 500](https://www.youtube.com/watch?v=KH168pqy0_c)
- App Store [Mỹ](https://apps.apple.com/us/app/sand-loop/id6754363534), [Anh](https://apps.apple.com/gb/app/sand-loop/id6754363534), [Úc](https://apps.apple.com/au/app/sand-loop/id6754363534), [Canada](https://apps.apple.com/ca/app/sand-loop/id6754363534): đánh giá, gói mua, lịch sử phiên bản
- [AppMagic: biến thua cuộc thành doanh thu](https://appmagic.rocks/blog/fail-offers)
- [Adrian Crook: đường độ khó là chiến lược doanh thu](https://adriancrook.com/difficulty-curve-revenue-strategy/)
