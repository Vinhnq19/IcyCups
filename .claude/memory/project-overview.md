# Tổng quan

- **Mục đích:** học làm trọn một game puzzle, đăng itch.io, đưa vào CV xin việc Unity Developer. Người dùng quyết định và học; AI viết code và giải thích.
- **Nền tảng:** web và Android. Bản web chơi được: https://vinhnq19.github.io/IcyCups/, trang itch để trình bày. Không có hạn chót.
- **Tình trạng (02/01/2027):** luật, 9 màn và UI đã thử trên bản HTML nằm ngoài repo này. Bản Unity xong K1 và K2 của MiniKit: lưu game, đổi màn hình, chuyển động, bản web và APK, với hai màn thử. Mốc 1 xong: chạm vào tranh thì đá sụp, ba cách duyệt đã đo, shader đá đủ. Chưa có ly, băng, thắng thua. Bước kế là mốc 2 (luật lõi), chờ người dùng bảo.
- **Mốc:** 0 đến 9, ở mục 10 của `docs/ke-hoach-trien-khai.md`. Mốc 0 xong ngày 31/12/2026, mốc 1 ngày 02/01/2027. Bản đầu công khai ở mốc 5. Kế hoạch dự kiến công khai mã nguồn từ mốc đó.

## Tài liệu nào cho việc nào

| Việc | Đọc |
|---|---|
| Kiến trúc, thuật toán, test, mục tiêu hiệu năng | `docs/ke-hoach-trien-khai.md` mục 3, 4, 9 |
| Luật chính xác của ly, vật cản, booster, kinh tế | `docs/thiet-ke-da-bao.md` mục 3 đến 6 |
| Tính năng giữ chân, danh sách màn hình | `docs/thiet-ke-da-bao.md` mục 9, 10 |
| Hiệu ứng | `docs/hieu-ung.md` |
| Từng màn: tranh, độ khó, ý đồ | `docs/ke-hoach-50-man.md` |
| Số đo bản gốc | `docs/du-lieu-sand-loop.md` |
| Bộ khung dùng chung MiniKit (đã duyệt) | `docs/thiet-ke-bo-khung.md` |
| Tự build, đăng bản web, số đo | `docs/hoc/build.md`, `docs/benchmark.md` |
| Đọc hiểu code đã viết, tự kiểm tra | `docs/hoc/minikit-k1.md`, `docs/hoc/minikit-k2.md`, `docs/hoc/moc-1.md` |
| Kiến thức quảng cáo để phỏng vấn | `docs/hoc/quang-cao.md` |
| Lý do đã chọn, câu hỏi phỏng vấn | `docs/hoi-dap.md` |

`nghien-cuu-sand-loop.md` và `bao-cao-tong-hop.md` là tài liệu cũ. Lệch với file khác thì tin file kia.
Các link tới `prototype/` và `art/` trong tài liệu trỏ về thư mục bản HTML, không có trong repo này.
