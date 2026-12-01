# FoodPop — ghi chú bàn giao

> Cập nhật Map2 ngày30/11/2026: webSites33 đã xuất bản nồi hai nước lẩu32–34 và35đĩa đơn. Đọc [bàn giao Map2 hiện tại](map2-levels-31-60.md) trước khi tiếp tục; các ghi chú chung bên dưới giữ lịch sử hệ thống.

Điểm bắt đầu cho agent mới. Trạng thái đến 13/11/2026; tài liệu viết lại dạng hiện trạng ngày 16/11/2026 (lịch sử chi tiết nằm trong git). Quy tắc bắt buộc: `AGENTS.md` (Claude Code nạp qua `CLAUDE.md`).

## Project
- Unity 6000.3.17f1, URP. Máy công ty `D:\Unity\Fork\FoodPop`, máy desktop `E:\FoodPop`. Repo GitHub nhánh `main`.
- Nội dung game trong `Assets/HotPot` (cấu trúc thư mục: mục "Mandatory file and asset organization" trong `AGENTS.md`). Scene chơi `Scenes/HotPotDemo.unity`, menu `Scenes/Home.unity`.
- Gameplay: board nguyên liệu (cột đĩa) → chạm đĩa đầu cột → nguyên liệu lên băng chuyền 10 slot → đầu bếp sơ chế → bay tới khay của khách (hai chỗ phục vụ) → ghép thành món → đủ order thì khách rời. Hết khách = thắng; băng kẹt hoặc Boss/Shipper hết giờ = mời hồi sinh.

