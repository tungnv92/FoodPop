# Level10 Map1 — Hard, 5 cột × 10 hàng

Ngày30/11/2026. Đã lưu web dùng chung v3 và tải lại xác nhận64level; đã import Unity, giữ GUID7fe2aed5b3d2af048a67f78bcb012f8e và liên kết nextLevel cũ. Đã chơi qua trong Unity Play Mode: log ngày30/11 lúc15:22:45 xác nhận phục vụ hết khách và gọi nhánh FinishLevel(Won).

## Thiết kế đã chốt

Board50đĩa đơn,84phần,14khách,28món. Đĩa tối đa2phần thay vì3–4phần như trước. Có5hidden,không hidden ở hai hàng đầu;không nối/đĩa đôi/băng. Giữ nguyên mọi order và shipperkhách12/45s. Đặt levelNumber10,difficultyModeHard(1). Người dùng chấp nhận ngưỡng khoảng29%;không cần tiếp tục hiệu chỉnh chỉ để ép30%.

## Kết quả bot

| Đợt | Codex | Claude |
|---|---|---|
| Bản web cũ5×9 |7/100=7%|0/100=0%|
| Bản mới,100lượt hiệu chỉnh |38/100=38%|32/100=32%|
| Bản mới,300seedmới |112/300=37,33%|102/300=34%|
| Gộp400lượt mỗi bot |150/400=37,5%|134/400=33,5%|

Không booster/hồi sinh;chính sách hai bot giữ nguyên observable-player-v5/claude-hb-1.0.2. Khối300mới seed1500000/1600000 được chọn sau khi bố cục đã cố định;không dùng để sửa tiếp.400gồm100hiệu chỉnh,không phải400holdout mù. Đây là tỷ lệ bot chưa hiệu chuẩn người thật;Unityplaytest là kiểm tra runtime riêng. Trung vị thời gian thắng mô phỏng:237.56s/241.34s.

| Khách chính khi thua | Codex (250lượt thua) | Claude (266lượt thua) |
|---|---|---|
| 1 | 0 | 0 |
| 2 | 0 | 13 |
| 3 | 0 | 5 |
| 4 | 1 | 7 |
| 5 | 0 | 0 |
| 6 | 10 | 27 |
| 7 | 0 | 6 |
| 8 | 2 | 3 |
| 9 | 7 | 6 |
| 10 | 27 | 19 |
| 11 | 119 | 128 |
| 12 | 84 | 52 |
| 13 | 0 | 0 |
| 14 | 0 | 0 |

## Order giữ nguyên

Mỗi nhóm cách nhau bằng dấu / là một món.

| Khách | Các món |
|---|---|
| 1 | Edamame / Edamame |
| 2 | Cơm sushi + Nori / Cơm sushi + Cá hồi |
| 3 | Cơm sushi + Cá hồi + Trứng cá hồi + Gừng ngâm + Nori |
| 4 | Cơm sushi + Cá ngừ + Gừng ngâm + Nori / Nước tương + Wasabi |
| 5 | Cơm sushi + Cá hồi / Edamame / Cơm sushi + Gừng ngâm + Nori |
| 6 | Cơm sushi + Cá hồi + Trứng cá hồi + Nori + Gừng ngâm / Wasabi |
| 7 | Cơm sushi + Cá ngừ + Nori / Cơm sushi + Cá hồi |
| 8 | Cơm sushi + Cá ngừ / Edamame / Cơm sushi + Nori |
| 9 | Cơm sushi + Cá hồi + Trứng cá hồi + Nori + Gừng ngâm |
| 10 | Cơm sushi + Cá hồi + Trứng cá hồi + Nori + Gừng ngâm / Wasabi |
| 11 | Cơm sushi + Cá ngừ + Nori + Gừng ngâm / Cơm sushi + Cá hồi + Trứng cá hồi + Gừng ngâm |
| 12 · Shipper45s | Cơm sushi + Cá hồi + Trứng cá hồi + Nori / Cơm sushi + Cá ngừ + Nori + Gừng ngâm / Cơm sushi + Cá hồi + Trứng cá hồi + Nori + Gừng ngâm |
| 13 | Cơm sushi + Cá hồi + Trứng cá hồi + Gừng ngâm / Cơm sushi + Cá hồi + Trứng cá hồi + Gừng ngâm + Nori |
| 14 | Cơm sushi + Cá ngừ + Nori + Gừng ngâm |

## Board

H=hidden;tọa độ bắt đầu từ1.

