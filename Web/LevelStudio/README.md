# FoodPop Level Studio

Source editor and demo: public/studio/. Generated deployment: dist/.

Shared storage uses Sites authentication and D1 (DB). Every admitted signed-in site visitor can read and save shared levels. Author IDs are supplied by the hosting server; email/name are display fields. Source access and site visitor access remain separate.

Local: npm run dev -- --hostname 127.0.0.1 --port 4173. The starter's loopback-only sign-in uses a development account; it is absent from production. Apply generated migrations to local DB before preview.

Tests: node verify.cjs; node verify-play.cjs; node verify-ingredient-orders.cjs; node verify-shared.mjs (requires local dev server and migrated local DB).

Manual save creates immutable revisions. Optimistic concurrency rejects stale writes. Retried operation IDs do not create duplicate versions. Loading a shared version backs up an existing local draft to IndexedDB. Local storage and local history never upload automatically.

Keep .openai/hosting.json project_id and DB binding stable. Publish with the Sites source workflow; production migrations run during publishing. Never commit .wrangler, .sites-runtime, credentials or local environment files.

Level identity is its trimmed NFC-normalized name. named_levels enforces a unique name key; named_revisions stores its ordered history. Original legacy tables remain archived. The authenticated migrate-names action atomically copies duplicate histories into one series without changing legacy rows. Sync replaces all local copies of that name after backing them up, rather than appending another local level.

Web orders use customerQueue as the authoritative sequence. Legacy two-lane data is interleaved left/right on first edit. The web demo fills two seats from the same sequence whenever either seat becomes available. Unity .asset export preserves customerQueue and useUnifiedCustomerQueue; Unity runtime uses the same shared sequence, with legacy left/right interleaving only as an import fallback.


Orders use `useIngredientOrders` and `ingredientOrders[].ingredients` as authoritative data (up to four groups, one to six ingredients per playable group). The first entry is the base; repeated entries preserve quantities. Legacy finalFoods resolves through the catalog only when no authoritative groups exist. Matching recipe names/artwork are optional, so unnamed combinations can be served.

Customer classifications are `Normal = 0`, `Boss = 1`, `Shipper = 2`. Boss/Shipper expose `timeServe` in seconds, default 30; custom values must be finite and positive. Normal hides the control and preserves its stored value when switching types. Server saves and Unity .asset round trips retain the value. The demo counts down Boss/Shipper serving time, pauses on timeout, and supports a free timer-only playtest revive. Normal has no countdown.

See `../../Assets/HotPot/Documentation/LevelStudioWeb.md` and `../../claude/CustomerManager.md` for the current UI, data contract and runtime behavior.

Chef preparation (2026-10-29): the original plate remains occupied during preparation and return. A clockwise progress ring follows that plate; food returns to the same moving plate, and the ring disappears on landing. Tests cover full-belt reservation, original-plate return, conservation and restart.

Unity gameplay sync (2026-11-12): chef prioritizes landed raw food anywhere by current customer need; board picks may bypass belt travel, or route exactly one overflow portion directly to a reserved order when N=S+1. Prepared food serves anywhere after the scene landing delay (0.3s). Current Unity Spine export and 25 action mappings are in chef-v3/catalog.gameplay; action override 0 uses animation duration. Run node verify-runtime-sync.cjs for boundary regressions. Flight geometry and economy/booster flows remain simplified. Prior difficulty simulation results require rerunning with this engine.

## Đồng bộ web từ Unity local — 12/11/2026, cập nhật sau v24

Mục này thay thế mô tả v24 về timer và giới hạn resource/hình học. Web mô phỏng bằng JavaScript, không chạy C# trực tiếp.

- Board: dồn theo footprint; cổng hai cột đĩa ngang; hidden đầu màn mở ngay, sau khi dồn chờ shift/fade. Lấy trọn nhóm nối, kiểm tra băng/nắp và sức chứa chung.
- Conveyor/Chef: 10 slot theo scene, spline 512 mẫu và vị trí đầu bếp local; mặc định 14,918 giây/vòng; thông số bay và 25 action Spine local, mix 0. Giữ slot nguồn và nhu cầu một phần đi thẳng.
- Customer: một queue/hai chỗ, thứ tự đến, đế trước, một incoming/món, chờ đáp 0,3 giây; ghép/rời quầy theo cấu hình. Boss/Shipper vẫn đếm về 0 nhưng không xử thua: LevelController local hiện không kiểm tra ServeTimeExpired.
- Kẹt băng: đợi hết hoạt động, kiểm tra pick/service rồi ReviveOffered; chấp nhận dùng Clean, từ chối Lost. Pre-win tăng tốc 1,4. Chơi lại Hard lần hai dùng _Easy nếu có; thắng có nút màn tiếp.
- Có Pickup/Clean/Shuffle/AutoComplete và túi theo luật local, giữ raw/prepared; Clean không lấy phần đầu bếp đang sở hữu. Nút playtest miễn phí, không mô phỏng Coin/Ads hay dữ liệu tài khoản.
- Resource: 169 PNG, 13 âm thanh, 102 mô tả prefab món nhiều lớp, cấu hình 99 component và Spine đầu bếp. Không tải toàn bộ project/Library. Shader, ParticleSystem, animation prefab không chạy nguyên bản; web dùng hình/lớp và thời lượng đã xuất. Cucumber FoodType7 thiếu tham chiếu Raw/Prepared trong config Unity, demo giữ trạng thái thiếu hình.
- scripts/sync-unity-runtime.cjs tạo catalog.unity từ export local, kèm dấu vân tay 95 script. Đây là snapshot khi build, không tự cập nhật khi Unity thay đổi.
- Đã chạy verify.cjs, verify-ingredient-orders.cjs, verify-play.cjs, verify-runtime-sync.cjs, verify-unity-parity.cjs và TypeScript --noEmit. Bao gồm 528 trường hợp sức chứa lấy kết quả trực tiếp từ Unity; deadlock/revive/decline, bag, Pickup, Shuffle, AutoComplete, pre-win/thắng. Preview trình duyệt kiểm tra resource/giao diện; preview tĩnh không kiểm chứng API server. Chưa kiểm chứng tương đương từng frame hoặc toàn bộ level bằng người chơi.

