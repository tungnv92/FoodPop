# Level Studio Web

Source `Web/LevelStudio` (frontend `public/studio/`; `dist/` là đầu ra build, không sửa tay; API dùng Sites authentication và D1 `DB`; hosting identity ở `.openai/hosting.json`). Production: https://foodpop-level-studio.nguyentung92bg.chatgpt.site/studio/ (Sites v33). Site chỉ cho tài khoản được cấp quyền.

## Chỉnh level và đồng bộ
1. Nhập `.asset` Unity (text) hoặc mở level từ server; khi mở trang tự đồng bộ các level server theo tên (bản nháp bị thay được sao lưu trước).
2. Tab **Board & nguyên liệu**: chỉnh ô, cọ tô, đĩa đôi, ẩn, băng, link, đối chiếu nguyên liệu. Tab **Order khách**: hàng khách chung, loại khách, `timeServe` (Boss/Shipper, mặc định 30, phải > 0), nhóm nguyên liệu (mục đầu là đế).
3. Mỗi tên level (trim + NFC) là một chuỗi phiên bản. **Lưu** ghi server + lịch sử theo tài khoản; **Level dùng chung** hiện bản mới nhất; **Đồng bộ** thay bản local bằng bản server; **Lịch sử** khôi phục phiên bản. Bản nháp tự giữ trên máy.
4. **Xuất `.asset`** rồi thay dữ liệu trong `Assets/HotPot/Config/Resources/Levels/` (giữ `.meta`/GUID, đặt `levelNumber` khớp tên; đặt `difficultyMode` trong Level Editor vì web chưa có field này). Web không ghi trực tiếp vào project.

## Chơi thử
JavaScript/Canvas riêng (không phải Unity WebGL), không sửa level đang chỉnh. Nút setting cạnh pause chỉnh tốc độ băng và thời gian action đầu bếp (0 = theo animation). Nút booster miễn phí; không mô phỏng Coin/Ads/tài khoản. `PlayDemo.open` chặn lỗi cấu trúc từ `Core.analyze` (ví dụ nhóm chưa chọn nguyên liệu) hoặc hàng khách rỗng.

