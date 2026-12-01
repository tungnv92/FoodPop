# Cấu hình HotPot

## Nguyên liệu (`FoodType`)
- `Scripts/gamebase/FoodType.cs`; giữ cố định giá trị số, không tái sử dụng ID đã bỏ (8, 11). `None` không phải đồ ăn.
- Bộ sushi: 1 SushiRice, 2 Salmon, 3 Tuna, 4 Shrimp, 5 CrabStick, 6 Tamagoyaki, 7 Cucumber, 9 SalmonRoe, 10 Unagi, 12 Octopus, 13 Seaweed, 14 Scallop, 15 SoySauce, 16 PickledGinger, 17 Wasabi, cùng các loại thêm sau (Avocado, Edamame, Ice, Salt, gà…) — danh sách chuẩn là enum và `FoodIconConfig.asset`.
- Sprite: `Art/Sprites/Foods/Sushi/Raw` và `/Prepared` (196×196, pivot giữa, 100 PPU); Seaweed/SoySauce/PickledGinger/Wasabi dùng chung một sprite tại `Sushi/Shared`. `FoodIconConfig.FoodIcon.sprite` = Raw, `preparedSprite` = Prepared; `GetIcon(type, state)` rơi về Raw nếu thiếu Prepared.
- Bảng icon dùng chung qua `IngameConfig.Instance.FoodIcons`, xem [IngameConfig.md](IngameConfig.md).
- Nguyên liệu không phải hải sản: trà xanh gồm TeaLeaves (lá trà khô) và Ice, ảnh ở `Art/Sprites/Foods/Drinks` (khay dùng `Plate_Tea` khi prefab món có lớp TeaLeaves); Edamame và Salt, ảnh ở `Art/Sprites/Foods/Edamame`. Ice, Salt có `skipPreparation`, không qua đầu bếp. Menu `Setup Green Tea` / `Setup Edamame` chỉ đăng ký icon nguyên liệu trong FoodIconConfig.

## Level (`LevelConfig`)
- `Scripts/gamebase/LevelConfig.cs`, asset `Config/Resources/Levels/LevelConfig_NN.asset`, nạp theo tên bằng `LevelConfig.Load(n)`; `levelNumber` (≥ 1) phải khớp tên file và hiển thị qua `UILevel`.
- `customerQueue`: danh sách khách cấp lần lượt cho hai chỗ trên quầy.
- Board: `boardRows` × `boardColumns`, `ingredientBoard` là danh sách `BoardColumn` (trái → phải), mỗi cột `foods` từ trên xuống; `GetBoardCell`, `GetBoardCount(FoodType)`. Ô có thể ẩn/đóng băng (`OrderFood.isHidden`, `isFrozen`, `blockValue`), đĩa đôi và `dishLinks` — xem [LevelEditor.md](LevelEditor.md).
- **Độ khó**: `difficultyMode` (`Normal=0`, `Hard=1`, `Easy=2`) do tác giả đặt, runtime không suy từ số màn. Map1 có Hard: 10, 15, 20, 25, 30. `ForRetry` dùng bản Hard khi retry < 2, từ lần 2 nạp `LevelConfig_NN_Easy` (cùng `levelNumber`); thiếu bản Easy thì giữ Hard. Retry (`RecordTrackingData.retryCount`, qua `IRecordTracking`) chỉ tăng khi thua thật (`LoseType.LoseGame`, qua `RecordRetry`); Replay/BackHome ở Setting chỉ reset chuỗi thắng, không tính retry. Thắng màn thì `ResetWin` xóa retry. Khi không có package RecordTracking, retry mặc định -1 nên không tự chuyển sang bản Easy.
- `LevelController` cung cấp `CurrentLevel`, phát `LevelLoaded` sau khi nạp; chơi lại/màn tiếp không đổi tiến trình hồ sơ.

