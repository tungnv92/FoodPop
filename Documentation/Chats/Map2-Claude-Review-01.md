# Claude — phản biện kế hoạch map2, vòng1

Nguồn:Claude Code CLI, kết quảsuccess,22lượt,229113ms. Đây là bản phản biện chỉ đọc;Claude xác nhận chưa chạy test trong lượt này. Nội dung dưới đây giữ nguyên phần result.

# Review chung: kế hoạch map2 (Level 36–60) và bot playtest giống người

Đây là bản review chỉ đọc. Tôi không sửa file nào, không chạy lệnh và không chạy test. Mọi nhận định dưới đây đến từ việc đọc AGENTS.md, Level32/33/34.md, `output/Level35/web-only/verification.json`, `tmp/design-level35-web.cjs`, `play-engine.js` và `core.js`.

---

## 0. Phát hiện quan trọng nhất từ Level35

1. **Bot hiện tại gần như không có độ ngẫu nhiên.** 30/30 lượt đều thắng. Thời gian chỉ dao động 236.8–238.7s, `peak` luôn bằng 10, và `shipperMin` chỉ có hai giá trị (34.9 và 38.6/38.8). Vì vậy 30 seed thực chất chỉ là vài đường chơi khác nhau, không phải 30 mẫu độc lập.
2. **Tỷ lệ thắng của Level35 không có giá trị kiểm chứng.** Script thử bố cục cho đến khi chính bot đó thắng 30/30 trên chính 30 seed đó (`design-level35-web.cjs:11-16`). Đây là tỷ lệ trên dữ liệu đã dùng để chọn bố cục.
3. **Shipper chưa tạo áp lực.** Thời gian còn lại ít nhất là 34.9 trên 45s, tức bot chỉ dùng khoảng 6–10s.
4. **Level35 có thể đang lệch mục tiêu Hard.** Level35 là bội số của 5 và script đặt `difficultyMode:1`. Nếu 1 nghĩa là Hard thì kết quả 30/30 trái với mục tiêu 30–40%. Cần xác nhận ý nghĩa của giá trị này.
5. **Bot không biết đào.** Bot chỉ lấy đĩa có `foodType` mà khách đang ngồi cần và nhận được ngay (`sim.target`). Nó không bao giờ lấy đĩa thừa để mở đường. Hệ quả là bố cục bị chọn theo kiểu "không bao giờ cần đào", và màn nào bắt buộc đào thì bot sẽ đứng yên cho đến khi chạm giới hạn 5000 tick.
6. **Bot bỏ qua phần thứ hai của đĩa đôi và các đĩa đi kèm trong nhóm nối.** Nó chỉ kiểm tra `d.foodType`, trong khi `pickPlan` lấy toàn bộ `portions(members)`, gồm cả `secondFoodType` và mọi thành viên của nhóm. Với đĩa đôi hoặc nhóm nối, bot có thể đưa đồ thừa lên băng một cách vô tình, không phải do một mô hình lỗi có chủ đích.

---

## 1. Lộ trình 36–60: đề xuất theo block và các điểm tăng độ khó

Nguyên tắc đề xuất:
- Hard không bao giờ giới thiệu cơ chế mới. Hard chỉ kết hợp các cơ chế đã biết cộng thêm shipper.
- Màn ngay sau một màn Hard là màn nghỉ.
- Số vị lẩu mỗi màn là 3–5. Chỉ 58 và 60 dùng đủ 6 vị.
- Số khách tăng theo diện tích board, khoảng 12–16.
- Mỗi khách: 1 nồi (1 nước lẩu + 2–5 topping) và tối đa 1 ly.

Ký hiệu vị lẩu: Mala=M, Cà chua=T, Nấm=Mu, Xương=B, Thái=TY, Gà=C.

