# Kiểm tra winrate Map1 level11–30 —30/11/2026

Đã hoàn tất20màn×2bot×100lượt=4000record. Đầu vào là assetUnity trong Assets/HotPot/Config/Resources/Levels tại thời điểm audit;hash được nạp trước khi chạy và đối chiếu không đổi sau khi chạy. **Không chỉnh sửa level11–30 trong đợt kiểm tra này.**

Đây là bot chạy simulatorweb theo dữ liệuUnity,không phải4000lượtUnityPlayMode và không phải tỷ lệ thắng người thật. Hai chính sách độc lập observable-player-v5 vàclaude-hb-1.0.2 giữ nguyên trọng số,kỹ năng,phản ứng;chưa hiệu chuẩn telemetryMap1. Codex vận hành batch cho cả hai mô hình;botClaude dùng chính sách doClaudeCode viết độc lập trước đó,không có vòngreviewClaudeCode mới trong audit này. KhôngEasy/retry/booster/hồi sinh/đọcorder tươnglai hoặc nộidunghidden.100lượt có bất định đáng kể;dashboard cóWilson95%.0/100 không chứng minh không có đường thắng.

## Kết quả

TargetNormal>90% ở từng bot;Hard30–40%,không dưới20%. Ngưỡng29% người dùng chấp nhận trước đó áp dụng cho việc chốtlevel10;ởaudit này giữ targetchuẩn để dễ đối chiếu. Khách chính là khách đến trước trong nhóm đang phục vụ,hoặc khách hết giờ nếu timeout;mỗi lượt thua đếm một lần,không khẳng định khách đó là nguyên nhân duy nhất. Cặp khách đầy đủ còn trongraw/CSV.

| Level | Loại | Codex | Claude | Số thuaCodex/Claude | Khách chính nhiều lượt thua nhấtCodex/Claude | Mục tiêu |
|---|---|---|---|---|---|---|
| 11 | Normal | 96% | 90% | 4/10 | Khách4:2 / Khách3:10 | Chưa đạt |
| 12 | Normal | 98% | 96% | 2/4 | Khách2:1 / Khách1:1 | Đạt |
| 13 | Normal | 93% | 96% | 7/4 | Khách4:3 / Khách4:2 | Đạt |
| 14 | Normal | 100% | 100% | 0/0 | — / — | Đạt |
| 15 | Hard | 0% | 0% | 100/100 | Khách5:97 / Khách5:94 | Chưa đạt |
| 16 | Normal | 97% | 86% | 3/14 | Khách7:3 / Khách7:14 | Chưa đạt |
| 17 | Normal | 57% | 35% | 43/65 | Khách7:41 / Khách7:45 | Chưa đạt |
| 18 | Normal | 62% | 24% | 38/76 | Khách2:16 / Khách5:31 | Chưa đạt |
| 19 | Normal | 98% | 97% | 2/3 | Khách6:2 / Khách6:3 | Đạt |
| 20 | Hard | 1% | 0% | 99/100 | Khách11:62 / Khách2:40 | Chưa đạt |
| 21 | Normal | 87% | 82% | 13/18 | Khách5:11 / Khách2:6 | Chưa đạt |
| 22 | Normal | 61% | 34% | 39/66 | Khách11:11 / Khách4:25 | Chưa đạt |
| 23 | Normal | 67% | 1% | 33/99 | Khách7:13 / Khách1:42 | Chưa đạt |
| 24 | Normal | 100% | 91% | 0/9 | — / Khách3:3 | Đạt |
| 25 | Hard | 0% | 0% | 100/100 | Khách4:73 / Khách4:64 | Chưa đạt |
| 26 | Normal | 100% | 77% | 0/23 | — / Khách1:14 | Chưa đạt |
| 27 | Normal | 30% | 12% | 70/88 | Khách12:55 / Khách12:60 | Chưa đạt |
| 28 | Normal | 100% | 79% | 0/21 | — / Khách8:12 | Chưa đạt |
| 29 | Normal | 98% | 69% | 2/31 | Khách6:2 / Khách6:14 | Chưa đạt |
| 30 | Hard | 0% | 0% | 100/100 | Khách9:89 / Khách9:42 | Chưa đạt |

Chỉ12,13,14,19,24 đạt cả hai bot.11sátngưỡng nhưngClaude90% chưa vượt90. Ưu tiên xử lýHard15/20/25/30 vì đều dưới sàn20%. NhómNormal khó rõ ở cả hai model:17,18,22,23,27. Các màn16,21,26,28,29 cũng chưa đạtđồngthờihai model. Chưa hiệu chỉnh bố cục hoặc thay tham số bot để đẩy tỷ lệ.

