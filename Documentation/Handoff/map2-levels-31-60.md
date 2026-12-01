# Map2 — bàn giao hiện tại cho Claude

Cập nhật30/11/2026 sau khi xuất bản Sites33. **File này là trạng thái hiện hành**, thay thế các checkpoint chưa xuất bản trước đó. Đọc AGENTS.md trước khi sửa code. Không commit toàn bộ workspace: có nhiều thay đổi khác của người dùng.

## Đã lên web

- Studio: https://foodpop-level-studio.nguyentung92bg.chatgpt.site/studio/
- Báo cáo: https://foodpop-level-studio.nguyentung92bg.chatgpt.site/studio/playtests/
- Sites33 succeeded;commit `d9017b3f91f627e4ff6bc9b410cd2eb635d8c3a0`;deployment `appgdep_6b0d17f199a481919dec2fe234d42d28`.
- Project `appgprj_6ae01c3f1a688191816d31b2025c5f96`;quyềncustom giữ nguyên. Checkout Sites:`E:/FoodPop/tmp/levelstudio-site/.sites-checkout`. Mirror nguồn:`E:/FoodPop/Web/LevelStudio`. Dùng skillSites/source-helper khi xuất bản lần sau;không tự sửa archive/không lưu credential.
- DB đã lưu quaUI vàreload xác nhận64level. Không so sánh hash byteassetserver;hash dưới manifest áp dụng assetlocal đã dùng cho bot.

| Level | DBversion | Board hàng×cột | Khách/món/phần | Nồi2nước ở khách | Nối gần/xa | Đôi dọc/ngang | Hidden | Codex/Claude |
|---|---|---|---|---|---|---|---|---|
|31|v4|10×3|10/16/44|Không|0/0|0/0|0|100/95 trên100 mỗi bot|
|32|v6|15×3|14/25/67|2,9|0/0|1/1|10|100/95 trên100|
|33|v3|10×4|13/22/55|9,12|1/1|1/1|10|99/91 trên100|
|34|v4|15×4|14/25/68|2,6,10|2/1|1/1|15|100/99 trên100|
|35|v4|10×5|16/27/80|Không|8/0|0/0|17|120/400 và150/400=30%/37,5%|

35giữshipperkhách8/45s,50đĩađơn. Bỏ cả hai hướng đĩa đôi/nối xa/nồi hai nước riêng35 để giảm áp lực. Tách cặp dưa hấu–mực;đổi nồi giữa13/14 nhưng giữ nước ép. Nồi5topping sang khách14. Tổng phần từng type không đổi.31byte-identical với baseline. Phạm vi vừa hoàn tất là31–35;36–60 vàUnity không sửa trong đợt này.

## Cơ chế nồi hai nước lẩu

Mỗi khách tối đa **một nồi** và một nước ép. Hai type nước lẩu cùng nằm trong một ingredientOrder,không phải hai món/nồi độc lập. Hai type khác nhau,tối đa2nước,total≤6nguyên liệu. Engine chấp nhận một trong hai nước trước,đợi cả hai arrived mới nhận topping. Món một đế/juice giữ logic cũ.

Nguồn frontend:`Web/LevelStudio/public/studio/core.js`(Core.orderBases),`play-engine.js`(target/updateCustomers/updateBooster),`app.js`(dualBrothPreview/dishEditor),`play-unity-view.js`(drawCustomers),`style.css`,`index.html`(cachebustdual-broth-20261130). Preview ghép hai nửa spritePrepared hiện có,có divider và nhãnLẩu1/Lẩu2. Chưa tạo art/prefab/runtime nồi hai nước choUnity.

## Dữ liệu và đánh giá