## Map 2 assets — 26/11/2026

Studio now includes 26 Map2_ ingredients, 52 sprite resources and 18 authored final-food prefabs from Unity, plus level 31/32 starter layouts. Ingredient palettes and order pickers filter by level number: 1–30 use map 1; 31 onward use map 2. Missing starter layouts are added locally without replacing existing drafts or writing server revisions. New levels use the next number after the highest existing numbered level.

Map2_Ice is ready without chef preparation. Map 2 prefab references retain exact Unity file IDs through import/export, and iced drinks keep a full recipe with only one final picture renderer. scripts/data/map2-export.json is the read-only art export; run node scripts/sync-map2.cjs <Unity project root> after refreshing it from Unity. verify-map2.cjs checks image paths, map filtering, exact prefab IDs, round trips and simulated wins for the two starter levels.

Verified: verify.cjs, verify-map2.cjs, verify-ingredient-orders.cjs, verify-play.cjs, TypeScript noEmit and production build. Local browser checked level31 palette IDs28–53 only and no missing images. Static preview does not validate authenticated shared API calls; no production level revisions or access settings are changed by this asset update.

Map selector (26/11/2026): the level sidebar now has Map1 Sushi / Map2 HotPot above search. Both filters apply together. Selection defaults to the current level's map and persists with local drafts; changing it only hides sidebar rows. Browser verified both maps, search32 within map2 and filter persistence after reload.

Level31 Normal (27/11/2026):10 customers with dish counts2/1/1/2/2/2/2/1/2/1, three broth flavors,44 portions in24 dishes on a3-column8-row board. Nine new exact-recipe pot prefabs bring Map2 artwork metadata to27 dishes. verify-level31.cjs passes30 demand-aware randomized simulations; human win rate and Unity Play Mode are not measured. ExportMap2Manifest.cs exports current Unity metadata without changing assets.

Chef Spine fix 27/11/2026: production loads the complete current Unity export from spine/chef-v4 (JSON, atlas, texture). The previous v3 lacked Boil_Shrimp, Grill_chicken_breast and Slice_CrabStick, which could stop the browser render loop when preparing those ingredients. Run node verify-chef-current.cjs and node verify-runtime-sync.cjs before publishing chef/catalog changes. This fixes web animation assets only; shared level31 v3 and Unity level layout are unchanged.

Shipper update 27/11/2026: catalog exports CustomerManager.OnlyServeOneShipper=true. The web queue serves shippers exclusively. Shipper timeout now offers revive/decline; revival grants30s without changing food. Boss still honors existing failOnTimeout. char_13 is retained for shippers. Run verify-shipper.cjs, verify-runtime-sync.cjs and verify-chef-current.cjs. Level35 uses timed customer8; its shared data is authored separately from catalog samples.

Map2 batch27/11/2026: shared31v4,35v2,36–60v1. Reports at /studio/playtests/index.html; source models and replay/report tools in scripts/playtests/. Both fixed human-like bot models each ran100 perlevel31–60,6000 finalrecords;30/30 point targets met. Evaluation seeds were used for calibration,not a blind human holdout. See Documentation/Design/Hotpot and report reviews. No Unity level assets changed.

Intro mechanics revision30Nov2026:31plain;32v6/33v3/34v4 introduce divided two-broth pots(counts2/2/3),one vertical andonehorizontal double each.33/34 have staggered pairs2–3rows apart/different columns.35v4 uses50singles,eight adjacent pairs,17hidden,no dividedpots/doubles/farlinks.36–60 unchanged. Core.orderBases and engine require both broths before toppings;one dividedpot remainsone dish. Run verify-dual-broth.cjs,verify-ingredient-orders.cjs,verify-shipper.cjs,scripts/playtests/verify-intro-mechanics.cjs and verify-final-map2.cjs from the FoodPop workspace as appropriate. Report contains6600records:100perbot/level except35pooled400(100calibration+300fresh).35pooled30/37.5%,fresh30030.67/37.33%;not400blindholdout. Per-level model versions retained,not relabeled. Historical earlier holdout retained only for audit. Documentation/Handoff/map2-levels-31-60.md is the current handoff.