## Đối chiếu luật Boss

Catalogweb hiện lưu failOnTimeout=false. SourceUnity hiện tại ở LevelController.LateUpdate gọi OfferRevive khi CustomerManager.ServeTimeExpired;CustomerManager.IsServeTimeExpired áp dụng cảBoss lẫnShipper. Trong20màn chỉ20/25cóBoss. Auditadapter bậtfailOnTimeout=true để khớpUnity,không sửa catalog/site hoặc chính sách bot. Đã chạy lại riêng20/25 trên cùng input/seed sau đối chiếu:20=1/0,25=0/0. Sốlegacy trướcđối chiếu giữ trongmanifest.initialLegacyBossWins(20=9/0,25=0/1),không trộn vào4000recordcuối. Đây là giới hạn khác biệt productionweb/Unity cần lưu ý khi dùng web để testBoss.

## Báo cáo và dữ liệu

- Dashboard độc lập:output/Map1Audit11-30/report.html. Có biểu đồ20màn,Wilson95%,sốthua/cause/theokhách/cặpkhách và lọc từngrun. Chưa xuất bản dashboard này lênSites.
- report-data.json,summary.csv,all-runs.csv vàLevelNN-codex.json/LevelNN-claude.json trong cùngfolder giữ mọi record. manifest.json ghi hashinput/model/engine/catalog,luậtBoss cóhiệu lực vàsourceUnityđãđốichiếu.
- Mã chạy:Web/LevelStudio/scripts/playtests/audit-map1-11-30.cjs. Mã tổng hợp:build-map1-audit-report.cjs. Chạy lại sẽ đo lại toàn bộ theo luậtBossUnity hiện được ghi trong adapter;không tự sửa level.
- Kiểm chứng:mọiinputcân bằng từngtype/khônglỗicấutrúc,4000recordđủ100 mỗiagent/màn,win count/rate/cause/unique seeds/khách chính trongactivepair/hashkhớp. verify-runtime-sync.cjs PASS cho các kiểm tra ranh giới264capacity/direct/base/landing/timer;điều này không có nghĩa mọi hành viUnityđều đã được đồng bộ. DashboardJSsyntaxPASS;browser xác nhận20màn,5/20đạt,4000record,Level15khách5thua97/94,bộlọc200run,khôngconsoleerror.

## Liên quan level10

Level10đã sửa và lưuwebv3,đưa vàoUnity:5×10Hard,50đĩa đơn,max2phần,5hidden,14khách/28món/84phần,shipper12/45s. ĐãchơiqualượtPlayModebằngbotdebug+6lượt chọnđĩa hợp lệ,khôngbooster/hồi sinh;logAllServed→FinishLevel(Won)15:22:45. Chi tiết Documentation/Design/Sushi/Level10.md. Tỷ lệ400lượtbot37,5%/33,5% là môphỏng riêng,không trộn vàoaudit11–30.


## Normal Map1 — board đã chỉnh,30/11/2026

Đã import Unity11 board Normal, giữ nguyên toàn bộ dữ liệu ngoài board và order khách; cả hai policy đều >90% trên100 lượt chính và100 lượt seed mới/màn. Đã lưu đủ11 board lên web; tải lại64 level và xuất đối chiếu board/customerQueue từng màn thành công, giữ nguyên dữ liệu khách gốc trên web. Xem Documentation/Design/Sushi/NormalLevels11-30.md và output/Map1NormalRevision/report.html. Audit trước đó là baseline lịch sử, không phản ánh board Unity mới. Hard và5 Normal đã đạt giữ nguyên.


## Hard15/20/25/30 đã cập nhật — 30/11/2026

Đã importUnity và lưuweb4 boardHard, giữorder/thứtựkhách/timeServe và mọi dữ liệu ngoài board; không đổiEasy/Normal. Boardcột×hàng15:5×16,20:5×24,25:5×19,30:5×23. Tỷ lệ gộp200 lượt/bot/màn Codex/Claude:15=35,5%/35%;20=40%/32,5%;25=40%/35,5%;30=30%/30,5%. Đây là môphỏngbot theoUnity, không phải winratengườithật hoặc1600lượtPlayMode. Webversions15v9,20v21,25v24,30v21; reload64level rồi xuấtlại4màn xácnhậnboard vàcustomerQueue khớpupload. Xem Documentation/Design/Sushi/HardLevels15-30.md vàoutput/Map1HardRevision/report.html. Auditgốc trướcđó làbaseline lịch sử.