| Hàng | Cột1 | Cột2 | Cột3 | Cột4 | Cột5 |
|---|---|---|---|---|---|
| 1 | Edamame ×2 | Edamame ×1 | Cơm sushi ×2 | Cơm sushi ×2 | Nori ×2 |
| 2 | Nori ×1 | Cơm sushi ×1 | Cá hồi ×1 | Trứng cá hồi ×2 | Gừng ngâm ×2 |
| 3 | Gừng ngâm ×2 | Cá ngừ ×1 | Cá hồi ×2 | Wasabi ×2 | Wasabi ×1 H |
| 4 | Nước tương ×1 | Cơm sushi ×2 | Cơm sushi ×2 | Nori ×2 | Nori ×2 |
| 5 | Cá ngừ ×2 | Cá hồi ×2 | Cơm sushi ×2 | Gừng ngâm ×2 | Gừng ngâm ×1 |
| 6 | Cơm sushi ×1 | Nori ×2 | Nori ×2 | Cơm sushi ×2 | Cá hồi ×1 |
| 7 | Edamame ×1 H | Nori ×2 | Gừng ngâm ×2 | Gừng ngâm ×2 | Trứng cá hồi ×2 |
| 8 | Trứng cá hồi ×1 | Cơm sushi ×2 | Trứng cá hồi ×2 | Cơm sushi ×2 H | Cơm sushi ×1 |
| 9 | Gừng ngâm ×2 | Cá hồi ×2 | Cá hồi ×1 | Cá ngừ ×1 | Cơm sushi ×2 |
| 10 | Trứng cá hồi ×2 | Nori ×2 | Cá ngừ ×2 | Cá hồi ×2 H | Cá hồi ×1 H |

## Nguồn và kiểm chứng

Asset web:output/Level10/web-only/LevelConfig_10.asset,hashbf7a0da14d3d5bd2e772251f2570b99a6e594e201e2f9f9725312b98508fb87a. Unityasset:Assets/HotPot/Config/Resources/Levels/LevelConfig_10.asset;hash riêng trongunity-import.json vì giữ metadata/nextLevel củaUnity. Không sửa.meta.

PASS:board5×10/50đĩa,tốiđa2phần,5hidden sau2hàngđầu,cân bằng từngtype/84phần,mọiorder vàshippergiữ nguyên,Hard1,roundtrip/táitạohash,400record/bot,seedkhôngtrùngvàthắngđếmđúng. verification.json giữ kết quả. Baseline và thử nghiệm thất bại trong cùngoutput. calibration.jsonl có hai phase,max3 rồimax2;attemptID lặp giữaphase,không suy trialcount từID.

Script tái tạo:Web/LevelStudio/scripts/playtests/revise-map1-level10.cjs; dùng candidate(17,true),không chạysearch để ghi đè bản đã chốt. final-validation.json chứa main100 và fresh300;codex-bot.json/claude-bot.json giữ gộp400.

## Lượt chơi Unity đã hoàn tất

Chạy scene HotPotDemo với asset10Hard đã import. Dùng AutoPlayer debug hiện có và sáu lượt chọn đĩa hợp lệ qua FoodBoardManager.TryPickColumn khi bot quá thận trọng đứng chờ. Không booster/hồi sinh/ép hoàn tất món hoặc sửa trạng thái thắng. Vượt được shipper12 và phục vụ hết14khách. Tốc độ thử×3,pre-win tự tăng theo runtime;đã trả tốc độ về1. Không dùng thời gian lượt này làm thời gian người chơi vì có tạm dừng Editor và đoạn bot đứng chờ.

Bằng chứng từ Unity_GetConsoleLogs:15:22:43 vào pre-win level10;15:22:45 CustomerManager báo đã phục vụ hết khách,LevelController.FinishLevel được gọi từLateUpdate dòng74(nhánhAllServed→Won). Console sau đó đổi/được làm mới;unity-playtest.json là bản chép các log đã quan sát,không phải exportconsole mới. Có0error ở lần đọc chứa log hoàn tất;2warningSpineIdle khi thoátPlayMode. Không sửa các warning ngoài phạm vi này.

Đã xác nhậnUnityasset vẫn10Hard,5×10,14khách,GUIDgiữ nguyên;nextLevelgiữ liên kếtLevel11. Webv3 đã lưu/tải lại64level. Không đổi runtimegameplay hoặcScene của người dùng. Thống kê400lượt/bot ở trên là mô phỏngweb theo cấu hình,không phải400lượtPlayModeUnity.