| Màn | Board (hàng×cột, số ô) | Mode | Cơ chế | Khách | Vị lẩu |
|---|---|---|---|---|---|
| 36 | 15×4 (60) | Normal | **Giới thiệu đĩa đôi:** 2–3 ngang + 1–2 dọc ở hàng 1–4, cả hai phần đều có khách đang ngồi cần. Không nối, gần như không hidden | 12–13 | B/T/Mu/TY (quen thuộc) |
| 37 | 20×3 (60) | Normal | Không cơ chế (màn nghỉ, cột dài) | 13 | M/T/B |
| 38 | 16×4 (64) | Normal | **Giới thiệu nước lẩu Gà**, chỉ có hidden nhẹ (≤6). Không che lần xuất hiện đầu của nước lẩu Gà | 13 | C/B/Mu |
| 39 | 18×4 (72) | Normal | Chỉ nối (8–10 cặp, đa số 2 phần) | 14 | C/TY/T/M |
| **40** | 12×5 (60) | **Hard** | Đôi + nối + hidden + 1 shipper | 14 | M/T/B/C/TY |
| 41 | 15×4 (60) | Normal | Không cơ chế | 12 | Mu/B/T |
| 42 | 15×4 (60) | Normal | Chỉ đĩa đôi, nhiều hơn, có đĩa dọc ở giữa board | 13 | C/M/TY |
| 43 | 18×4 (72) | Normal | Chỉ hidden (~25–30%) | 14 | T/Mu/B/C |
| 44 | 20×4 (80) | Normal | Nối + hidden | 15 | M/TY/B/Mu |
| **45** | 15×5 (75) | **Hard** | Đôi + nối, shipper đặt sâu trong hàng chờ | 15 | 5 vị (bỏ Mu) |
| 46 | 15×4 (60) | Normal | Gần như không cơ chế, vài hidden | 12 | C/T/B |
| 47 | 16×4 (64) | Normal | Chỉ nối, **giới thiệu nối 3 đĩa** (engine hỗ trợ 2–3 thành viên), tối đa 2 nhóm 3 đĩa | 13 | M/Mu/TY |
| 48 | 15×4 (60) | Normal | Đôi + hidden | 13 | C/B/T/M |
| 49 | 16×4 (64) | Normal | Trộn nhẹ cả ba cơ chế | 14 | TY/Mu/C/B |
| **50** | 14×5 (70) | **Hard** | Nối 3 đĩa + đôi + hidden + shipper | 15–16 | 5 vị (bỏ T) |
| 51 | 16×4 (64) | Normal | Không cơ chế | 13 | M/C/Mu |
| 52 | 18×3 (54) | Normal | Chỉ hidden (cột hẹp, sâu) | 12–13 | B/T/TY |
| 53 | 16×4 (64) | Normal | Đôi + nối | 14 | C/M/B/Mu |
| 54 | 20×3 (60) | Normal | Chỉ nối (cột dài) | 14 | T/TY/C |
| **55** | 14×5 (70) | **Hard** | Hidden + nối + shipper (cân nhắc 2 shipper cách xa nhau) | 15–16 | 5 vị (bỏ B) |
| 56 | 22×3 (66) | Normal | Chỉ đĩa đôi, chủ yếu dọc | 14 | M/Mu/C |
| 57 | 20×4 (80) | Normal | Hidden + đôi | 15 | T/B/TY/C |
| 58 | 20×5 (100) | Normal | Nối + hidden | 16 | đủ 6 vị |
| 59 | 30×3 (90) | Normal | Hidden nhẹ. Màn dài nên dễ cần đào: phải kiểm tra có bị đứng yên không | 16 | M/T/Mu/C |
| **60** | 20×5 (100) | **Hard** | Tổng hợp mọi cơ chế + shipper | 16 | đủ 6 vị |

**Ghép topping với nước lẩu:** chọn từ các công thức có sẵn trong catalog (`Core.matchingRecipe` / `finalFood`), ưu tiên công thức đã có prefab. Không gán prefab sai công thức. Level32–34 đã ghi nhận giới hạn này.

**Cách tạo áp lực cho Hard, đúng giới hạn 1 nồi + 1 ly và tối đa 5 topping:**
- Áp lực đến từ độ sâu của nguyên liệu chứ không từ số lượng: nước lẩu của shipper nằm dưới hidden hoặc trong nhóm nối.
- Shipper có 6–8 phần.
- `timeServe` khoảng 30–40s, cần đo lại sau khi có bot mới.
- Ghế riêng của shipper làm giảm thông lượng: lane bên kia phải trống thì shipper mới vào ngồi.

**Lưu ý về đĩa đôi ngang:** trong `settle()`, đĩa ngang chỉ dâng lên khi cả hai ô phía trên đều trống. Vì vậy nó có thể "bắc cầu" và chặn dòng dâng của một cột. Ở màn 36, chỉ đặt đĩa ngang tại chỗ hai cột rút đều nhau.

---

## 2. Chính sách bot giống người

Toàn bộ đặt trong script ở `tmp/`, engine giữ nguyên.

### Những gì bot được thấy

Thêm hàm `observe(sim)` trong script, chỉ trả về:
- Các đĩa không hidden: loại, số phần, `secondFoodType`, nhóm nối, vị trí. Người chơi cũng nhìn thấy những đĩa này.
- Khách đang ngồi và các món còn thiếu.
- Nội dung băng chuyền, số slot trống, đồng hồ shipper.
- **Không có:** `foodType` của đĩa hidden, khách tương lai, RNG hay trạng thái nội bộ của engine.

### Cách ra quyết định (một policy, dùng chung cho mọi màn)