- Asset chuẩn để tiếp tục:`output/LevelNN/web-only/LevelConfig_NN.asset`. Không lấy fixturebaseline làm bản mới.
- `output/Map2Playtests/final-input-manifest.json`,`checkpoint.json`,`intro-revision-summary.json`:hash/phiên bản/trạng thái local hiện hành.
- `LevelNN-bot.json` và `LevelNN-claude-bot.json`:mọi run. Tổng báo cáo6600record:29màn×100×2 +35×400×2.
-35gộp100hiệu chỉnh(Codex28/Claude38) và300seedmới(92/112=30,67%/37,33%).400không phảiholdoutmù;khôngclaimmọikhối100đềuđạt. Tiêu chí ban đầu100lượt được mở rộng riêng35 vì dao động. Rawmain/fresh giữ riêng `Level35-single-plate-flow-final-validation.json`;không dùng khốiseed1300000/1400000 để retune rồi tiếp tục gọi là holdout.
- Hai chính sách độc lập,không booster/hồi sinh/đọc tương lai hoặc nội dunghidden.32–35 dùng Codexobservable-player-v5 và Claudeclaude-hb-1.0.2;31/36–60 giữ đúng version ghi trong record cũ,không gắn nhãn lại. Semanticextension hai nước không đổi skill/weights/reaction. So sánh old/new single-base records31/36 đã khớp.
- Đây là winratebot chưa hiệu chuẩn người thật. Normal>90%,Hard30–40% chỉ là ngưỡng **điểm đo**,không bảo đảm quần thể/human hoặc mọi khốiseed.
- Audit hiện tại:`output/Map2Playtests/dual-broth-audit.zip`;gói cóprevious-audit-20261127,fixture,code,rawresults,failedsearch,reviewtxt. `intro-holdout.json` thuộc thiết kế cũ cùng hàng/một nước,không dùng để chứng minh layout mới.

## Đã kiểm chứng

PASS:`node verify-dual-broth.cjs`,`verify-ingredient-orders.cjs`,`verify-shipper.cjs` từWeb/LevelStudio;`scripts/playtests/verify-intro-mechanics.cjs`,`verify-final-map2.cjs`(6600),`build-map2-report.cjs` từworkspace thích hợp. Productionbuild quaSiteshelper thành công. Không chạy UnityPlayMode.

Browserproduction:reload64level;Order32/33/34 có2/2/3preview hai ngăn. Gameplay32 hiển thị khách2 một nồi,hai nhãn nước;thử lấy nước đã tới1/4,chưa xác nhận thủ công đủ hai nước/chơi trọn màn. Unitengine kiểm tra cả hai thứ tự nước,topping sau đủ hai nước,AutoComplete vàvalidation đãPASS. Không lỗi console ghi nhận.

Reportproduction:30/30đạt điểm đo,6600record;đúng32v6/33v3/34v4/35v4;loss35Codex280/Claude250;lọc theo khách,11review/reply,không lỗi console. UI phần trăm làm tròn nguyên(150/400 hiện38%),raw/chúthích vẫn37,5%.

## Claude tiếp tục từ đâu

1. Đọc thiết kế cập nhật `Documentation/Design/Hotpot/Level31.md`…`Level35.md`,hệ thống `Documentation/Features/LevelStudioWeb.md` và `Configuration.md`. Các sectioncheckpoint cũ trong featuredocs là lịch sử;sectionSites33 cuối cùng là hiện trạng.
2. Đợt web31–35 đã hoàn tất;không cần chạy lại tìm layout hoặc ghi đè35. Nếu tiếp tục36–60 theo phạm vi người dùng giao:những màn đó **vẫn có các nhóm nối ba và chưa có nồi hai nước**;đừng báo đã sửa. Giữ yêu cầu đa dạnghidden/nối/đĩa,Normal>90,Hard30–40,sàn20 vàreviewđộc lập khi thực sự đổi màn.
3. Chỉ đưa thay đổi vàoUnity khi người dùng giao bước đó. Hiện không assetUnity nào được cập nhật từđợt web này.
4. Công cụ chính ở `Web/LevelStudio/scripts/playtests`. `revise-map2-intro.cjs` chỉ phục vụ hiệu chỉnh cũ;đừng chạy hàngloạt để ghi đè asset đã chốt.35candidate2 hiện táitạo đúnghash26b4226b...;generator33/34 đã phát triển sau lần chọn nên không mặc định attemptID táitạo bytehiện tại. Asset+manifest là nguồn chuẩn.
5. Review thực tếClaude ở `Documentation/Chats/Map2-Claude-Dual-Broth-Review.md`,`Map2-Claude-Hard35-Simplification-Review.md`;phản hồi và lịch sử review01–03 cũng ởChats. Không giả danhClaude bằngGPT. Người dùng sẽ giao phần tiếp theo choClaude;không có yêu cầu gửi tin choClaude bên ngoài.

Không có tác vụ tìm layout đang chạy. Lịch resume theo usage đã được dùng để hoàn tất đợt này; automation `ti-p-t-c-foodpop-sau-reset-usage` đã xóa sau khi hoàn tất. Chỉ tạo lịch mới khi usage còn≤10% theo yêu cầu người dùng. JSONsummary được đóng gói trước deployment có thể ghi publicationpending tại thời điểm đóng gói;trạng thái cuối ởcheckpointlocal vàfilebàn giao này.
