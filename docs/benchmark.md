# Số đo hiệu năng

Chỉ ghi số đã đo ở bản thường, kèm máy, trình duyệt và ngày. Số chưa đủ thông tin thì chưa đưa vào CV.

| Ngày | Bản | Đang có gì trên màn hình | Máy | FPS | Khung chậm nhất | Ai đo |
|---|---|---|---|---|---|---|
| 31/12/2026 | Web trên GitHub Pages, bản 3 | Màn thử K2, chưa có hạt đá | Oppo A78, Chrome trên Android | 90 | chưa ghi | M đọc trên bảng FPS |
| 31/12/2026 | APK thường | Màn thử K2, đứng yên, chưa có hạt đá | Oppo A78 (CPH2565), Android 15 | 60,4 | 16,8 ms trong 12 giây | Đo qua cáp bằng `adb`, 728 khung hình |
| 02/01/2027 | Web thường, mở từ máy tính qua cáp | Mốc 1, quét tay liên tục cho đá sụp, shader màu phẳng | Oppo A78 (CPH2565), Chrome 159 | 90,5 | 11,2 ms trong 3 lượt, mỗi lượt 5 giây | Đo bằng `requestAnimationFrame` |
| 02/01/2027 | APK thường | Như trên | Oppo A78 (CPH2565), Android 15 | 60 | 0 khung rớt trong 908 khung, 3 lượt | `SurfaceFlinger --timestats` |
| 02/01/2027 | Web thường, chạy trên máy | Như trên | Ryzen 7 4800H, Chrome 159 vẽ ở nhịp 180 Hz; máy có Radeon và GTX 1650, chưa ghi Chrome dùng card nào | 180 | 6,2 ms trong 3 lượt, mỗi lượt 5 giây | Đo bằng `requestAnimationFrame` |
| 02/01/2027 | Web thường, mở từ máy tính qua cáp | Như trên, shader đá đủ: viền sáng, bóng dốc, lấp lánh | Oppo A78 (CPH2565), Chrome 159 | 90,6 | 11,2 ms trong 3 lượt, mỗi lượt 5 giây | Đo bằng `requestAnimationFrame` |
| 02/01/2027 | APK thường | Như dòng trên, quét tay cho đá sụp | Oppo A78 (CPH2565), Android 15 | 60 | 0 khung rớt trong 908 khung, 3 lượt | `SurfaceFlinger --timestats` |
| 02/01/2027 | Web thường, chạy trên máy | Như dòng trên, quét tay cho đá sụp | Ryzen 7 4800H, card tích hợp Radeon, Chrome 159, khung vẽ 544×945 | 180 | 6,3 ms trong 3 lượt, mỗi lượt 5 giây | Đo bằng `requestAnimationFrame` |

FPS ở cả ba nơi bị chặn bởi tần số màn hình (90, 60 và 180 Hz), nên bảng cho thấy game theo kịp, không cho thấy còn dư bao nhiêu. Trong Editor, cả màn chơi có 5 lượt vẽ, cả lúc đứng yên lẫn lúc đá sụp; tranh đá là một lượt. Chạy và vẽ đá không sinh rác bộ nhớ: test `Square_IceIsFalling_RunningAndDrawingItMakesNoGarbage` đo trong Editor ngày 02/01/2027; bản Development trên web cũng ra 0 byte, đo trước khi có shader đủ.

APK ngày 31/12 dùng khoảng 237 MB bộ nhớ (PSS) và khoảng 49% của một nhân CPU; APK ngày 02/01 dùng khoảng 249 MB. Màn hình đang chạy ở 60 Hz khi mở APK, dù máy hỗ trợ 90 Hz.

## Ba cách cho đá rơi (02/01/2027)

Lưới 128×128 ô, 60 nhịp mỗi giây, mỗi nhịp 2 bước rơi. Mỗi nhịp có tối đa 16,7 ms; mục tiêu là dưới 2 ms.

- **A, `FullScan`:** mỗi bước xem mọi ô.
- **B, `AwakeColumns`:** bỏ qua cột không còn gì để rơi.
- **C, `AwakeRows`:** mỗi cột nhớ hàng thấp nhất còn phải xem. Bước trước có hơn 4.096 hạt rơi thì bước này xem mọi ô, vì lúc đó ghi nhớ tốn hơn bỏ qua.

Số trong bảng là micro giây mỗi nhịp, theo thứ tự đá đang rơi / nhịp có nhiều hạt rơi nhất / đá đứng yên.

| Nơi chạy, bản thường | A | B | C |
|---|---|---|---|
| Ryzen 7 4800H, Chrome 159 | 182 / 89 / 130 | 84 / 442 / 0,48 | 69 / 264 / 0,48 |
| Oppo A78, Chrome 159 | 481 / 391 / 370 | 370 / 2.564 / 3,0 | 313 / 1.488 / 2,9 |
| Oppo A78, APK | 598 / 493 / 458 | 306 / 2.465 / 2,1 | 251 / 1.472 / 1,8 |

Ba cách cho cùng mã băm `91b35f5e` ở cả ba nơi, nên khác nhau về tốc độ chứ không khác kết quả.

**Chọn C.** Nó nhanh nhất khi đá đang rơi và gần như không tốn gì khi đá đứng yên. Ở nhịp có nhiều hạt rơi nhất nó chậm hơn A khoảng 3 đến 4 lần, nhưng cả ba cột đều dưới 2 ms. Cách B vượt 2 ms ở nhịp đó trên Oppo.

Cách đo: trang mở với `?bench`, trên Android mở bằng `am start` kèm `icycups://run?bench`. Bài đo chạy một bản ghi 400 nhịp, chạm mỗi 5 nhịp để đá rơi suốt, đầu tiên khoét cả đáy tranh cho mọi hạt cùng rơi (30.420 lượt dời trong nhịp có nhiều hạt rơi nhất). Mỗi số là trung vị của 5 mẫu, mỗi mẫu ít nhất 200 ms, chạy theo thứ tự A, B, C, C, B, A rồi lấy trung bình hai lượt. Cột đá đứng yên đo lưới còn lại sau bản ghi, không phải tranh đầy. Bài đo chỉ tính phần mô phỏng, không tính phần vẽ.