1. **Thời gian phản ứng:** lấy mẫu log-normal theo game-time ×1 trước mỗi quyết định, tăng thêm theo số lựa chọn hợp lệ.
2. **Điểm của mỗi nhóm hợp lệ, tính theo toàn bộ phần của nhóm:**
   - (+) số phần nhận được ngay;
   - (+) số phần khách đang ngồi cần nhưng chưa có nền;
   - (−) số phần thừa;
   - (+) giá trị mở đường: số loại đang cần hiện ở hàng 1–2 sẽ lộ lên đầu cột;
   - (−) rủi ro sức chứa nếu số slot trống còn lại sau khi lấy nhỏ hơn mức dự trữ;
   - (+) độ khẩn cấp của shipper.
3. **Chọn theo softmax với nhiệt độ τ.** Thêm các loại lỗi:
   - ε: chọn ngẫu nhiên một đĩa hợp lệ;
   - "nhìn hẹp": chỉ xét lane cũ hơn;
   - "đọc sót": bỏ qua phần thứ hai hoặc đĩa đi kèm với xác suất nhỏ.
4. **Hồ sơ người chơi cố định**, phân tầng đúng 50/35/15 trên 100 seed, ví dụ:

| Hồ sơ | Tỷ lệ | Phản ứng (trung vị) | τ | ε | Đọc sót | Nhìn trước |
|---|---|---|---|---|---|---|
| Casual | 50% | 1.4s | cao | 0.08 | 0.15 | không |
| Average | 35% | 0.9s | trung bình | 0.04 | 0.05 | 1 nước mở đường |
| Skilled | 15% | 0.6s | thấp | 0.01 | 0 | có kiểm tra sức chứa |

5. **Không booster, không hồi sinh** cho chỉ số chính. Báo riêng chỉ số phụ "có 1 lần hồi sinh".
6. **Giới hạn thời gian** khoảng 900s game-time. Trường hợp đứng yên báo riêng là softlock hoặc lỗi thiết kế, không tính là thua.
7. **Đóng băng phiên bản:** ghi hash của script và bộ tham số trước khi thiết kế màn 36. Không đổi tham số theo từng màn. Nếu phải sửa bot giữa chừng thì chạy lại toàn bộ các màn đã làm.

### Rủi ro và giới hạn

- Tham số là giả định, chưa khớp với dữ liệu người thật. **Tỷ lệ của bot không phải winrate người chơi** và phải gọi là "winrate mô hình bot vX".
- Khách thường không có đồng hồ, nên Normal chỉ thua do sức chứa. Tỷ lệ thắng Normal vì thế gần như hoàn toàn do ε và cách xử lý đồ thừa quyết định, và rất nhạy với tham số.
- Không mô phỏng: học qua nhiều lần chơi, booster, đọc sai UI, áp lực tâm lý, tốc độ ×4.
- Engine web dâng thẳng lên (`settle`), còn Unity theo AGENTS.md dùng đường dồn chéo của FindPathConfig. **Kết quả web không chuyển trực tiếp sang Unity được.**

---

## 3. Quy trình hiệu chỉnh, tránh chọn lọc kết quả

1. **Hai tập seed tách biệt, cố định trước khi làm:**
   - Tập fit F, ví dụ seed 1000–1049, dùng trong vòng tìm bố cục.
   - Tập final E gồm 100 seed, ví dụ 5000–5099, không bao giờ dùng trong vòng tìm.
2. **Điều kiện nhận bố cục, xét trên F:**
   - Normal: ≥95% trên F, có biên trừ cho việc tỷ lệ thường giảm khi chuyển sang E.
   - Hard: khoảng 33–38% trên F.
3. **Chạy E đúng một lần cho mỗi bố cục ứng viên.** Ghi lại mọi lần chạy E. Nếu E trượt, ghi rõ, sửa thiết kế, rồi dùng khối seed final kế tiếp (E2) chưa từng dùng và công khai số khối đã tiêu. Không chạy lại E cho đến khi đẹp.
4. **Báo cáo trên E:**
   - số thắng/100 kèm khoảng tin cậy Wilson 95%;
   - nguyên nhân thua: sức chứa / shipper timeout / đứng yên;
   - tỷ lệ theo từng hồ sơ;
   - số đường chơi phân biệt, để phát hiện kiểu suy biến như Level35;
   - trung vị thời gian và `peak`.
5. **Những giới hạn thống kê phải nói rõ:**
   - Với n=100, kết quả 35% có khoảng tin cậy xấp xỉ 26–45%. Cửa sổ 30–40 hẹp hơn nhiễu lấy mẫu, nên không thể bảo đảm.
   - Kết quả 91/100 có cận dưới khoảng 84%. ">90" chỉ là ước lượng điểm.
   - "Không bao giờ dưới 20" chỉ khẳng định được cho mô hình bot trên tập seed đã chạy.