## Khách (`CustomerOrder`)
| Field | Ý nghĩa |
| --- | --- |
| `customerType` | Normal = 0, Boss = 1, Shipper = 2 |
| `timeServe` | Giây (mặc định 30), chỉ dùng cho Boss/Shipper; hết giờ → popup hồi sinh OutOfTime ([CustomerManager.md](CustomerManager.md)) |
| `ingredientOrders` | Tối đa `CustomerOrder.MaxDishes` = 4 nhóm, mỗi nhóm 1–`IngredientOrder.MaxIngredients` (6) nguyên liệu; mục đầu là đế, mục lặp giữ số lượng |
| `IngredientOrder.dish` | Prefab `FinalFoodView` tùy chọn làm ảnh món trên thẻ và khay; không có thì nhóm không có hình |

Luật phục vụ, xếp món trên khay và định nghĩa món (`FinalFoodView`): [ServingFood.md](ServingFood.md).

## Hệ thống liên quan
- Board nguyên liệu (pool đĩa, bố cục, chạm, đóng băng): [FoodBoardManager.md](FoodBoardManager.md).
- Băng chuyền và đầu bếp (sơ chế, Spine đầu bếp, sức chứa): [ConveyorChef.md](ConveyorChef.md).
- Hàng khách, Spine khách Normal, đồng hồ Boss/Shipper: [CustomerManager.md](CustomerManager.md).