## <a id="đồng-bộ-với-unity"></a>Đồng bộ với Unity
Web mô phỏng lại runtime Unity bằng JavaScript (không chạy C#). `scripts/sync-unity-runtime.cjs` tạo `catalog.unity` từ export local (dấu vân tay 95 script) — là **snapshot lúc build**, đổi runtime Unity thì phải sync và build lại.
- **Board:** dồn theo footprint, cổng hai cột cho đĩa ngang, hidden đầu màn mở ngay; lấy trọn nhóm nối, kiểm tra băng/nắp và sức chứa chung (`DishPickPlan`).
- **Băng/đầu bếp:** 10 slot, spline 512 mẫu, 14,918 s/vòng, 25 action Spine (`public/studio/spine/chef-v4`), mix 0, Idle1 → Idle2 sau 1,5 s; giữ slot nguồn; nhận trực tiếp từ board; N = S + 1 đi thẳng tới order.
- **Khách:** một hàng/hai chỗ, đế trước, một incoming/món, chờ đáp 0,3 s, phục vụ từ mọi vị trí băng. Shipper ngồi riêng khi `OnlyServeOneShipper=true`, chờ các ghế khác trống trước khi vào. Shipper hết giờ → hồi sinh +30 s (miễn phí trong demo), giữ nguyên nguyên liệu. Boss giữ hành vi legacy `failOnTimeout=false`.
- **Kẹt băng** → hồi sinh bằng Clean, từ chối → thua. Pre-win, chơi lại Hard lần 2 dùng `_Easy`, nút màn tiếp.
- **Booster:** Pickup, Clean, Shuffle, AutoComplete và túi theo luật local.
- **Resource:** 169 PNG, 13 âm thanh, 102 prefab món nhiều lớp. Shader, ParticleSystem, animation prefab không chạy nguyên bản; hình học đường bay chỉ mô phỏng.

## Chạy và kiểm tra
- Local: `npm run dev -- --hostname 127.0.0.1 --port 4173` trong `Web/LevelStudio`, áp migration D1 local trước khi thử API (đăng nhập dev chỉ có ở loopback). Server tĩnh chỉ phục vụ `public/`, không có `/api/shared`; `ERR_CONNECTION_REFUSED` nghĩa là chưa có server ở cổng đó.
- `node verify.cjs` (xuất/nhập asset, enum, board), `verify-play.cjs` (lấy đĩa, dồn, link, băng, phục vụ), `verify-ingredient-orders.cjs` (nhóm nguyên liệu, loại khách, `timeServe`), `verify-runtime-sync.cjs`, `verify-unity-parity.cjs` (528 trường hợp sức chứa lấy từ Unity), `verify-shared.mjs` (API, cần server + DB local), `node node_modules/typescript/bin/tsc --noEmit`.

## Trạng thái level
| Level | Trạng thái |
| --- | --- |
| 01–25 | Đã nhập về Unity. Level 16 = Web **v15** (10 ô ẩn, 3 nhóm nối; hàng khách không đổi). Level 17 cân bằng lại (Web v10). `LevelConfig_15/20/25_Easy` đã nhập. 165 nhóm order chưa có prefab món khớp (`dish: {fileID: 0}`) |
| 29 | Web **v12** (board 4×20 đầy, mức dễ). **Chưa đồng bộ về Unity** |
| 30 Hard | Web **v20** = Unity local (5×16, 14 khách/35 món/115 phần, 14 nhóm nối) |
| 30 Easy | Web **v5** = Unity local (giữ 76/80 vị trí của Hard; 14 khách/30 món/105 phần, 24 hidden, 9 nhóm nối) |

Kết quả mô phỏng bot đánh giá độ khó và script nằm ở `output/level29`, `output/level30`, `output/level30-easy`.

**Kiểm chứng:** các script verify ở trên PASS sau lần sync gần nhất; production v25 đã mở Level 30 không lỗi JavaScript. Mô phỏng web không thay thế Play Mode Unity; chưa kiểm chứng tương đương từng frame.


## Đồng bộ art map 2 — 26/11/2026

- Đã đưa 26 nguyên liệu Map2_ (ID28–53), 52 tài nguyên sprite và 18 prefab món/đồ uống vào catalog cùng images/ingredient-N.png, prepared-N.png và unity/sprites. Nước ép có/không đá dùng hình cuối riêng; công thức có đá vẫn đủ trái cây + Map2_Ice, không vẽ trùng renderer.
- Palette cọ tô, dropdown board và chọn nguyên liệu order lọc theo map: level1–30 map1; từ31 map2. Tên asset LevelConfig_N được ưu tiên để bản sao có levelNumber cũ không chọn nhầm map. Chuyển map xóa cọ khác map; tạo level mới dùng số sau màn lớn nhất.
- Catalog có mẫu31/32. Khi mở web, chỉ bổ sung mẫu còn thiếu vào workspace local, không thay bản nháp hiện có hoặc tự ghi bản mới lên server.
- Xuất/nhập Unity giữ fileID prefab dài dưới dạng chuỗi trong JS, xuất scalar số không dấu nháy trong YAML. Khi chọn công thức Map2, gán đúng GUID/fileID prefab đã xuất từ Unity.
- Mô phỏng hỗ trợ skipPreparation của Map2_Ice; đầu bếp dùng mapping Map2 xuất từ scene hiện tại. Đây là cập nhật art/mapping, không tuyên bố toàn bộ runtime web đã đồng bộ với mọi thay đổi gameplay mới trong Unity.
- Nguồn metadata: Web/LevelStudio/scripts/data/map2-export.json; đồng bộ ảnh/catalog bằng node scripts/sync-map2.cjs <gốc Unity>. Không sửa dist bằng tay.
- Đã chạy PASS verify.cjs, verify-map2.cjs, verify-ingredient-orders.cjs, verify-play.cjs, TypeScript --noEmit và build production. verify-map2 gồm mô phỏng thắng31/32 và kiểm tra ID prefab chính xác. Browser local xác nhận palette level31 chỉ gồm ID28–53, không ảnh thiếu. Preview tĩnh không kiểm tra API đăng nhập/lưu server; không sửa DB hoặc quyền truy cập.

Đã publish thành công Sites v27, commit nguồn 2360f6f06179618afdef4bd60f87b4c285921caf. Bản source tương ứng đã đồng bộ về Web/LevelStudio; chưa kiểm tra lại giao diện production sau publish (đã QA browser local).

## Lọc thư viện level theo map — 26/11/2026

Select Map1 Sushi (1–30) / Map2 HotPot (31+) nằm trên ô tìm level; danh sách áp dụng đồng thời map và từ khóa. Mặc định theo level đang mở, nhớ lựa chọn trong nháp local khi tải lại trang. Đổi map chỉ ẩn dòng sidebar, không đổi nội dung level đang chỉnh. Browser local đã kiểm tra cả hai map, tìm32 chỉ hiện level32 trong map2 và nhớ lựa chọn sau reload. verify.cjs, verify-map2.cjs và build production đều PASS.

Bộ lọc map đã publish thành công Sites v28, commit b6504f35310b2874dd66b7590eb1eb55c4566874. Kiểm tra giao diện thực hiện trên preview local; chưa kiểm tra lại production sau publish.

## Level31 Normal — 27/11/2026

Đồng bộ kịch bản [Level31](../Design/Hotpot/Level31.md):10 khách,16 món,44 phần,board3×8;3 vị xương/cà chua/Thái. Catalog có27 prefab map2 với9 công thức nồi mới. verify-level31.cjs kiểm tra cấu trúc và30 lượt mô phỏng có xét nhu cầu khách đều hoàn thành; đây không phải winrate người chơi. Đã kiểm tra tham chiếu và render trong Unity Edit Mode, chưa Play Mode toàn màn. Đã publish Sites v29 (commit a9bfb729094988fdb1c48839e0e939e600986339) và lưu LevelConfig_31 dùng chung v1. Browser production sau reload xác nhận đồng bộ 35 level từ server, chỉ một LevelConfig_31 trong map2, 10 khách/16 món/44 phần/24 đĩa, board3×8 và cân bằng chính xác; không lỗi cấu trúc.

## Level31 bản web v2 — 27/11/2026

Theo yêu cầu chỉ sửa web, dữ liệu dùng chung LevelConfig_31 v2 đổi thành 3 hàng ×10 cột: 30 đĩa (16 đĩa ×1, 14 đĩa ×2), không còn đĩa ×3. Giữ nguyên 10 khách,16 món,44 phần và các công thức. Asset Unity và mẫu catalog Sites v29 giữ board3×8; dữ liệu server được ưu tiên sau đồng bộ. Không cần thay mã ứng dụng hoặc deploy lại. Đã kiểm tra cân bằng từng type,30/30 mô phỏng theo nhu cầu hoàn thành; reload production xác nhận Level31 duy nhất10×3,30 đĩa/44 phần. Chi tiết tại [Level31](../Design/Hotpot/Level31.md).

### Đính chính Level31 — bản dùng chung v3

Board chính xác là10 hàng ×3 cột, thay cho3 hàng ×10 cột ở v2. Đã lưu v3 và reload production xác nhận một Level31,30 đĩa/44 phần. Giữ10 khách/16 món;16 đĩa ×1,14 đĩa ×2. 30/30 mô phỏng theo nhu cầu hoàn thành. Chỉ thay dữ liệu web; game và catalog mẫu giữ3×8.

## Sửa dừng vòng chơi ở khách 5–6 — 27/11/2026

Nguyên nhân: catalog map2 gọi Boil_Shrimp nhưng Spine chef-v3 trên web thiếu animation này; drawChef gọi setAnimation sẽ ném lỗi, làm requestAnimationFrame không được lên lịch tiếp. Cũng thiếu Grill_chicken_breast và Slice_CrabStick. Đồng bộ trọn Chef.json, Chef.atlas.txt và Chef.png từ Assets/Spines/Chef sang public/studio/spine/chef-v4, đổi loader sang thư mục mới tránh cache trộn tài nguyên. Không thêm fallback che lỗi và không sửa dữ liệu Level31 v3 hoặc Unity. Đã chạy verify-chef-current: tái hiện thiếu animation ở bộ cũ, đọc atlas/skeleton bằng runtime Spine của web, chạy đủ16 animation catalog (100 frame mỗi animation), kiểm tra kích thước atlas/ảnh. verify-runtime-sync PASS264 trường hợp sức chứa, verify-map2 và verify roundtrip PASS; build production thành công. Source commit3cda9e0ed1e8e89d1e77289c9ba09135014d28b3, Sites v30. Kiểm tra mô phỏng thuần không bao gồm vẽ Spine; từ nay cần chạy thêm verify-chef-current và verify-runtime-sync khi đổi catalog/Spine.

Publish Sites v30 thành công. Browser production: mở lại Level31 v3, lấy các đĩa cột3 đến tôm, chạy ×4; thời gian tiếp tục từ62s đến83s sau khi lấy tôm, console không có lỗi. Đây là kiểm tra nhánh animation tôm, không phải chơi hết10 khách bằng tay.

## Level32 bản web —27/11/2026

Đã lưu LevelConfig_32 dùng chung v1:Normal,12 khách,25 món (17 nồi+8 ly),64 phần,board3 cột ×15 hàng,45 đĩa (26×1,19×2),4 hidden tại C1H6/C3H8/C2H11/C3H13. Thêm lẩu nấm ở khách3,6,9,11. Cân bằng từng type và30/30 mô phỏng theo nhu cầu hoàn thành; reload production xác nhận dữ liệu server và mở chơi thử có4 hidden, không lỗi console. Chỉ sửa DB; không thay Unity/catalog hoặc deploy ứng dụng. Công thức nấm mới chưa có prefab món cuối; order nguyên liệu vẫn chạy theo tính năng hiện có. Chi tiết [Level32](../Design/Hotpot/Level32.md).

Level32 dùng chung v2: thêm hidden sớm C2H2 (bò ×2),C3H4 (cam ×1), tổng6 hidden. Reload production xác nhận6 tọa độ, không đổi order/board/tổng phần. Mô phỏng lại30/30 hoàn thành. Chi tiết Level32.md.

Level32 dùng chung v3: thêm hidden C3H5/C1H7/C1H9/C2H14, tổng10 hidden. Reload production xác nhận10 ô đúng vị trí,12 khách/25 món/64 phần/45 đĩa. Mô phỏng lại30/30 hoàn thành theo nhu cầu khách; chưa đo winrate người chơi. Chỉ sửa dữ liệu web.

Chơi trực tiếp Level32 v3 trên production27/11/2026:45 lượt lấy đĩa, đủ12 khách/25 món/64 phần,10 hidden; không booster/hồi sinh, tốc độ ×4. UI xác nhận ‘✓ Hoàn thành level!’, board/băng/túi trống và không có lỗi console được ghi nhận. Một lượt thắng UI bổ sung cho30 mô phỏng; không dùng để suy ra winrate.

## Level32 bản dùng chung v4 —27/11/2026

Sửa thiết kế thành14 khách, mỗi khách1 nồi và tối đa1 ly:25 món/66 phần/45 đĩa,board3×15,10 hidden. Topping2–4 loại, hai nồi4 topping ở cuối. Bỏ cấu hình12 khách gọi nhiều nồi cũ.30/30 mô phỏng hoàn thành; đã chơi trực tiếp production qua45 lượt, không booster/hồi sinh, UI xác nhận thắng đủ14 khách và không lỗi console được ghi nhận. Thời gian thực khoảng2m02s ở ×4; đồng hồ game cuối khoảng8m10–30s (UI không giữ giây cuối sau thắng). Chưa đo ×1 hoặc thời gian trung bình người chơi. Không sửa Unity/catalog. Xem [Level32](../Design/Hotpot/Level32.md).

## Level33 web dùng chung v1 —27/11/2026

Đã thiết kế và lưu LevelConfig_33:4 cột ×10 hàng,13 khách/22 món/60 phần,40 đĩa (20×1,20×2),6 cặp nối/12 đĩa và10 hidden. Mỗi khách1 nồi,tối đa1 ly. Áp lực thiết kế cao hơn Level32 nhờ nhiều nối, ba cặp4 phần.30/30 mô phỏng hoàn thành; đã chơi UI production pass13 khách/34 lượt,không booster/hồi sinh,không lỗi console cuối lượt. Khoảng1m58s thực ở ×4,không coi là thời gian trung bình người chơi. Chỉ dữ liệu DB,không deploy mã hoặc sửa Unity/catalog. Chi tiết [Level33](../Design/Hotpot/Level33.md).

## Level34 web dùng chung v2 —27/11/2026

Board4 cột ×15 hàng,14 khách/25 món/66 phần,60 đĩa (54×1,6×2),9 cặp nối và15 hidden. Mỗi khách1 nồi,tối đa1 ly;Normal dễ tiếp cận theo yêu cầu,giữ4 vị lẩu hiện tại. Bản v1 có17 khách đã được thay vì quá dài.30/30 mô phỏng hoàn thành;đã chơi trực tiếp UI production pass14 khách/51 lượt,không booster/hồi sinh,không lỗi console được ghi nhận. Lượt chơi có gián đoạn chờ tin nhắn nên không dùng thời gian để đánh giá độ khó. Chỉ dữ liệu DB,không sửa mã ứng dụng,Unity hoặc catalog. Chi tiết [Level34](../Design/Hotpot/Level34.md).

## Kiểm chứng Sites v31 và playtest map2

Đã chạy verify-shipper, verify-runtime-sync (264 ranh giới), verify-chef-current (16 action ×100 frame), verify-map2, roundtrip, TypeScript noEmit và production build: pass. Level35 bản dùng chung v1 đã chơi qua trực tiếp, không booster/hồi sinh; đoạn Shipper dùng tốc độ ×1. Bố cục hiệu chỉnh mới chưa thay bản dùng chung.

Level36–60 ở output/LevelNN/web-only và đã lưu kho level dùng chung. Báo cáo ở output/Map2Playtests/report.html; đã hoàn tất chạy Codex v4 và Claude1.0.1 trên bộ dữ liệu nạp cố định trước vòng chạy, rồi hiệu chỉnh và chạy lại riêng40. Không diễn giải tỷ lệ bot thành tỷ lệ thắng người thật.

## Hoàn thiện dữ liệu map2 và báo cáo

Đã lưu bộ31–60 dùng chung:31v4,35v2,36–60v1 (32–34 giữ phiên bản trước); xác nhận sau reload64 level tổng. Báo cáo public/studio/playtests/index.html có6000 lượt cuối,biểu đồWilson95%,nguyên nhân thua,khách chính/cặp khách,bộ lọc từng lượt và review. Hai mô hình đều đạt ngưỡng điểm ở30 màn;không phải winrate người thật. Tool nguồn scripts/playtests giữ nguyên mô hình đã chạy;chạy verify-final-map2.cjs để đối chiếu dữ liệu tại E:/FoodPop/output và build-map2-report.cjs để dựng lại báo cáo. Chưa đổi asset Unity.

Sites v32 xuất bản thành công27/11/2026: /studio/playtests/ và liên kết trong sidebar. Browser production xác nhận30/30,6000lượt,6review,lọc thua,cặp khách chuẩn hóa và không lỗi console. Có gói audit.zip/mã bot/manifest/CSV. So sánh hash áp dụng đầu vào local;không tuyên bố byte server đã đối chiếu.

## Điều chỉnh năm màn đầu map2 —30/11/2026

Người dùng thu hẹp đợt chỉnh về31–35.31v4 giữ mở đầu không nối/hidden/đĩa đôi.32v5 thêm1 đôi dọc+1 đôi ngang,10hidden,không nối.33v2 có4 nối cạnh+2 nối xa,1 đôi dọc+1 đôi ngang,10hidden.34v3 và35v3 mỗi màn6 nối cạnh+3 nối xa,1 đôi dọc+1 đôi ngang;hidden lần lượt15/17. Mọi nhóm trong phạm vi này đúng2 đĩa;36–60 giữ bản trước,nên các nhóm ba ở những màn đó chưa đổi.

Giữ nguyên thực đơn,kích thước board và tổng phần từng nguyên liệu.100lượt mỗi bot cho từng31–35:Codex/Claude=100/95,100/97,99/92,100/100,38/36. Không booster/hồi sinh;seed đã dùng hiệu chỉnh,không phải winrate người thật. verify-intro-mechanics kiểm tra giữ order/sizes/balance,hai hướng đĩa đôi,cặp gần/xa và lấy cặp xa không kéo theo đĩa ở giữa. Đã đối chiếu tái tạo hash của4bố cục từ script và baseline audit.

Đã lưu bốn bản mới qua UI,tải lại64level;kiểm tra Level33 có đúng1 đôi mỗi hướng và các đầu nối xa(1-based):C1H4–C4H4,C1H7–C3H7. Không lỗi console ghi nhận. Không tuyên bố đã chơi thủ công trọn lượt bản mới. Script và baseline audit:Web/LevelStudio/scripts/playtests/revise-map2-intro.cjs và data/intro-baseline-20261127. Báo cáo hiện phân biệt đôi dọc/ngang và số nối xa.

Đợt30/11 chỉ31–35:đã bổ sung review chéo vào báo cáo. Holdout một lần,seed chưa dùng khi chọnlayout:33=97/93,35=35/33,Codex/Claude100lượt mỗi bên.400lượt giữ riêng intro-holdout.json,không trộn6000lượtchính. Đĩa đôi đặt sau3hàngđầu để giới thiệu từ tốn. Kiểm tra cấu trúc được bổ sung exacthidden/link/farcounts và31byte-identical.

## Bản local tiếp theo30/11 — đang hiệu chỉnh, chưa xuất bản

Thông tin này thay thế mô tả bố cục mục30/11 ở trên đối với bản local. Từ32 có nồi hai nước lẩu:32có2,33có2,34có3;engine nhận đủ hai nước trước topping, vẫn tính một nồi.33/34 dùng nối xa khác cột, chênh2–3hàng.32–34 mỗi màn có một đĩa đôi dọc và một ngang. Người dùng yêu cầu giảm áp lực35:chỉ đĩa đơn,9 cặp nối gần,17hidden,không nối xa/đĩa đôi/nồi chiahai;giữshipper8,16khách/27món/80phần. Không sửa Unity hoặc36–60.

35 chưa đạt đồng thời mục tiêu trong kiểm tra bổ sung300lượt/bot (41,3%/28,7%),dù hai khối100lượt trước đạt40/35 và40/30. Đang chỉnh tiếp hidden với chính sách bot giữ nguyên. Không dùng6000lượt/báo cáo public trước để chứng minh bản local này. Chi tiết và trạng thái resume ở Documentation/Handoff/map2-levels-31-60.md;thiết kế35 ở Documentation/Design/Hotpot/Level35.md. Chưa lưu DB hoặc deploy các thay đổi mới này.

## Level35v4 đã lưu30/11 — thay thế checkpoint Hard35 đang hiệu chỉnh ở trên

Đã bỏ cả đĩa đôi dọc/ngang,50đĩa đơn,8nối gần,17hidden,không nối xa/nồi hai nước riêng35. Giữ16khách/27món/80phần vàshipper8/45s;đổi nồi13/14,giữnướcép. Core/bot policykhôngđổi trong lượt giảm cơ chế. Qua UI đã lưu LevelConfig_35v4 vàreload64level,50đĩagốc,8nhóm2đĩa,cân bằng/không lỗi cấu trúc. Hashlocal26b4226bebaa61a46a7732955f4e3ec7d978b8cdcde31bf11340b5285a818644;khôngclaimhashbyteserver.

Bản cuối tăng đánh giá lên400lượt/bot:Codex120/400=30%;Claude150/400=37,5%. Gồm100hiệu chỉnh(28/38) và300seedmới(92/112=30,67%/37,33%). Khôngphải400holdoutmù;khôngclaimmọikhối100đềuđạt;đây là thay đổi so tiêu chí100banđầu. Seed300mới1300000/1400000 khôngdùngsửa layout tiếp. Rawrecords vàmain/freshbreakdown ở Level35-single-plate-flow-final-validation.json;pooledrecords ở Level35-bot.json/Level35-claude-bot.json. Các failure trước giữ nguyên. verify-intro-mechanics,verify-shipper,verify-ingredient-orders PASS. Thốngkêthua/timing ở Design/Hotpot/Level35.md. Bot rates chưa hiệu chuẩn người thật.

Còn chưa xong:local32–34 hai nước lẩu/nối chênh hàng CHƯA lưu DB/deployruntime;reportpublic vẫn cũ,phải cập nhật sample size/biểuđồ/review/audit vàmanifest trước xuấtbản. Chưachạyverify-final-map2 với400lượt35 vìtoolcũgiảđịnh100/6000;khôngclaimPASS. Checkpoint.json đã ghi35v4,manifest35mới;32–34manifestcòncũ. Khôngworkersearchnàođangchạy. localserver99294 cóthểcònchạy. GeneratorhardCandidate hiện táitạođúng35candidate2(bỏcặpnốijuicevàswapnồi13/14);verifyexpected35=[8,0,17,0],doubles0. Khôngsửa36–60/Unity.


## Hiện trạng web30/11/2026 — Sites33 (thay thế các checkpoint local/chưa xuất bản ở trên)

Đã xuất bản thành công commitd9017b3f91f627e4ff6bc9b410cd2eb635d8c3a0,deploymentappgdep_6b0d17f199a481919dec2fe234d42d28;giữ quyềncustom. DB31v4,32v6,33v3,34v4,35v4;reload xác nhận64level.32có2nồi hai nước lẩu(khách2,9),33có2(khách9,12),34có3(khách2,6,10). Mỗi khách vẫn tối đa một nồi và một nước ép.35 giữ đĩa đơn,8nối gần,17hidden,shipper8/45s. Không sửa36–60 hoặcUnity.

Core.orderBases đọc tối đa hai type nước lẩu28–33 ở món bắt đầu bằng nước lẩu;engine nhận một trong hai trước,đợi cả hai arrived mới nhận topping. Hai nước phải khác nhau;không quá6nguyên liệu tổng/nồi. Đồ uống và món một đế giữ hành vi cũ. app.js ghép preview hai nửa từ spritePrepared hiện có;play-unity-view.js hiển thị cùng một nồi,nhãnLẩu1/Lẩu2;không tạo prefab/artUnity mới. Các filefrontend ở Web/LevelStudio/public/studio/{core.js,play-engine.js,app.js,play-unity-view.js,style.css,index.html}.

Production đã xác nhận preview trong Order32/33/34 lần lượt2/2/3,gameplay32 có một nồi hai ngăn cho khách2 và hai nhãn nước. Thử lấy nước trên web đã thấy1/4;chưa xác nhận thủ công hoàn tất cả hai nước hoặc chơi trọn màn. Kiểm tra engine riêng verify-dual-broth PASS cho cả hai thứ tự nước,topping sau đủ hai nước,AutoComplete vàvalidation. Không lỗi console ghi nhận trong các phiên QA này.

Báo cáo /studio/playtests/ hiện6600bản ghi,30/30 đạt ngưỡng điểm của hai bot:100lượt/bot/màn,trừ35gộp400(100hiệu chỉnh+300seedmới).35=30%/37,5%;riêng300mới=30,67%/37,33%. Hiển thị phần trăm trong bảng làm tròn nguyên;phân số/rawrecord giữ chính xác. Khối100hiệu chỉnh35là28/38,khôngclaimmọikhối100đềuđạt. Các mô hình theo từng level được giữ đúng tên;36–60 còn kết quả mô hình cũ. Holdoutintro cũ được ghi rõ là lịch sử,không áp dụng layout mới.11review/reply,dữ liệu thua theo khách,cause,CSVvàaudit.zip đã xuất bản.

Đã chạy PASS:verify-dual-broth.cjs,verify-ingredient-orders.cjs,verify-shipper.cjs,scripts/playtests/verify-intro-mechanics.cjs,verify-final-map2.cjs(6600records),build-map2-report.cjs;productionbuild hoàn tất. Browserreport xác nhận6600,phiên bản32v6/33v3/34v4/35v4,thua35Codex280/Claude250,review11mục,không lỗi console. Hash là byteassetlocal đãchơi;khôngclaimđãbămbyteassetxuấttừserver.

Bàn giao hiện tại:Documentation/Handoff/map2-levels-31-60.md.

## Level10 Map1 cập nhật30/11/2026

WebLevelConfig_10v3 vàUnityasset10 đã đồng bộ board5cột×10hàng,50đĩa đơn,tốiđa2phần/đĩa,5hidden sau hai hàng đầu;giữ14khách/28món/84phần,shipper12/45s. ĐặtHard1/levelNumber10;giữ.metaGUIDvànextLevel. Môphỏng400lượt/bot:Codex37,5%,Claude33,5%;fresh300lầnlượt37,33%/34%. Đã chơi qua trongUnityPlayMode bằngbotdebug+kết hợp6lượt chọnđĩa hợp lệ,khôngbooster/hồi sinh;logAllServed→FinishLevel(Won)15:22:45. Chi tiết vàgiới hạn đo ở Documentation/Design/Sushi/Level10.md;rawresults ởoutput/Level10/web-only. UnityPlayModechỉlượtkiểmtrađườngthắng,khôngphảiđo400lượtUnity.


## AuditMap1 level11–30,30/11/2026

Đã kiểm traassetUnity20màn,hai bot100lượt/màn=4000record trên simulatorweb,không sửalevel11–30. Chỉ12/13/14/19/24đạt cảhai. Hard15/20/25/30đều dưới20%;ưu tiênxemNormal17/18/22/23/27. SourceBossUnitykhácsnapshotweb(failOnTimeoutfalse);adapterauditbậttruevàđãđolại20/25,khôngđổisite. Dashboardlocaloutput/Map1Audit11-30/report.html vàtài liệu Documentation/Design/Sushi/Levels11-30-Audit.md ghiđủsốliệu/giới hạn/kháchlúcthua. Khôngdiễngiải4000lượtthànhUnityPlayModehoặcwinratengườithật.


## Normal Map1 — board đã chỉnh,30/11/2026

Đã import Unity11 board Normal, giữ nguyên toàn bộ dữ liệu ngoài board và order khách; cả hai policy đều >90% trên100 lượt chính và100 lượt seed mới/màn. Đã lưu đủ11 board lên web; tải lại64 level và xuất đối chiếu board/customerQueue từng màn thành công, giữ nguyên dữ liệu khách gốc trên web. Xem Documentation/Design/Sushi/NormalLevels11-30.md và output/Map1NormalRevision/report.html. Audit trước đó là baseline lịch sử, không phản ánh board Unity mới. Hard và5 Normal đã đạt giữ nguyên.


## Hard15/20/25/30 đã cập nhật — 30/11/2026

Đã importUnity và lưuweb4 boardHard, giữorder/thứtựkhách/timeServe và mọi dữ liệu ngoài board; không đổiEasy/Normal. Boardcột×hàng15:5×16,20:5×24,25:5×19,30:5×23. Tỷ lệ gộp200 lượt/bot/màn Codex/Claude:15=35,5%/35%;20=40%/32,5%;25=40%/35,5%;30=30%/30,5%. Đây là môphỏngbot theoUnity, không phải winratengườithật hoặc1600lượtPlayMode. Webversions15v9,20v21,25v24,30v21; reload64level rồi xuấtlại4màn xácnhậnboard vàcustomerQueue khớpupload. Xem Documentation/Design/Sushi/HardLevels15-30.md vàoutput/Map1HardRevision/report.html. Auditgốc trướcđó làbaseline lịch sử.


## Easy10/15/20/25/30 đã cập nhật — 01/12/2026

Đã tạoEasy10 và làm lại4Easycũ trongUnity/web. Bỏ đúng khách cuối, tăng1hàng, giữordercòn lại; dùng1Shipper, BossdưđổiNormal (khôngxóa). Level20Bossđầu→Shipper45s, Bosssau→Normal;level25Boss→Normal vàgiữShipper30s. ForRetry(2) đãkiểmthànhcông cả5. Reload65level vàexportđốichiếuboard/customerQueue đúng. Kếtquả2000lượtmôphỏng vàgiớihạn ở Documentation/Design/Sushi/EasyLevels.md; biểuđồ output/Map1EasyRevision/report.html. Auditeasycũ làlịchsử, khôngphảnánh bảnmới.


## Đồng bộ toàn bộ Map1 từ web — 01/12/2026

Đã tải workspace server65level qua giao diện sau reload; nhập35cấu hình Map1 (01–30 và5Easy10/15/20/25/30) vào Assets/HotPot/Config/Resources/Levels. Giữ toàn bộ.meta/GUID, levelNumber theo tên, độ khó và nextLevel local khi web không lưu. Order legacy được chuyển sang ingredientOrders runtime nhưng thứ tự, loại, thời gian khách và nguyên liệu giữ đúng web; gán hình món theo117prefab Map1 hiện có (khớp lượng từng nguyên liệu), không đổi công thức. KiểmUnity:35asset,892order hợp lệ,892tham chiếu hình món,5ánh xạForRetry(2) đúngEasy. Hash sauimport và.meta khớp, cáclevel ngoàiMap1 không đổi. Khôngchạy lạiwinrate trongđợt đồngbộ.

Level07 sau đó được kéo lại riêng bảnwebv10 do user vừa sửa:3cột×11hàng,9khách,17món,40phần; cân bằng đầy đủ, đã hết phần gừng dư ởv9. Hiện35/35Map1 cân bằng. Nguồn/hash/phiênbản trong output/Map1WebSync/manifest.json. Công cụ Web/LevelStudio/scripts/sync-map1-from-workspace.cjs nhận đường dẫn JSON tải bằng nútTải bản sao workspace; yêu cầu local-dish-references.json trongoutput/Map1WebSync được xuất từ prefabUnity hiện tại trước khi chạy, vìcatalogweb/localsnapshot có thểthiếu hoặc lỗi thời thamchiếu hình món. Không sửa/push lại server trongthao tác kéo local.