---

## 4. Vấn đề có thể có trong engine và khuyến nghị trong phạm vi

| # | Vấn đề | Vị trí | Khuyến nghị |
|---|---|---|---|
| 1 | Bot bỏ qua phần thứ hai của đĩa đôi và đĩa đi kèm trong nhóm nối | `design-level35-web.cjs:10` | Tính điểm trên `sim.portions(sim.members(d))` |
| 2 | Bot không đào, gây đứng yên | như trên | Thêm hành động mở đường vào policy |
| 3 | Validate nối không kiểm tra hai ô kề nhau, cũng không kiểm tra tổng phần của nhóm ≤ `slotCount`+1 (=11). Một nhóm nối có đĩa đôi vượt mức này sẽ không bao giờ lấy được. | `core.js:51`, `pickPlan` dòng 47 | Script thiết kế tự assert. Chỉ sửa `core.js` nếu được yêu cầu |
| 4 | PreWin bật khi số phần còn trên board ≤ số slot trống, làm `update` nhân dt, khiến đồng hồ shipper cũng chạy nhanh hơn. Shipper ở cuối màn có thể bị trừ thời gian bất thường. | dòng 98, 131 | Cần đối chiếu với Unity. Tạm thời đừng đặt shipper ở cuối màn |
| 5 | Ghế riêng cho shipper: shipper phải chờ lane kia trống. Nếu khách trước còn chậm, cả hệ thống ngồi chờ. Đồng hồ chỉ bắt đầu khi đã ngồi. | `fillLane` dòng 20 | Đây là nguồn áp lực về thông lượng hợp lệ. Đo `shipperMin` trên E |
| 6 | `reviveTimeout` chỉ cộng 30s cho khách có `timeLeft===0`. `updateServeTimers` dừng ở shipper hết giờ đầu tiên. | dòng 110, 137 | Ổn. Chỉ số chính vẫn từ chối hồi sinh |
| 7 | Phát hiện thua do sức chứa cần đồng thời băng có đồ và không đĩa nào hợp lệ. Bot giữ đồ thừa nhưng còn slot sẽ đứng yên chứ không thua. | dòng 131 | Phân loại đứng yên riêng (mục 2.6) |
| 8 | Đĩa đôi ngang làm cầu, chặn dòng dâng của cột | `settle` dòng 38 | Kiểm tra vị trí đặt ở màn 36 và 42 |
| 9 | Hiệu năng: `at()`/`exposed()` là O(n²) mỗi tick. Chạy 2000 lần thử × 100 seed × 25 màn sẽ nặng. | toàn bộ | Dừng sớm khi tỷ lệ trên F đã vượt ra ngoài ngưỡng |
| 10 | Bot quyết định mỗi tick 0.1s, engine bước 0.025s, nên thời gian phản ứng bị lượng tử hóa | script | Thời gian phản ứng nên tính bằng giây game và hàng đợi sự kiện |

**Phạm vi:** chỉ sửa dữ liệu web và script trong `tmp/`. Output đặt ở `output/LevelNN/web-only/`. Mỗi màn có tài liệu `Documentation/Design/Hotpot/LevelNN.md` theo mẫu 32–34, ghi rõ đã kiểm chứng gì và chưa kiểm chứng gì. Không tạo asset Unity và không sửa catalog mẫu. Nếu sửa `play-engine.js` hoặc `core.js` thì phải theo luật comment EN/VI.

---

## 5. Những cam kết không thể hoặc chưa hỗ trợ được

- **Không thể** bảo đảm winrate người thật >90% (Normal), 30–40% hoặc ≥20% (Hard). Chỉ báo được tỷ lệ của mô hình bot, kèm khoảng tin cậy. Muốn biết winrate người thật cần telemetry hoặc playtest người, mà hiện chưa có.
- **Không thể** giữ Hard trong khoảng 30–40% một cách chắc chắn với 100 lượt, vì nhiễu lấy mẫu khoảng ±9 điểm phần trăm.
- **Chưa có** đối chiếu giữa web và Unity: cách dồn board khác nhau, chưa chạy Unity Play Mode.
- **Tôi không chạy** script hay test nào. Mọi nhận định trên dựa vào việc đọc mã.
- Kết quả 30/30 của Level35 và các màn trước không được tính là bằng chứng độ khó. Nên đo lại Level35 bằng bot mới trên tập E trước khi lấy làm mốc cho map2.

**Câu hỏi cần chủ dự án xác nhận:**
1. `difficultyMode:1` có nghĩa là Hard không?
2. UI game có hiển thị khách sắp tới không? Nếu có thì bot được phép nhìn thấy.
3. Chỉ số chính là "không hồi sinh" phải không?
