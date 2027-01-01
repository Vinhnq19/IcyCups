# Thiết kế bộ khung dùng chung: MiniKit

Viết ngày 31/12/2026. Trạng thái: **đã duyệt ngày 31/12/2026, đang làm**. Đã viết K1 và K2. Chưa có K3 trở đi.

Chỗ nào ghi **[M chọn]** là m đã quyết. Còn lại là t đề xuất, m sửa thoải mái.

## 1. Mục đích

Một bộ khung Unity của riêng m. Icy Cups dùng đầu tiên, game sau chép một thư mục sang là dùng được.

**Phải đạt**

- Game mới có sẵn lưu game, âm thanh, popup, cài đặt, hai ngôn ngữ mà không viết lại.
- M giải thích được từng phần khi phỏng vấn: làm gì, vì sao, đã bỏ cách nào.
- Lõi test được bằng `dotnet test`, không phải mở Unity.
- Chạy trên web (itch) và Android.

**Không làm**

- Không có luật chơi. Đá, ly, băng chuyền, tác dụng của từng booster ở lại Icy Cups.
- Phần nền không chứa màn chơi, cửa hàng, quà, vé mùa. Chúng là module riêng, game nào không cần thì không chép **[M chọn]**.
- Không chép code từ template của người khác **[M chọn]**.
- Không thêm thư viện ngoài. Khung chỉ dùng gói có sẵn của Unity. Ngoại lệ duy nhất là gói nối quảng cáo LevelPlay, và nó nằm riêng (mục 6).

**Coi là hỏng, dù chạy được**

- Khung có dòng nào nhắc tới ly, đá, băng chuyền.
- Muốn dùng âm thanh mà phải kéo theo cả mạng và xu.
- Bỏ một module không dùng mà phải sửa code của khung.
- M không giải thích nổi một lớp nào đó để làm gì.

## 2. Các cách đã cân nhắc

| Cách nối các hệ thống | Được | Mất |
|---|---|---|
| **A. DI nối tay [M chọn]** | Đọc một file thấy cả game nối ra sao; thiếu thứ gì thì không biên dịch được; không cần thư viện | File nối dài dần theo game; tự lo thứ tự tạo và dọn dẹp |
| B. VContainer | Ít code nối, quản lý vòng đời theo màn hình | Quên khai báo thì chạy mới báo lỗi; thêm thư viện phải học và phải kèm giấy phép |
| C. Service Locator | Gần với Singleton, dễ quen | Phụ thuộc vẫn bị giấu bên trong từng lớp |

Chọn A vì khung chỉ có khoảng tám dịch vụ, và m muốn hiểu DI từ gốc. Mục 10 nói khi nào và làm sao chuyển sang B.

## 3. Kiến trúc

### Ba tầng

```
┌─ Game ───────────────────────────────────────────────────┐
│  Luật chơi · hình ảnh · GameRoot                          │
└──────┬───────────────────────────────────────────┬───────┘
       │ dùng cái nào thì chép cái đó               │
┌──────▼───────────────────────────────────┐       │
│ Module                                    │       │
│ Offers · Daily · Events ──► Economy       │       │
│ Levels · Ads                              │       │
└──────┬───────────────────────────────────┘       │
       │ dùng                                       │
┌──────▼───────────────────────────────────────────▼───────┐
│ Nền, game nào cũng có                                     │
│ MiniKit.Unity   Âm thanh · Popup · Màn hình · Chuyển động  │
│        │ dùng                                             │
│ MiniKit.Core    Lưu game · Cài đặt · Ngôn ngữ · Đồng hồ    │
└──────────────────────────────────────────────────────────┘
```

Mũi tên không bao giờ đi ngược lên. Nền không biết module nào tồn tại. Module chỉ dùng Core, không đụng tới Unity.

| Assembly | Được tham chiếu | Đụng tới UnityEngine |
|---|---|---|
| `MiniKit.Core` | không gì cả | Không, `noEngineReferences: true` |
| `MiniKit.Unity` | Core, uGUI, TextMeshPro, Input System | Có |
| `MiniKit.Levels`, `MiniKit.Economy`, `MiniKit.Ads` | Core | Không |
| `MiniKit.Offers`, `MiniKit.Daily`, `MiniKit.Events` | Core, Economy | Không |
| `*.Tests` | assembly nó kiểm tra | Chỉ trong Editor |

Assembly definition biến luật này thành lỗi biên dịch: lỡ gọi `UnityEngine` trong Core là không chạy được, khỏi phải nhắc nhau.

### Thư mục

Mỗi module là một gói riêng:

```
Packages/
  com.vinhnq.minikit/            nền, bắt buộc
    AI.md                        hướng dẫn cho AI: chọn module, chọn cách nối (mục 10)
    Runtime/Core/                Save · Settings · Localization · Clock · Random · StateMachine · Popup
    Runtime/Unity/               Boot · SaveStores · Audio · Popup · Screens · Motion · Haptics · Widgets
    Tests/Editor/                test chạy trong Unity
    Tests/Dotnet~/               project dotnet test, dùng chung file test với Tests/Editor
    Samples~/Demo/               một cảnh thử đủ mọi phần
  com.vinhnq.minikit.economy/    xu, mạng, túi đồ
  com.vinhnq.minikit.levels/     tiến trình màn chơi
  com.vinhnq.minikit.offers/     cửa hàng, nút Bỏ qua
  com.vinhnq.minikit.daily/      quà hằng ngày, nhiệm vụ
  com.vinhnq.minikit.events/     vé mùa, đua với máy
  com.vinhnq.minikit.ads/        luật hiện quảng cáo, bản giả để thử
  com.vinhnq.minikit.ads.levelplay/   nối SDK LevelPlay thật, chỉ Android và iOS
```