## Bản đồ tài liệu
| Chủ đề | File |
| --- | --- |
| Nguyên liệu, level, khách, board, scene HotPotDemo và Home | [Configuration.md](../Features/Configuration.md) |
| IngameConfig, FoodIconConfig | [IngameConfig.md](../Features/IngameConfig.md) |
| Board, chạm, đóng băng, chẩn đoán pick | [FoodBoardManager.md](../Features/FoodBoardManager.md) |
| Băng chuyền, đầu bếp, sức chứa DishPickPlan | [ConveyorChef.md](../Features/ConveyorChef.md) |
| Đầu bếp Spine | [ConveyorChef.md](../Features/ConveyorChef.md#đầu-bếp-spine) |
| Hàng khách, đồng hồ Boss/Shipper | [CustomerManager.md](../Features/CustomerManager.md) |
| Khay, ghép món, hoạt cảnh món | [ServingFood.md](../Features/ServingFood.md) |
| UI, popup, luồng thắng/thua/hồi sinh, âm thanh, hướng dẫn | [UI.md](../Features/UI.md) |
| Hiệu ứng xu tái sử dụng, demo và export Unity package | [CoinAttraction.md](../Features/CoinAttraction.md) |
| Booster, túi giữ món, mua booster | [Booster.md](../Features/Booster.md) |
| Dữ liệu người chơi, lưu offline | [DataSystem.md](../Features/DataSystem.md) |
| Level Editor Unity | [LevelEditor.md](../Features/LevelEditor.md) |
| Level Studio Web, trạng thái level | [LevelStudioWeb.md](../Features/LevelStudioWeb.md) |

## Lưu ý khi làm việc
- **IDE lưu đè:** đã nhiều lần IDE ghi bản cũ lên file agent vừa sửa (`ChefManager.cs`, `FoodBoardManager.cs`). Sau khi agent sửa code, Reload trong IDE, không lưu bản cũ.
- **Nhiều agent song song:** từng có agent ghi đè `Food.cs` của agent khác — chia file theo agent.
- **Không đổi tên/kiểu field đã gán trong scene** (đổi tên từng làm mất liên kết); nếu cần thì dùng `FormerlySerializedAs`. Ghi file scene từ ngoài thì Unity hỏi Reload.
- **Không tạo tool Setup/Builder dựng prefab** — người dùng đã xóa chúng; prefab/config chỉnh tay.
- `IngameConfig` chỉ truy cập qua `IngameConfig.Instance`.
- 17/11/2026: Đã thay padding nhân bản mép của 159 ảnh trong commit `a2b7ac3` bằng viền trong suốt từ pixel gốc trước commit. Giữ GUID, bù pivot cho 148 sprite Single và chỉnh rect của 11 sprite Multiple (bao gồm sửa rect `Ingame/dot_red` bị bỏ sót trước đó). Xem [Configuration.md](../Features/Configuration.md#padding-sprite). Đã kiểm tra byte pixel gốc/viền trong suốt, GUID và tọa độ pivot/rect; chưa kiểm tra trực quan toàn bộ popup hoặc trên thiết bị.
- Ảnh mới thêm vào `Assets/HotPot/Art/Sprites/` tự nhận Sprite, Single, Full Rect ở lần import đầu (`Editor/SpriteImportDefaults.cs`, chỉ khi chưa có `.meta`; mặc định Unity 6 ở project này là Multiple + Tight). Ảnh đã import và chỉnh tay về sau không bị đổi; ảnh ngoài thư mục này vẫn theo mặc định Unity.
- `.gitattributes` = `* text=auto` nên khác biệt CRLF/LF không tạo diff.
- Debug: `AutoPlayer` + `GameplayRecorder` (menu Tools → HotPot → Auto Play And Record, video ở `Recordings/`, đã gitignore). Probe/kết quả kiểm chứng để ngoài Assets trong `output/`.

## Việc còn treo
- **Spine khách Normal** (chi tiết: [CustomerManager.md](../Features/CustomerManager.md#spine-khách-normal-ingameconfigcustomers)):
  1. `happy` → `walk` khi khách rời quầy và walker spine khi khách mới bước lên (cần chơi thật cho đủ món).
  2. Chiều quay mặt khi `walk`: nếu đi lùi thì lật `skeleton.ScaleX` theo `lane.slideDirection` (và hướng từ hàng chờ vào quầy).
  3. (Đã bỏ chữ khen 30/11/2026.) `CustomerView.PortraitCenterOffsetX` dùng bounds của sprite đang bị tắt — kiểm tra có lệch không.
  4. Các bước sau theo kế hoạch: spine riêng cho Boss/Shipper, có thể chuyển spine vào `Assets/HotPot/Art/...` khi người dùng yêu cầu.
  5. Chưa commit (git còn thay đổi font không liên quan của người dùng — đừng commit chung).
- **Play test chưa chạy:** chuỗi thắng (ẩn đĩa khi khách cuối nhận đủ món, chờ khách ra khỏi màn, Curtain Close → nền đen fade → Win title); hồi sinh hết giờ (popup, thanh toán, +30 s); pre-win; FinalFood_8 khay riêng; opacity icon order; gà teriyaki; nhận món trực tiếp từ board; giới thiệu booster mở khóa; khóa booster theo level; luồng thua → chơi lại bản Easy.
- Xác nhận lỗi "vừa Play không pick được đĩa" (02/11) đã hết; gán `Slot Food` cho mọi ConveyorSlot; tắt `logPickFailures`.
- Gán clip nhạc nền; kiểm tra rung trên thiết bị thật; nối SDK Ads (Watch hiện gọi thẳng callback thành công ở BuyBooster, Revive, Win).
- Console còn cần xem: cảnh báo thiếu animation `Idle` của `Chef_SkeletonData`; cảnh báo PMA/Linear của Curtain. Lỗi field trùng `restScale` ở CanvasBoosterIntro đã sửa 18/11 bằng cache riêng `LevelPopupView.entranceRestScale`; xem [UI.md](../Features/UI.md).
- Level 29 v12 mới có trên web, chưa đồng bộ về Unity. 165 nhóm order (level 16–25) chưa có prefab món khớp.
- Level30 Hard chưa xác nhận mục tiêu winrate 40–50% (kết quả mô phỏng v20 phân cực: nhóm bình thường 0/50, cẩn thận 50/50; script ở `output/level30`).
- Cucumber (FoodType 7) thiếu tham chiếu Raw/Prepared trong `FoodIconConfig`.
- Đối chiếu `PlayHaptic()` (từng ghi là có kiểm tra null `ProfileManager.instance`/`PlayerDataManager`) với quy tắc cấm kiểm tra null trong `AGENTS.md`.
- Có thể: hiệu ứng riêng khi nguyên liệu không cần sơ chế (Ice, Salt) đáp xuống đĩa; khay trượt theo khách; Level Editor cảnh báo khi cơm nằm sâu trong bảng.
- Asset không còn dùng (kiểm tra reference trước khi xóa): `Prefabs/Effects/FoodLandEffect.prefab`, `Art/Sprites/Effects/IceBlock.png`, `Prefabs/Effects/ChefChopSmoke`, `ChefMeatDebris`, `ChefVegetableDebris`, `Art/Sprites/Effects/FxStarRays.png`, `FxCometArc.png`, `Art/Sprites/UI/Boosters/AutoCompleteStar.png`.

## Cập nhật UI ngày 18/11/2026
- CoinAttraction đã gom thành package độc lập và WinPopup dùng nested prefab mới; có nhịp rơi, glow Sprite riêng và điểm phát không bị Reward ghi đè. Trạng thái/kiểm chứng: [CoinFlipSprite.md](CoinFlipSprite.md); tài liệu hệ thống: [CoinAttraction.md](../Features/CoinAttraction.md).
- Đã export bản thử `output/CoinFlight/CoinAttraction.unitypackage`; chưa import vào project khác hoặc build Android. Không commit chung các thay đổi gameplay đang có trong workspace.

## Hoàn tất xóa Assets/_Hoang (26/11/2026)

- Đã xóa toàn bộ thư mục legacy và meta sau khi quét không còn consumer bên ngoài. Unity compile sạch.
- Sáu popup LavaQuest chuyển sang UICanvasPrime/UIManager, có Canvas/Scaler Expand 1080×1920/Raycaster/CanvasGroup và card Root; Claim/Fail/Info nằm trên bản đồ. Đăng ký đủ sáu loại trong UIRef_Home và UIRef gameplay; prefab ở Packages/LavaQuest/Prefabs, giữ GUID.
- Sprite LavaQuest và avatar/frame chuyển vào đúng package; font PopUp dùng Fredoka của HotPot. BackGround.cs chuyển vào Packages/LavaQuest/UI. Shop dùng UIHome_Coin và hiệu ứng Blink/Explosion Yellow ở HotPot/Prefabs/UI/Effects.
- UI/prefab UserProfile cũ đã bỏ, giữ Runtime/Configs/Sprites và IUserProfile. Script chuyển scene ở HotPot/Scripts/Scene, giữ GUID.
- Đã gỡ một Missing Script trên nút Continue của LavaQuestTutorial và thêm phản hồi UIButtonScaleEffect.
- Kiểm chứng: 209 prefab HotPot/Packages không Missing Script hoặc callback Button mất target; Home và HotPotDemo không Missing Script; không còn dependency tới _Hoang. Play Mode Home tạo được cả sáu popup qua UIManager với Canvas/ref/sorting hợp lệ. Đã thoát Play Mode sau kiểm tra.
- Báo cáo: output/HoangMigration/Validation.txt và RuntimeFactory.txt. Chưa chạy toàn bộ điều hướng LavaQuest, tutorial, nhận thưởng hoặc giao dịch thật; tích hợp kết quả gameplay với LavaQuest vẫn là việc riêng đã ghi trong FeatureModules.
- Người dùng chưa cần scene Load: không triển khai/kiểm thử thêm, chưa xóa file scene hiện có.
- Đã cập nhật FeatureModules.md, UI.md, ShopPopups.md, PopupHome.md. Chưa commit; workspace còn nhiều thay đổi khác của người dùng.
## Level10 Map1 cập nhật30/11/2026

WebLevelConfig_10v3 vàUnityasset10 đã đồng bộ board5cột×10hàng,50đĩa đơn,tốiđa2phần/đĩa,5hidden sau hai hàng đầu;giữ14khách/28món/84phần,shipper12/45s. ĐặtHard1/levelNumber10;giữ.metaGUIDvànextLevel. Môphỏng400lượt/bot:Codex37,5%,Claude33,5%;fresh300lầnlượt37,33%/34%. Đã chơi qua trongUnityPlayMode bằngbotdebug+kết hợp6lượt chọnđĩa hợp lệ,khôngbooster/hồi sinh;logAllServed→FinishLevel(Won)15:22:45. Chi tiết vàgiới hạn đo ở Documentation/Design/Sushi/Level10.md;rawresults ởoutput/Level10/web-only. UnityPlayModechỉlượtkiểmtrađườngthắng,khôngphảiđo400lượtUnity.


## AuditMap1 level11–30,30/11/2026

Đã kiểm traassetUnity20màn,hai bot100lượt/màn=4000record trên simulatorweb,không sửalevel11–30. Chỉ12/13/14/19/24đạt cảhai. Hard15/20/25/30đều dưới20%;ưu tiênxemNormal17/18/22/23/27. SourceBossUnitykhácsnapshotweb(failOnTimeoutfalse);adapterauditbậttruevàđãđolại20/25,khôngđổisite. Dashboardlocaloutput/Map1Audit11-30/report.html vàtài liệu Documentation/Design/Sushi/Levels11-30-Audit.md ghiđủsốliệu/giới hạn/kháchlúcthua. Khôngdiễngiải4000lượtthànhUnityPlayModehoặcwinratengườithật.


## Normal Map1 — board đã chỉnh,30/11/2026

Đã import Unity11 board Normal, giữ nguyên toàn bộ dữ liệu ngoài board và order khách; cả hai policy đều >90% trên100 lượt chính và100 lượt seed mới/màn. Đã lưu đủ11 board lên web; tải lại64 level và xuất đối chiếu board/customerQueue từng màn thành công, giữ nguyên dữ liệu khách gốc trên web. Xem Documentation/Design/Sushi/NormalLevels11-30.md và output/Map1NormalRevision/report.html. Audit trước đó là baseline lịch sử, không phản ánh board Unity mới. Hard và5 Normal đã đạt giữ nguyên.


## Audit Easy Map1 — 30/11/2026

Đã kiểm4 biến thểEasy15/20/25/30,100 lượt mỗi bot/màn=800 lượt mô phỏng theo assetUnity; không sửalevel. Codex/Claude lần lượt15:100%/92%,20:74%/8%,25:98%/68%,30:0%/0%. ThiếuEasy10 nênForRetry giữHard. Chi tiết nguồn, giới hạn vàthua theo khách: Documentation/Design/Sushi/EasyLevels-Audit.md; biểu đồ output/Map1EasyAudit/report.html.


> Hard15/20/25/30 đã hoàn tất Unity và web. Xem [báo cáo Hard](../Design/Sushi/HardLevels15-30.md); checkpoint cũ đã đóng.


## Hard15/20/25/30 đã cập nhật — 30/11/2026

Đã importUnity và lưuweb4 boardHard, giữorder/thứtựkhách/timeServe và mọi dữ liệu ngoài board; không đổiEasy/Normal. Boardcột×hàng15:5×16,20:5×24,25:5×19,30:5×23. Tỷ lệ gộp200 lượt/bot/màn Codex/Claude:15=35,5%/35%;20=40%/32,5%;25=40%/35,5%;30=30%/30,5%. Đây là môphỏngbot theoUnity, không phải winratengườithật hoặc1600lượtPlayMode. Webversions15v9,20v21,25v24,30v21; reload64level rồi xuấtlại4màn xácnhậnboard vàcustomerQueue khớpupload. Xem Documentation/Design/Sushi/HardLevels15-30.md vàoutput/Map1HardRevision/report.html. Auditgốc trướcđó làbaseline lịch sử.


## Easy10/15/20/25/30 đã cập nhật — 01/12/2026

Đã tạoEasy10 và làm lại4Easycũ trongUnity/web. Bỏ đúng khách cuối, tăng1hàng, giữordercòn lại; dùng1Shipper, BossdưđổiNormal (khôngxóa). Level20Bossđầu→Shipper45s, Bosssau→Normal;level25Boss→Normal vàgiữShipper30s. ForRetry(2) đãkiểmthànhcông cả5. Reload65level vàexportđốichiếuboard/customerQueue đúng. Kếtquả2000lượtmôphỏng vàgiớihạn ở Documentation/Design/Sushi/EasyLevels.md; biểuđồ output/Map1EasyRevision/report.html. Auditeasycũ làlịchsử, khôngphảnánh bảnmới.


## Đồng bộ toàn bộ Map1 từ web — 01/12/2026

Đã tải workspace server65level qua giao diện sau reload; nhập35cấu hình Map1 (01–30 và5Easy10/15/20/25/30) vào Assets/HotPot/Config/Resources/Levels. Giữ toàn bộ.meta/GUID, levelNumber theo tên, độ khó và nextLevel local khi web không lưu. Order legacy được chuyển sang ingredientOrders runtime nhưng thứ tự, loại, thời gian khách và nguyên liệu giữ đúng web; gán hình món theo117prefab Map1 hiện có (khớp lượng từng nguyên liệu), không đổi công thức. KiểmUnity:35asset,892order hợp lệ,892tham chiếu hình món,5ánh xạForRetry(2) đúngEasy. Hash sauimport và.meta khớp, cáclevel ngoàiMap1 không đổi. Khôngchạy lạiwinrate trongđợt đồngbộ.

Level07 sau đó được kéo lại riêng bảnwebv10 do user vừa sửa:3cột×11hàng,9khách,17món,40phần; cân bằng đầy đủ, đã hết phần gừng dư ởv9. Hiện35/35Map1 cân bằng. Nguồn/hash/phiênbản trong output/Map1WebSync/manifest.json. Công cụ Web/LevelStudio/scripts/sync-map1-from-workspace.cjs nhận đường dẫn JSON tải bằng nútTải bản sao workspace; yêu cầu local-dish-references.json trongoutput/Map1WebSync được xuất từ prefabUnity hiện tại trước khi chạy, vìcatalogweb/localsnapshot có thểthiếu hoặc lỗi thời thamchiếu hình món. Không sửa/push lại server trongthao tác kéo local.