## Scene HotPotDemo
- Scene chơi chính `Assets/HotPot/Scenes/HotPotDemo.unity` (tên "Demo" còn từ giai đoạn prototype), Game view dọc 945:2048.
- Vật thể gameplay (khách, đầu bếp, đĩa, món, thẻ order, quầy, băng chuyền, khay, booster) dùng Transform + SpriteRenderer ngoài Canvas. Chỉ nhãn số lượng/chữ dùng UI world-space (TextMeshProUGUI, canvas scale 0.01 = 100 px/unit).
- Băng chuyền `ConveyorStandalone`: lớp nền (order 0) và con `Front` (order 66) che lên đầu bếp (order 65). Slot băng vẽ từ `slotSortingOrder` (70). Chuyển động và số slot: xem [ConveyorChef.md](ConveyorChef.md).
- Prefab dùng chung ở `Assets/HotPot/Prefabs/Ingame` và `Prefabs/Demo`. Chỉnh trực tiếp scene/prefab; không có tool Setup dựng prefab.
- Camera dùng `Scripts/UI/SafeAreaCamera.cs`; luật fit hai vùng: xem [UI.md](UI.md#camera-và-hud).

## Scene Home
- `Home.unity`: Canvas Overlay (CanvasScaler 1080×1920), EventSystem Input System.
- `GreetingText` "Chào ngày mới" (Fredoka Color, fallback `LiberationSans SDF - Fallback` cho glyph tiếng Việt).
- `DateText`, `TomorrowText`, `DaysInMonthText` dùng `Scripts/UI/CurrentDateText.cs`: `displayMode` FullDate (thứ tiếng Việt + dd/MM/yyyy, `dayOffset`, `prefix`) hoặc DaysInMonth; tính trong `OnEnable`, không polling (không tự đổi qua nửa đêm).
- `RedCircle` (`Art/Sprites/UI/RedCircle.png`, 300×300) với `Scripts/UI/PulseScale.cs`: scale 1 → 1.2 theo cosin, chu kỳ 1 s, unscaled; trả scale gốc khi tắt.

**Kiểm chứng:** Home đã kiểm tra Play Mode qua Unity MCP (13/11); chưa xem trên thiết bị.

## Padding sprite

159 ảnh từng được nới kích thước trong commit `a2b7ac3` đã được tạo lại từ ảnh trước commit, thêm viền RGBA=0 để chiều rộng/cao chia hết cho 4; không nhân bản pixel mép và không resize nội dung. Giữ nguyên GUID, PPU và chế độ Single/Multiple hiện có.

- 148 sprite Single dùng pivot Custom đã bù phần thêm: `(offset + pivotGốc × kíchThướcGốc) / kíchThướcMới`, với offset Y tính từ đáy. Nội dung giữ vị trí so với Transform; bounds và kích thước native tăng 1–3 px. Các chỗ fit theo bounds, SetNativeSize hoặc preserveAspect vẫn cần kiểm tra trực quan. Border 9-slice có sẵn được cộng phần padding tương ứng; ảnh không dùng slice giữ border bằng 0.
- 11 ảnh Multiple giữ nguyên kích thước rect và dịch rect theo padding trái/đáy, giữ ID của từng sprite. Rect `Ingame/dot_red` bị bỏ sót ở commit cũ đã được dịch đúng.
- Khi thêm ảnh mới, không chạy lại script padding nhân bản mép cũ trong `output/sprite-pad-backup/`.

Kiểm chứng 17/11/2026: so sánh lại ảnh đã lưu của cả 159 file, pixel gốc giữ nguyên từng byte và mọi pixel thêm đều RGBA=0; xác nhận GUID không đổi, pivot Single bảo toàn gốc tọa độ nội dung và 11 rect Multiple khớp ảnh gốc. Unity đã import mẫu `edamame_3` thành công ở chế độ Single, kích thước 172×112 và pivot pixel (85.5, 56.5). `git diff --check` không có lỗi whitespace. Chưa kiểm tra hình ảnh toàn bộ scene/popup và chưa build Android.

## Map 2 — HotPot từ level 31 (26/11/2026)

- Map 1 Sushi và map 2 HotPot dùng nội dung nguyên liệu/công thức riêng. Không đổi ID hoặc sprite Sushi để làm HotPot. Cơ chế board, băng chuyền, đầu bếp và scene gameplay vẫn dùng chung hiện có; chưa tạo scene/bối cảnh riêng cho map 2.
- Sáu FoodType mới: Map2_MalaBroth=28, Map2_TomatoBroth=29, Map2_MushroomBroth=30, Map2_BoneBroth=31, Map2_TomYumBroth=32, Map2_ChickenBroth=33. FoodIconConfig_Map2.asset đăng ký cả hai trạng thái, không bỏ qua sơ chế; bảng map 1 chỉ tham chiếu bảng này để tra type Map2_.
- Sprite map 2: Art/Sprites/Foods/HotPot/Raw và Prepared, PNG RGBA 196×196, Sprite Single/Full Rect, pivot giữa, 100 PPU. Raw là bình thủy tinh có quai/miệng rót; Prepared là nồi hai quai. Đây là art tạm từ concept, chưa QA trên thiết bị.
- Prefab món riêng: Prefabs/Ingame/FinalFoods/Map2_HotPot/HotPot_{Mala,Tomato,Mushroom,Bone,TomYum,Chicken}.prefab; mỗi món hiện chỉ có một lớp nước lẩu.
- LevelConfig_31.asset là màn giới thiệu tạm map 2: board 3 cột × 8 hàng, 44 phần, 24 đĩa, 10 khách thường gọi 16 món (10 nồi + 6 ly nước ép). Chỉ dùng ba vị cà chua/xương/Thái và topping phù hợp; chi tiết tại [Level31.md](../Design/Hotpot/Level31.md). Không chứa nguyên liệu Sushi. Asset Unity Level32 vẫn là bản mẫu giới thiệu nước ép; bản web dùng chung v4 đã thiết kế riêng14 khách/25 món/66 phần,board3×15,10 hidden,mỗi khách1 nồi và tối đa1 ly và thêm lẩu nấm; xem [Level32](../Design/Hotpot/Level32.md). Web dùng chung đã có Level33 v1:4×10,13 khách/22 món/60 phần,6 cặp nối và10 hidden;chưa có asset Unity Level33. Xem [Level33](../Design/Hotpot/Level33.md). Web Level34 v2 có14 khách/25 món/66 phần,board4×15,9 cặp nối và15 hidden;chưa có asset Unity,chi tiết [Level34](../Design/Hotpot/Level34.md). Riêng bản web dùng chung Level31 v3 đã đổi thành 3 cột ×10 hàng,30 đĩa/44 phần; chưa áp dụng bố cục này vào asset Unity.
- HotPotDemo gán sáu nước lẩu vào animation PourTea có sẵn (2 giây). Đây là animation rót tạm, chưa có animation nấu lẩu riêng.
- Kiểm chứng Unity Edit Mode: sprite và import hợp lệ, toàn bộ order khớp prefab, cung/cầu bằng nhau theo từng type, đủ mapping animation. Chưa Play Mode trọn lượt hoặc cân bằng độ khó màn 31.
- Quy ước type map 2: luôn dùng tiền tố `Map2_`; giữ ID 28–33 và tham chiếu serialize bằng số. Tên file sprite không thêm tiền tố; chức năng tự điền bỏ `Map2_` trước khi tìm ảnh.
- Kiểm chứng sau đổi tiền tố: Unity Edit Mode xác nhận sáu tên Map2_, ID và sprite Raw/Prepared hợp lệ, công thức level 31 vẫn khớp prefab.

- Cấu hình icon tách riêng: Config/FoodIconConfig.asset (map 1, 24 dòng), Config/FoodIconConfig_Map2.asset (map 2, 26 dòng). Chi tiết tra cứu và kiểm chứng tại IngameConfig.md.

- Topping map 2 có ID 34–49, từ Map2_Beef tới Map2_Udon. 32 sprite Raw/Prepared đã tách đĩa, PNG RGBA 196×196, cụm nguyên liệu tối đa khoảng 124 px và bóng đổ gắn trực tiếp vào ảnh. Không thêm IngredientShadow runtime. Đã render thử trên plate_conveyor và xem ảnh output/HotpotIngredients/imported-toppings-on-game-plate.png.
- Sáu prefab HotPot_*_Toppings trong FinalFoods/Map2_HotPot ghép nước lẩu với topping. Animation topping dùng lại clip tương ứng có sẵn; bộ phận chưa có clip riêng dùng clip cắt hiện có, chưa có bộ Spine hotpot mới.

## Nước ép map 2 — 26/11/2026

- Type mới: Map2_Watermelon=50, Map2_Orange=51, Map2_Pineapple=52, Map2_Ice=53. Trái cây Raw chuyển thành ly không đá Prepared, dùng tạm PourTea; Map2_Ice bỏ qua sơ chế, art sao chép riêng từ ice_cube_1 map 1 với GUID mới.
- Sprite nằm trong Foods/HotPot/Raw, Prepared và Final; trái cây/ly mới 196×196, có bóng trực tiếp trong PNG, không kèm đĩa. Bản có đá nằm tại Final/*-iced.png.
- Sáu prefab Juice_*_NoIce/Iced ở Prefabs/Ingame/FinalFoods/Map2_HotPot. Không đá cần một trái cây; có đá cần trái cây và Map2_Ice. Hình cuối dùng một renderer đồ uống hoàn chỉnh; công thức có đá gán cùng renderer cho hai nguyên liệu để không chồng hai ảnh ly.
- LevelConfig_32: board 5×2, 9 phần (mỗi trái cây 2, đá 3), 1 ô trống, 6 khách mỗi khách một đồ uống. Level 31 không đổi trong lần thêm nước ép.
- Kiểm chứng Edit Mode: 6 công thức khớp prefab, cung/cầu đúng từng type, sprite có kích thước chia hết cho 4, đá bỏ qua sơ chế. Đã xem render 6 ly thực từ Unity tại output/HotpotJuices/imported-juice-variants.png. Chưa Play Mode toàn màn hoặc build thiết bị.

## Web map2 — bộ level31–60 chốt27/11/2026

Bản web dùng chung:31v4,32v4,33v1,34v2,35v2,36–60v1. Đã lưu bằng UI có đăng nhập và xác nhận sau tải lại;64 level tổng cộng trên server. Không thay các asset Unity kể trên. Board31 bản web10×3;35 là10×5,16 khách/27 món/80 phần,9 nối17 hidden,Shipper8 giới hạn45s. Từ36 thêm hai dạng đĩa đôi;38 giới thiệu lẩu gà;58/60 đủ6 vị. Hard35/40/45/50/55/60; kích thước các màn xem Documentation/Design/Hotpot/LevelNN.md.

Hai bot độc lập mỗi bot100 lượt/màn,6000 bản ghi cuối;30/30 màn đạt cả hai ngưỡng điểm:Normal>90 vàHard30–40. Seed đã tham gia hiệu chỉnh,không phải holdout mù hoặc bằng chứng winrate người thật. verify-final-map2 kiểm tra hình dạng,cân bằng,hash,6000 bản ghi và khách thua;document-final-map2 kiểm tra419 order phù hợp vị/tối đa5 topping. Công thức mới dùng ingredientOrders;ảnh nồi ghép chỉ có khi khớp metadata prefab hiện hữu.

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


## Audit Easy Map1 — 30/11/2026

Đã kiểm4 biến thểEasy15/20/25/30,100 lượt mỗi bot/màn=800 lượt mô phỏng theo assetUnity; không sửalevel. Codex/Claude lần lượt15:100%/92%,20:74%/8%,25:98%/68%,30:0%/0%. ThiếuEasy10 nênForRetry giữHard. Chi tiết nguồn, giới hạn vàthua theo khách: Documentation/Design/Sushi/EasyLevels-Audit.md; biểu đồ output/Map1EasyAudit/report.html.


## Hard15/20/25/30 đã cập nhật — 30/11/2026

Đã importUnity và lưuweb4 boardHard, giữorder/thứtựkhách/timeServe và mọi dữ liệu ngoài board; không đổiEasy/Normal. Boardcột×hàng15:5×16,20:5×24,25:5×19,30:5×23. Tỷ lệ gộp200 lượt/bot/màn Codex/Claude:15=35,5%/35%;20=40%/32,5%;25=40%/35,5%;30=30%/30,5%. Đây là môphỏngbot theoUnity, không phải winratengườithật hoặc1600lượtPlayMode. Webversions15v9,20v21,25v24,30v21; reload64level rồi xuấtlại4màn xácnhậnboard vàcustomerQueue khớpupload. Xem Documentation/Design/Sushi/HardLevels15-30.md vàoutput/Map1HardRevision/report.html. Auditgốc trướcđó làbaseline lịch sử.


## Easy10/15/20/25/30 đã cập nhật — 01/12/2026

Đã tạoEasy10 và làm lại4Easycũ trongUnity/web. Bỏ đúng khách cuối, tăng1hàng, giữordercòn lại; dùng1Shipper, BossdưđổiNormal (khôngxóa). Level20Bossđầu→Shipper45s, Bosssau→Normal;level25Boss→Normal vàgiữShipper30s. ForRetry(2) đãkiểmthànhcông cả5. Reload65level vàexportđốichiếuboard/customerQueue đúng. Kếtquả2000lượtmôphỏng vàgiớihạn ở Documentation/Design/Sushi/EasyLevels.md; biểuđồ output/Map1EasyRevision/report.html. Auditeasycũ làlịchsử, khôngphảnánh bảnmới.


## Đồng bộ toàn bộ Map1 từ web — 01/12/2026

Đã tải workspace server65level qua giao diện sau reload; nhập35cấu hình Map1 (01–30 và5Easy10/15/20/25/30) vào Assets/HotPot/Config/Resources/Levels. Giữ toàn bộ.meta/GUID, levelNumber theo tên, độ khó và nextLevel local khi web không lưu. Order legacy được chuyển sang ingredientOrders runtime nhưng thứ tự, loại, thời gian khách và nguyên liệu giữ đúng web; gán hình món theo117prefab Map1 hiện có (khớp lượng từng nguyên liệu), không đổi công thức. KiểmUnity:35asset,892order hợp lệ,892tham chiếu hình món,5ánh xạForRetry(2) đúngEasy. Hash sauimport và.meta khớp, cáclevel ngoàiMap1 không đổi. Khôngchạy lạiwinrate trongđợt đồngbộ.

Level07 sau đó được kéo lại riêng bảnwebv10 do user vừa sửa:3cột×11hàng,9khách,17món,40phần; cân bằng đầy đủ, đã hết phần gừng dư ởv9. Hiện35/35Map1 cân bằng. Nguồn/hash/phiênbản trong output/Map1WebSync/manifest.json. Công cụ Web/LevelStudio/scripts/sync-map1-from-workspace.cjs nhận đường dẫn JSON tải bằng nútTải bản sao workspace; yêu cầu local-dish-references.json trongoutput/Map1WebSync được xuất từ prefabUnity hiện tại trước khi chạy, vìcatalogweb/localsnapshot có thểthiếu hoặc lỗi thời thamchiếu hình món. Không sửa/push lại server trongthao tác kéo local.