**Bỏ qua một module nghĩa là không chép thư mục đó.** Code không có mặt thì không biên dịch và không làm nặng bản web. Module ghi rõ gói nó cần trong `package.json`, nên chép Daily mà quên Economy thì Unity báo thiếu gói ngay.

Unity gọi kiểu này là embedded package. Nó nằm trong Git của game, sửa được trực tiếp, và Unity tự nhận test bên trong. Có từ ba game trở lên thì tách ra repo riêng, vì lúc đó sửa lỗi ở một nơi mới đáng công.

`.gitignore` đang bỏ qua mọi `*.csproj`, nên cần thêm ngoại lệ cho project trong `Tests/Dotnet~`.

### Nối mọi thứ: GameRoot

`GameRoot` là nơi duy nhất tạo đối tượng và đưa phụ thuộc vào. Người ta gọi chỗ này là **composition root**.

```csharp
public sealed class GameRoot : MonoBehaviour
{
    [SerializeField] private KitConfig _config;      // ScriptableObject
    [SerializeField] private KitSceneRefs _refs;     // canvas, nguồn âm thanh
    [SerializeField] private HomeScreen _home;

    private Kit _kit;

    private void Awake()
    {
        _kit = Kit.Create(_config, _refs);
        var coins = new Wallet(_kit.Save, startAmount: 1000);
        var lives = new Lives(_kit.Save, _kit.Clock, max: 5, refillMinutes: 30);

        _home.Init(_kit.Popups, _kit.Audio, coins, lives);
        _kit.Screens.Go(_home);
    }

    private void Update() => _kit.Tick(Time.unscaledDeltaTime);
    private void OnDestroy() => _kit?.Dispose();
}
```

`Kit.Create` tạo dịch vụ theo thứ tự: đồng hồ → lưu game → cài đặt → ngôn ngữ → âm thanh → chuyển động → popup → màn hình. K2 mới có đồng hồ, lưu game, chuyển động và màn hình. `Dispose` gỡ event rồi ghi file lưu lần cuối.

**Luật quan trọng nhất của cả khung: chỉ `GameRoot` được cầm `Kit`.** Các lớp khác nhận đúng thứ chúng cần, như `IPopups` hay `IAudio`. Nếu đưa cả `Kit` đi khắp nơi thì nó thành Service Locator, đúng thứ đã loại ở mục 2.

`MonoBehaviour` không có constructor nhận tham số, nên dùng hàm `Init(...)` thay thế.

Việc ghi ngay khi người chơi rời đi nằm ở `LeaveWatcher`. Trên Android nó nghe `OnApplicationPause` và cả lúc mất focus (chia đôi màn hình, bảng hệ thống); trên web nó hỏi thẳng trang web, vì đóng tab thì Unity không báo gì.

### Một Update duy nhất

Khung không rải `Update` ở từng lớp. `Kit.Tick` gọi lần lượt lưu game, chuyển động, âm thanh. Thứ tự luôn rõ, và test chỉ việc gọi `Tick(0.1f)` để tua thời gian.

### Một scene

Màn hình là prefab trong cùng một scene, không đổi scene. `GameRoot` luôn sống nên không cần `DontDestroyOnLoad`, không có khoảng trống lúc nạp scene. Game có thế giới lớn thì cách này không hợp, xem mục 10.

## 4. MiniKit.Core

### 4.1 Lưu game

**Làm gì.** Mỗi hệ thống giữ một ngăn riêng trong file lưu: cài đặt, xu, mạng, tiến trình. Khung không biết trong ngăn có gì.

```csharp
public interface ISave
{
    SaveSection<T> Open<T>(string key, int version, Func<int, string, string> upgrade = null)
        where T : class, new();
    bool Flush();          // false khi ghi lỗi, sẽ tự thử lại
}

var section = save.Open<ProgressData>("progress", version: 2, upgrade: ProgressUpgrade.Run);
section.Data.Level = 12;
section.MarkDirty();
```

| Tình huống | Xử lý |
|---|---|
| Khi nào ghi | Có thay đổi thì ghi sau 0,5 giây. Ghi ngay khi app bị ẩn hoặc sau việc quan trọng như tiêu xu |
| Tắt máy giữa lúc ghi | Trước khi ghi, chép bản tốt gần nhất sang bản dự phòng. Bản dự phòng đang là bản lành duy nhất thì không đụng vào |
| Có file nhưng đọc không được | Thử lại ba lần. Vẫn không được thì khóa mọi ngăn và không ghi gì, để lỗi nhất thời không đè mất tiến trình |
| File hỏng | Mã kiểm tra không khớp thì đọc bản dự phòng. Cả hai hỏng thì bắt đầu mới, và giữ file hỏng lại để xem (tối đa ba bản mỗi file). Không giữ lại được, ví dụ máy đầy, thì khóa và không ghi gì |
| Mở game ở hai tab | Trước khi ghi thì đọc lại file. Tab khác đã lưu hoặc đã xóa thì tab này ngừng ghi cho tới khi mở lại, để không đè mất tiến trình mới hơn |
| Ghi không được | Thử lại sau mỗi 5 giây. `ISave.Status` cho game biết để báo người chơi |
| Bản game mới, file cũ | Chạy từng bước nâng cấp: 1 → 2 → 3 |
| Bản game cũ, file mới hơn | Dùng dữ liệu mặc định và **không ghi đè** ngăn đó. Nếu cả định dạng file mới hơn (dòng đầu `MK2` trở lên) thì khóa hết và không ghi gì. Vì vậy mọi định dạng sau này phải giữ nguyên kiểu dòng đầu |

Không mã hóa. Game chơi một mình, không có bảng xếp hạng thật, nên người chơi sửa file chỉ ảnh hưởng chính họ. Mã kiểm tra dùng để phát hiện file hỏng, không phải chống gian lận.

**Kỹ thuật.** Core không gọi được `JsonUtility`, nên việc đổi sang JSON đi qua `ISaveCodec`, còn việc ghi đi qua `ISaveStore`:

| Lớp | Chạy ở đâu | Ghi vào đâu |
|---|---|---|
| `FileSaveStore` | Android, Editor | File trong thư mục được đưa vào (`persistentDataPath/save`), ghi file tạm rồi đổi tên. Nằm ở Core vì chỉ dùng `System.IO` |
| `WebSaveStore` | Web | `localStorage` của trình duyệt, qua một file `.jslib` nhỏ |
| `MemorySaveStore` | Test | Bộ nhớ, giả lập được file hỏng và ghi lỗi |

**Bẫy trên web.** Tài liệu Unity ghi rằng `persistentDataPath` trên web được tạo từ địa chỉ trang. Nhiều người làm game trên itch báo rằng đăng bản mới thì địa chỉ đổi và file lưu biến mất ([ví dụ](https://itch.io/t/140214/persistent-data-in-updatable-webgl-games)). `localStorage` gắn với tên miền chứ không gắn với đường dẫn, và ghi xong ngay chứ không phải đợi đồng bộ. Tuy vậy cũng [có người báo](https://itch.io/t/2346400/html5-local-storage-is-lost-at-every-update) mất `localStorage` sau khi cập nhật, nên phải thử thật. **Đã thử ngày 31/12/2026 trên GitHub Pages:** đăng bản 2 đè bản 1, file lưu còn nguyên. Itch chưa thử, vì bản chơi được không đặt ở đó.

Các game trên itch có thể chung tên miền, nên tên khóa phải kèm mã riêng của game.

**Pattern:** Adapter (`ISaveStore`, `ISaveCodec`).

### 4.2 Cài đặt

Nhạc, tiếng, rung, ngôn ngữ, giảm chuyển động. Đổi giá trị thì phát event, âm thanh và giao diện tự cập nhật.

```csharp
public interface ISettings
{
    float MusicVolume { get; set; }
    float SfxVolume { get; set; }
    bool Haptics { get; set; }
    bool ReducedMotion { get; set; }
    string Language { get; set; }
    event Action Changed;
}
```

Cài đặt riêng của Icy Cups, như biểu tượng vị cho người mù màu, nằm trong ngăn lưu của game.

**Pattern:** Observer, bằng event C# mà m đã quen.

### 4.3 Hai ngôn ngữ

Một file CSV, hai ngôn ngữ nằm cạnh nhau:

```
key,en,vi
popup.quit.title,Leave this level?,Rời màn này?
lives.next,Next life in {0},Mạng tiếp theo sau {0}
```

- Thiếu tiếng Việt thì hiện tiếng Anh. Thiếu cả hai thì hiện `[popup.quit.title]` để dễ thấy lỗi.
- Component `LocalizedText` gắn vào chữ, tự đổi khi đổi ngôn ngữ.
- Test quét cả bảng: khóa trùng, ô trống, số lượng `{0}` hai bên lệch nhau.

**Chọn CSV vì** `JsonUtility` không đọc được dạng từ điển, và CSV mở bằng Google Sheets được. Hiện `Assets/Localization/vi.json` có 358 câu, dùng chính câu tiếng Anh làm khóa, nên sửa một chữ tiếng Anh là mất bản dịch. File đó lẫn nhiều chữ ghi chú của bảng UI bản HTML, nên câu nào cần thì chuyển sang `Assets/Localization/strings.csv` khi làm màn hình đó, với khóa có nghĩa. K1 mới chuyển tên 50 màn và 8 câu mẹo. File JSON cũ giữ nguyên.

### 4.4 Đồng hồ và số ngẫu nhiên

```csharp
public interface IClock { DateTime UtcNow { get; } DateTime Today { get; } }   // Today: ngày trên máy người chơi
public sealed class SeededRandom { public SeededRandom(uint seed); public int Range(int min, int max); }
```

Test dùng `FakeClock` để tua 30 phút trong một dòng. `SeededRandom` cho cùng seed thì ra cùng dãy số.

**Icy Cups không dùng `SeededRandom` cho luật đá rơi.** Luật đó phải viết lại đúng hàm băm của bản HTML để khớp chín bản ghi lời giải, nên nằm trong lõi của game. Số ngẫu nhiên của khung chỉ dùng cho việc như chọn biến thể tiếng.

### 4.5 State machine

Một lớp nhỏ: mỗi trạng thái có `Enter`, `Exit`, và danh sách bước chuyển được phép. Chuyển sai thì báo lỗi ngay thay vì chạy tiếp trong trạng thái lạ.

Khung dùng nó cho luồng màn hình. Game dùng lại cho luồng ván chơi nếu muốn.

### 4.6 Phần lõi của popup

Core giữ thứ tự popup và lớp nền cho Presenter, nên test được mà không cần Unity. Chi tiết ở mục 5.2.

## 5. MiniKit.Unity

### 5.1 Âm thanh

Mỗi tiếng là một file `SoundCue` (ScriptableObject), chỉnh trong Inspector: danh sách biến thể, âm lượng, khoảng lệch cao độ, số tiếng tối đa phát cùng lúc, khoảng cách tối thiểu giữa hai lần.

```csharp
public interface IAudio
{
    void Play(SoundCue cue, float pitchStep = 0);
    ILoop StartLoop(SoundCue cue);     // loop.Intensity = 0..1
    void PlayMusic(MusicCue cue);
}
```

- **Nguồn phát dùng lại:** tạo sẵn 12 `AudioSource`. Hết chỗ thì cắt tiếng cũ nhất.
- **Nhạc:** hai nguồn, mờ dần từ bài này sang bài kia.
- **Vòng lặp có cường độ:** hợp với tiếng đá rơi, âm lượng theo số hạt mỗi giây.
- **`pitchStep`:** ly đầy liên tiếp thì lên từng nốt.

**Trên web:** trình duyệt chặn tiếng tới lần chạm đầu, nên khung giữ bài nhạc lại và phát sau lần chạm đó. Unity chỉ hỗ trợ một phần AudioMixer trên web, nên khung chỉnh âm lượng thẳng trên `AudioSource`.

**Pattern:** Object Pool, ScriptableObject làm dữ liệu.

### 5.2 Popup

Mỗi popup tách làm hai theo **MVP**:

| Phần | Là gì | Được làm gì |
|---|---|---|
| View | `MonoBehaviour` trên prefab | Hiện chữ, báo nút vừa bấm. Không quyết định gì |
| Presenter | Lớp C# thuần | Nhận nút bấm, gọi dịch vụ, quyết định hiện gì |

```csharp
public interface IConfirmView : IPopupView { event Action Yes; event Action No; void SetText(string title); }

public sealed class ConfirmPresenter : PopupPresenter<IConfirmView, bool>
{
    public ConfirmPresenter(IConfirmView view, string title) : base(view)
    {
        view.SetText(title);
        view.Yes += () => Close(true);
        view.No  += () => Close(false);
    }
}

popups.Show(_confirmPrefab, view => new ConfirmPresenter(view, title), leave => { if (leave) GoHome(); });
```

Test tạo một View giả, bấm "Yes" rồi xem kết quả, không cần mở Unity.

- **Chồng:** mở popup trên popup, ví dụ Cài đặt → hỏi lại trước khi xóa.
- **Xếp hàng:** `Enqueue` đợi popup đang mở đóng xong mới hiện, ví dụ quà rồi tới thông báo.
- **Nút Back Android và phím Esc** đóng popup trên cùng. Popup bắt buộc thì chặn được.
- **Đóng là đóng ngay.** Kết quả trả về liền, hình mờ dần chỉ để nhìn. Bấm hai lần liền chỉ tính một lần.
- Prefab được giữ lại dùng lần sau, không tạo mới mỗi lần mở.

Khung kèm hai popup: Hỏi lại và Cài đặt. Hình dáng do game thay prefab.

**Pattern:** MVP, Factory (hàm tạo Presenter), Stack và Queue.

### 5.3 Màn hình

`Screens.Go(screen)` chạy: tối dần → tối hẳn một khung hình → `Exit` màn cũ → `Enter` màn mới → sáng dần. Trong lúc chuyển thì khóa chạm, và gọi `Go` lần nữa sẽ bị từ chối. Màn nào báo lỗi thì ghi log và vẫn sáng lại.

Phần thứ tự là `ScreenFlow` trong Core, một state machine được `Kit.Tick` đẩy đi. **Đã bỏ `Awaitable`** (đổi ở K2): nó chạy theo khung hình của Unity, nằm ngoài `Kit.Tick`, nên trái luật một Update duy nhất và test không tua được.

### 5.4 Chuyển động

Lớp `Tweens`, một bộ nhỏ tự viết: phóng, dời, mờ, với vài đường cong có sẵn, gồm đường cong nảy `OutBack`. Lắc sẽ thêm ở mốc 3, khi có chỗ dùng.

- Lưu trong mảng struct cấp sẵn, không tạo rác bộ nhớ lúc chơi.
- Tween mới lên cùng một thứ thì thay tween cũ, tránh hai bên giằng nhau.
- Đối tượng bị hủy thì tween tự dừng.
- Bật "giảm chuyển động" thì nhảy thẳng tới kết quả.

Nhịp độ nằm trong `MotionConfig` (ScriptableObject): độ lún nút, độ nảy popup, thời gian mờ. Chỉnh một chỗ, cả game đổi theo.

**Đã bỏ PrimeTween, DOTween:** tốt hơn và nhiều tính năng hơn, nhưng là thư viện ngoài. Nếu game sau cần chuỗi hiệu ứng phức tạp thì nên dùng chúng, đừng cố nuôi bộ tự viết.

### 5.5 Món nhỏ

| Món | Làm gì |
|---|---|
| `KitButton` | Lún ngay khi ngón tay chạm, có tiếng, có rung |
| `SafeArea` | Tránh tai thỏ và thanh điều hướng |
| `IHaptics` | Rung nhẹ, vừa, mạnh trên Android; bản web không làm gì |
| `DebugPanel` | FPS, khung hình chậm nhất, rác bộ nhớ, xóa file lưu. Đã làm ngày 31/12/2026, sớm hơn K3 vì mốc 1 cần đo. Người chơi không thấy nút nào: web mở bằng `?debug`, điện thoại giữ ba ngón một giây, bàn phím nhấn F1. Đổi ngôn ngữ thêm ở K3 |

## 6. Các module, gắn thêm khi cần

| Module | Có gì | Icy Cups dùng cho | Game loại nào nên bỏ |
|---|---|---|---|
| **Economy** | Xu, mạng, túi đồ, kiểu `Reward` | Xu, 5 mạng, số lượng booster | Game chơi một mạch, không có tiền tệ |
| **Levels** | Thứ tự màn, màn đã qua, mở khóa tính năng theo màn | 50 màn, booster mở ở màn 6, 8, 11, 16 | Game vô tận, game một màn |
| **Offers** | Món bán, giá, giới hạn lượt mỗi ngày, nút Bỏ qua thay quảng cáo | Cửa hàng, chơi tiếp, nhân đôi xu | Game không bán gì |
| **Daily** | Quà theo ngày, nhiệm vụ hằng ngày | Thẻ tích điểm, Đơn của khách | Game chơi một lần rồi thôi |
| **Events** | Thanh thưởng theo mốc, đua với đối thủ giả, lịch theo mùa | Gom ô giấy, Vé mùa hè, Thi quầy, Tết và Trung thu | Như trên |
| **Ads** | Quảng cáo có thưởng, xen giữa, banner; xin đồng ý; giới hạn lượt | **Không dùng [M chọn]** | Game chỉ chạy trên itch, game không gắn quảng cáo |

**Luật chung cho mọi module**

- Chỉ có phần xử lý và test, không có hình. Giao diện mỗi game một khác nên game tự làm; `Samples~` có popup mẫu để chép.
- Số liệu do game truyền vào: giá, số ngày, mốc thưởng. Module không ghi cứng số nào.
- Module không gọi module ngang hàng. Ví dụ "bấm Bỏ qua để nhân đôi quà" cần cả Offers lẫn Daily, nên game nối hai cái đó.
- Mỗi module có một hàm tạo chung, nên `GameRoot` chỉ thêm một hai dòng cho mỗi module.

**`Reward` là thứ nối các module lại:** một mã món và số lượng, ví dụ `("coin", 100)` hay `("booster.fill", 1)`. Cửa hàng, quà và vé mùa đều trả ra `Reward`, còn Economy cất vào đúng chỗ. Thêm loại quà mới thì không phải sửa cửa hàng.

**Nằm lại Icy Cups:** tác dụng của booster, công thức thưởng theo độ khó, tên đơn hàng, bốn đối thủ, thực đơn. Module chỉ biết "người chơi còn 2 cái `booster.fill`", không biết nó rót đá.

### Xu

```csharp
public sealed class Wallet
{
    public int Amount { get; }
    public event Action<int, int> Changed;     // cũ, mới
    public void Add(int amount);
    public bool TrySpend(int amount);          // không đủ thì trả false, không trừ gì
}
```

Không bao giờ âm, không tràn số. Tiêu xong là ghi file ngay. Game có hai loại tiền thì tạo hai `Wallet` với hai khóa.

### Mạng

Lưu số mạng và mốc giờ, không đếm ngược từng giây. Mở game lại thì tính xem đã hồi bao nhiêu.

| Tình huống | Xử lý |
|---|---|
| Tắt game 2 tiếng, 30 phút hồi một mạng | Hồi 4 mạng nhưng không quá số tối đa, phần phút lẻ được giữ |
| Đang đầy | Không chạy giờ. Mất mạng đầu tiên thì bắt đầu tính |
| Chỉnh đồng hồ lùi | Không mất mạng đang có, tính lại từ bây giờ |
| Chỉnh đồng hồ tới | Được mạng. Chấp nhận, vì chống được thì phải có máy chủ |

Số mạng tối đa và số phút hồi do game truyền vào.

### Bẫy chung của Offers, Daily, Events

| Tình huống | Xử lý |
|---|---|
| Bấm nhận hai lần thật nhanh | Ghi "đã nhận" trước, rồi mới cộng thưởng |
| Thoát game giữa lúc nhận | Ghi trạng thái và phần thưởng trong cùng một lần lưu |
| Sang ngày mới | Theo ngày trên máy người chơi, không theo giờ UTC |
| Chỉnh đồng hồ lùi | Không cho nhận lại quà của ngày đã nhận |
| Lỡ một ngày | Do game chọn: giữ nguyên hoặc về đầu. Icy Cups giữ nguyên |
| Nhiều thứ cùng muốn bật popup | Đưa vào hàng đợi, game đặt giới hạn. Icy Cups tối đa một popup mỗi lần mở |

### Quảng cáo: module Ads

Icy Cups không chép module này. Nó có để game sau dùng, và để m có thứ thật mà kể khi được hỏi.

**Một cánh cửa chung.** Core có `IRewardGate`: "người chơi làm một việc, xong thì trả lời có được thưởng không". Cửa hàng, bảng thua, quà hằng ngày chỉ biết cánh cửa này.

```csharp
public interface IRewardGate
{
    bool IsReady { get; }
    void Request(string placement, Action<bool> done);   // gọi done đúng một lần
}
```

| Lớp | Nằm ở | Làm gì |
|---|---|---|
| `SkipGate` | Offers | Hiện thẻ "Bỏ qua và nhận thưởng". Icy Cups dùng |
| `RewardedAdGate` | Ads | Chiếu quảng cáo có thưởng thật |

Đổi từ demo sang quảng cáo thật là đổi **một dòng** trong `GameRoot`.

**Trong module Ads**

| Phần | Làm gì |
|---|---|
| `IAdProvider` | Bọc SDK: tải, chiếu, báo sự kiện. Phần còn lại không biết đang dùng mạng nào |
| `FakeAdProvider` | Bản giả để thử trong Editor. Giả được: hết quảng cáo, tải chậm, tắt giữa chừng, thưởng về sau khi đã đóng |
| `LevelPlayAdProvider` | Bản thật, ở gói riêng vì phải kéo theo SDK |
| `IConsentProvider` | Xin đồng ý trước khi khởi động quảng cáo |
| `AdPolicy` | Quyết định lúc này có được hiện quảng cáo xen giữa không |
| `AdService` | Điều phối: xin đồng ý → khởi động → tải sẵn → chiếu → tải cái kế |

**`AdPolicy` nhận số do game đặt:** từ màn mấy mới có quảng cáo, chờ bao lâu sau khi mở game, cách nhau bao lâu, nghỉ bao lâu sau quảng cáo có thưởng, tối đa mấy lần mỗi ngày, đã mua gói bỏ quảng cáo chưa. Tất cả là C# thuần nên test được bằng đồng hồ giả.

| Tình huống | Xử lý |
|---|---|
| Sự kiện "được thưởng" về **sau** sự kiện "đã đóng" | Tài liệu LevelPlay ghi rõ chuyện này có xảy ra. Đợi thêm một khoảng ngắn sau khi đóng rồi mới kết luận |
| Người chơi tắt giữa chừng | Không thưởng, không báo lỗi, không trừ lượt trong ngày |
| Tải thất bại | Thử lại sau 2, 4, 8 giây…, tối đa 60 giây. Không gọi liên tục |
| Không có quảng cáo | Ẩn nút hoặc báo "chưa có quảng cáo", không để nút bấm không phản hồi |
| Sự kiện đến từ luồng khác | Chuyển về luồng chính rồi mới đụng tới Unity |
| Quảng cáo đang chiếu | Tắt tiếng, dừng game; đóng thì trả lại đúng như cũ |
| Đã mua gói bỏ quảng cáo | Tắt xen giữa và banner, giữ quảng cáo có thưởng vì người chơi tự chọn xem |

**Pattern:** Adapter (`IAdProvider`), Strategy (đổi `IRewardGate`), state machine cho vòng đời một quảng cáo.

**Trên web:** LevelPlay và AdMob là SDK cho điện thoại. Bản web dùng `SkipGate`. Cổng game web có SDK riêng, muốn dùng thì viết thêm một `IAdProvider`.

## 7. Bảng design pattern

| Pattern | Ở đâu | Giải quyết chuyện gì |
|---|---|---|
| Dependency Injection | Mọi dịch vụ, nối ở `GameRoot` | Nhìn constructor là biết lớp cần gì; thay bản giả để test |
| Observer | Cài đặt, xu, mạng, ngôn ngữ | Giao diện tự cập nhật, dịch vụ không biết giao diện là gì |
| MVP | Popup | Test phần quyết định mà không cần Unity |
| State Machine | Luồng màn hình | Không có biến cờ rải rác |
| Adapter | Lưu file, JSON, đồng hồ, rung | Đổi nền tảng mà không sửa chỗ gọi |
| Strategy | `IRewardGate`: nút Bỏ qua hoặc quảng cáo thật | Đổi cách nhận thưởng mà không sửa cửa hàng, bảng thua |
| Factory | Tạo Presenter | Khung mở được popup mà không biết loại popup |
| Object Pool | Âm thanh, tween | Không tạo rác bộ nhớ lúc chơi |
| ScriptableObject làm dữ liệu | Tiếng, nhịp chuyển động | Chỉnh trong Inspector, không sửa code |

**Không dùng, và vì sao**

| Thứ | Vì sao |
|---|---|
| Singleton | Phụ thuộc bị giấu, khó thay bản giả |
| Event bus toàn cục | Khó biết ai nghe, ai chạy trước. Khung gắn event thẳng vào dịch vụ phát ra nó |
| ScriptableObject làm event | Phải lần trong Inspector mới biết ai nối với ai |

Khi đăng ký event thì phải gỡ. Quy ước: View gỡ trong `OnDestroy`, Presenter gỡ khi `Close`.

## 8. Test

| Chạy bằng | Kiểm tra |
|---|---|
| `dotnet test` | Lưu, nâng cấp, file hỏng, bảng chữ, thứ tự popup, Presenter, mọi module |
| Unity EditMode | `JsonUtility` ghi rồi đọc lại đúng, prefab đủ tham chiếu, assembly không tham chiếu ngược |
| Unity EditMode, `Tests/EditorUnity` | Tween trên đối tượng đã hủy, `Kit.Tick` không tạo rác, ghi khi rời app |
| Unity PlayMode | Cảnh thật: đổi màn hình, tắt mở lại vẫn giữ số |
| Tay, trên máy thật | Âm thanh, rung, file lưu trên itch, nút Back Android |

Những test phải có: tắt giữa lúc ghi vẫn đọc được bản cũ; bản cũ không ghi đè file mới; bấm hai lần chỉ trả kết quả một lần; tiêu quá số xu thì không đổi gì; đồng hồ lùi không mất mạng.

Mục tiêu: `Kit.Tick` tạo 0 byte rác mỗi khung hình lúc không mở popup. Đo bằng Profiler rồi mới ghi vào CV.

## 9. Thứ tự làm

Làm đủ mọi module **[M chọn]**, nhưng mỗi module viết đúng lúc Icy Cups cần tới nó. Làm hết từ đầu thì chưa có game nào dùng để biết thiết kế đúng hay sai, và hạt đá, phần quan trọng nhất, bị đẩy lùi.

| Bước | Làm | Cùng mốc | Xong khi |
|---|---|---|---|
| K1 | Core: lưu game, đồng hồ, số ngẫu nhiên, state machine, bảng chữ, `AI.md` | 0 | `dotnet test` qua |
| K2 | `GameRoot`, `Tick`, màn hình, chuyển động, nơi lưu trên web | 0 | Bản web và APK chạy; đăng hai bản lên GitHub Pages, file lưu còn nguyên |
| K3 | Popup, cài đặt, `KitButton`, `SafeArea` | 3 | Mở Cài đặt, đổi ngôn ngữ, thoát ra vào lại vẫn giữ |
| K4 | Âm thanh, rung | 3 | M nghe và nói "được" |
| K5 | Module Levels, túi đồ của Economy | 5 | Qua màn thì mở màn kế, booster mở đúng màn |
| K6 | Xu và mạng của Economy, module Offers | 6 | Đi hết luồng thua, hết mạng, chờ hồi bằng đồng hồ giả |
| K7 | Module Daily, Events | 8 | Tua đồng hồ giả qua 7 ngày, nhận đủ quà, không nhận trùng |
| K8 | Thử dùng lại | 9 | Chép riêng phần nền sang project trống thì chạy; thêm từng module vào vẫn chạy, không sửa dòng nào |
| K9 | Module Ads với bản giả | Sau K6, không chặn mốc nào | Test qua đủ các tình huống ở mục 6, cảnh Demo chạy được |
| K10 | Nối LevelPlay thật, chỉ quảng cáo thử | Khi đã cài gói Android | Xem hết một quảng cáo thử trên điện thoại m, nhận thưởng đúng một lần |

Mốc 1 (hạt đá) và mốc 2 (luật lõi) không cần thêm gì từ khung. Mỗi bước có một bài giải thích trong `docs/hoc/`, như kế hoạch đã định.

## 10. Khi nào và làm sao chuyển sang VContainer

### Dấu hiệu nên chuyển

Mỗi dấu hiệu xem được ở hai lúc: đọc kế hoạch khi chưa có code, và đo code khi game đã chạy.

| Dấu hiệu | Trong kế hoạch | Trong code |
|---|---|---|
| Quá nhiều thứ phải nối | Từ khoảng 20 dịch vụ, tính cả khung, module và game | `GameRoot` quá khoảng 200 dòng |
| Có nhóm chỉ sống trong một màn | Mỗi màn tạo từ khoảng 5 hệ thống riêng rồi bỏ đi | Lỗi do quên dọn khi thoát màn |
| Nhiều scene, mỗi scene một bộ dịch vụ | Kế hoạch có bản đồ, trận đấu, sảnh riêng | Dịch vụ phải truyền tay qua scene |
| Nhiều người cùng làm | Từ hai lập trình viên | `GameRoot` hay xung đột Git |

**Đủ hai dấu hiệu thì đề xuất chuyển.** Các ngưỡng trên là t ước lượng, sẽ chỉnh sau khi làm vài game. Chuyển vì "trông chuyên nghiệp hơn" thì không phải lý do.

### Để AI tự đề xuất khi đọc kế hoạch

File `AI.md` nằm trong gói nền, nên chép khung sang game nào thì hướng dẫn đi theo game đó. Claude, Codex hay Antigravity đều đọc được. `AI.md` bắt AI làm ba việc:

1. **Chọn module.** Đọc kế hoạch, đối chiếu bảng ở mục 6, nói rõ lấy module nào, bỏ module nào.
2. **Chấm bốn dấu hiệu ở trên.** Dấu hiệu nào có thì trích đúng câu trong kế hoạch. Kế hoạch không nói tới thì ghi "chưa rõ", không đoán.
3. **Báo kết quả rồi dừng.** AI chỉ đề xuất, m quyết. Không tự cài VContainer.

Kết quả có dạng cố định, ví dụ cho Icy Cups lúc này:

```
Module: lấy đủ năm, theo mốc 5, 6 và 8.
Cách nối: giữ nối tay (1/4 dấu hiệu).
  Nhiều thứ phải nối    CÓ      khoảng 8 của khung, 10 của module, cộng phần của game
  Nhóm sống trong màn   không   luật chơi gom vào một GameSession
  Nhiều scene           không   một scene, màn hình là prefab
  Nhiều người làm       không   "Ai viết code: Claude viết, giải thích cho m"
Xem lại: đầu mốc 8, khi Daily và Events được nối vào.
```

AI chạy việc này ở hai lúc: khi lập kế hoạch cho game mới, và đầu mỗi mốc. Để nó không quên, thêm một dòng vào hai chỗ:

| Chỗ | Dòng cần có |
|---|---|
| `.claude/CLAUDE.md` hoặc `AGENTS.md` của mỗi game | Trước khi lập kế hoạch hoặc bắt đầu một mốc, đọc `Packages/com.vinhnq.minikit/AI.md` |
| Skill `icycups-plan` và `icycups-architecture` | Chấm lại bốn dấu hiệu; đủ hai thì đề xuất, chờ m quyết |

**Chỗ dễ lệch:** skill tạo bộ AI kit chung trên máy m đang khuyên dùng `Services` và `EventBus` cho game Unity mới. `AI.md` phải ghi rõ: game dùng MiniKit thì theo MiniKit, không tạo hai thứ đó.

### Sửa những gì

| Phần | Phải sửa không |
|---|---|
| Core, các module, Presenter | **Không.** Chúng nhận phụ thuộc qua constructor, VContainer cũng làm y vậy |
| `GameRoot` | Thay bằng một `LifetimeScope` |
| `Kit.Create` | Thay bằng các dòng đăng ký |
| `Kit.Tick` | Thay bằng một entry point `ITickable`, vẫn gọi đúng thứ tự cũ |
| Màn hình có hàm `Init(...)` | Thêm `[Inject]` lên trên hàm |

```csharp
public sealed class GameScope : LifetimeScope
{
    [SerializeField] private HomeScreen _home;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<SystemClock>(Lifetime.Singleton).As<IClock>();
        builder.Register<FileSaveStore>(Lifetime.Singleton).As<ISaveStore>();
        builder.Register<UnityJsonCodec>(Lifetime.Singleton).As<ISaveCodec>();
        builder.Register<SaveService>(Lifetime.Singleton).As<ISave>();
        builder.RegisterComponent(_home);
        builder.RegisterEntryPoint<KitLoop>();   // ITickable
    }
}
```

`Lifetime.Singleton` ở đây nghĩa là container giữ một bản, không phải pattern Singleton: vẫn không có `Instance` để gọi từ khắp nơi.

### Các bước

1. Thêm gói VContainer, giữ kèm giấy phép MIT. Kiểm tra lại API theo đúng bản cài, vì đoạn mẫu trên viết theo hiểu biết hiện tại và chưa biên dịch.
2. Chuyển các dịch vụ của khung trước, chạy hết test.
3. Chuyển phần của game, xóa `GameRoot`.
4. Thêm một scope con cho màn chơi, để thoát màn là mọi thứ tự dọn.

## 11. Ảnh hưởng tới kế hoạch hiện có

Đã sửa ngày 31/12/2026:

| Chỗ | Đổi |
|---|---|
| `ke-hoach-trien-khai.md` mục 3 | Thêm MiniKit dưới các khối của game |
| `DaBao.Services` | Bỏ khối này. `IClock`, `ISaveStore`, `IRewardGate` vào nền, `IStore` vào module Offers, `SkipAdGate` thành `SkipGate`. `IGameLog` sang khối Meta của game |
| `DaBao.Meta` | Xu, mạng, túi đồ, tiến trình dùng của module. Chỉ còn luật riêng: thưởng theo độ khó, đơn hàng, đối thủ |
| `DaBao.Core` | Không đổi, vẫn không tham chiếu gì, kể cả MiniKit |
| `.claude/rules/architecture.md` | Thêm các assembly của khung và luật "chỉ `GameRoot` cầm `Kit`" |
| `.claude/CLAUDE.md`, skill `icycups-plan`, `icycups-architecture` | Thêm dòng trỏ tới `AI.md`, như mục 10 |

Không event bus, không service locator: giữ nguyên. Không DI container: vẫn là mặc định, nhưng AI được đề xuất khi đủ hai dấu hiệu.

## 12. Rủi ro

| Rủi ro | Cách xử |
|---|---|
| Làm khung mãi mà game không xong | Chỉ làm phần mốc hiện tại cần |
| Khung phình ra vì "sau này chắc cần" | Chỉ thêm module khi có một game thật dùng nó ngay |
| Module mới có một game dùng nên còn dính ý riêng của Icy Cups | Bước K8 thử ở project trống; game thứ hai dùng rồi mới coi là ổn định |
| File lưu mất khi đăng bản mới | Bản chơi được đặt ở GitHub Pages, địa chỉ cố định; thử ngay ở K2. Itch chỉ để trình bày |
| Tween tự viết có lỗi lạ | Giữ nhỏ, có test; quá sức thì chuyển sang thư viện |
| Module Ads không có game thật dùng, dễ thiết kế sai | Bước K10 chạy quảng cáo thử trên máy thật. Trước đó không nói là đã làm quảng cáo |
| K10 cần tài khoản LevelPlay và thêm SDK vào project | M tự tạo tài khoản; t hỏi trước khi thêm gói |
| Android chưa thử được | Máy chưa cài gói Android. Rung và nút Back chờ tới khi cài |

## 13. Đã chốt khi duyệt

M duyệt bản này mà không có ý khác, nên theo các đề xuất sau. Đổi tên lúc chưa có code thì vẫn dễ.

| Việc | Theo |
|---|---|
| Tên khung | MiniKit, gói `com.vinhnq.minikit` |
| Tên khối code của game còn là `DaBao.*`, trong khi game tên Icy Cups | Đổi thành `IcyCups.*` trước khi tạo file code đầu tiên |
| Đổi bảng chữ từ JSON sang CSV | Đổi, làm ở bước K1 |
