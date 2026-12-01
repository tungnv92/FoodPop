# Claude review — Hard35 simplification,30/11/2026

Historical input: candidate7 with two doubles. User subsequently requested removing both doubles. Review was read-only, no bot policy changes.

I can't approve candidate 7. The fresh-seed result is the more reliable number, and it puts Claude's bot below 30% and Codex's at the bottom edge of the band. Most of the losses come from two specific spots on the board, and each has a small fix that only swaps cells.

## 1. Where the runs fail (`output/Map2Playtests/Level35-simplified-holdout.json`)

| Customer the run failed on (1-based) | Codex (29/100 wins) | Claude (22/100 wins) |
|---|---|---|
| 5–8 | 46 (all of them at customer 6) | 40 (30 at customer 6) |
| 9–11 | 4 | 34 (30 at customer 9) |
| 12–14 | 21 | 4 |

All 71 Codex losses and all 78 Claude losses are "capacity" (the 10-slot board filled up).

- **Customer 6** is queue index 5, recipe `[30,46,43,44]+[51]`. The 46 Codex losses there are the same run every time: 19 moves, 28 plates left, 10 slots full, and none of customer 6's first dish collected. That happens at every skill level from 0.46 to 0.94, so the layout forces it; it isn't randomness. On the baseline board, the only 46 on the whole board is hidden at depth 3 in column 0, `(0,3)`. The 30 at `(4,2)` is linked to 34×2, and the other 30 at `(0,7)` is deep and linked to 42×2.
- **Customer 9** is queue index 8, recipe `[28,34,41]+[50,53]`, and it fails with 50 and 53 still missing. The only 50 that isn't at the bottom of a column is `(3,5)`. It is linked to 37×2 at `(3,6)`, and nothing needs 37 again until customer 11. So collecting it puts 4 parts on the board, and 2 of them sit idle. The 53s are at `(4,4)`, which is 4 deep, and `(2,7)`, which is hidden and deep.

## 2. Recommended edits

Apply these as fixed swaps on top of candidate 7, not as new random search. Each one keeps 16 customers, 27 dishes, 80 parts, the 10×5 board, 17 hidden plates, the 9 near pairs, both doubles and the shipper. Hidden flags stay with the position, not the food.

**R2 (customer 9), do this first, since it mainly helps Claude, the lower bot:** swap `(3,6)` 37H×2 with `(2,7)` 53H×2.
- The `(3,5)-(3,6)` link then becomes 50×2 + 53×2: exactly customer 9's second dish, plus one spare of each. Those spares are used later by customers 11 and 13–14.
- The 37×2 moves somewhere deep, which is fine because nobody needs 37 until customer 11.
- Both cells are count 2 and hidden, the link positions don't move, and the pair holds 4 parts, under the Hard limit of 6. The shipper (customer 8) can also benefit if it pulls that pair.

**R1 (customer 6), then:** swap `(0,3)` 46H(1) with `(0,2)` 32(1).
- 46 becomes visible and one row shallower. The hidden flag moves onto the 32 at `(0,3)`.
- Side effect: customer 5 now has to dig past 46 to reach its 32. That holds 46 in a slot for one customer, which is exactly when it's needed.

**R1b, only if R1 isn't enough:** swap `(4,2)` 30 with `(4,0)` 39, so the 30 is no longer linked. That makes customer 2 slightly harder, because its 39 then comes with the link.

**Things to check first, because I couldn't run anything:**
- I couldn't rebuild candidate 7's exact board. Its doubles come from the random generator, and the hidden-plate top-up uses `sort(() => random() - .5)`, which depends on Node's sort.
- The doubles are placed at y≥3 on unlinked cells, and both `(0,3)` and `(2,7)` qualify. Check the exported asset (hash `f6e1ab9c…`) before applying R1 or R2. If either cell is part of a double, swap the plate next to it instead.
- Codex has 21 losses at customers 12–14, so it has room before it overshoots. Leave the late part of the queue alone.

## 3. How much to trust the numbers

- **Fresh seeds alone** (approximate 95% ranges): Codex 29/100, roughly 21–39%. Claude 22/100, roughly 15–31%. Neither is shown to be inside 30–40%, and Claude is probably below it.
- **Selection bias:** candidate 7 was chosen from about 35 complete 100-run evaluations scored on the same calibration seeds (Codex 210000, Claude 310000). Across the logged candidates, Claude usually scores in the mid-teens to mid-20s, so its 32 was likely luck that came back down. If Claude's true rate were 32%, a score of 22 or lower would happen only about 2% of the time. Codex going from 32 to 29 is ordinary noise. Don't pool the calibration runs with the fresh ones, because the selected calibration score is biased upward.
- **Results move in big jumps:** Codex's 46 identical losses mean one layout change can flip about 40 runs at once. Binomial error describes seed noise, not how sensitive the result is to layout changes.
- **Same profiles in both blocks:** both bots assign profiles by run index, so calibration and fresh runs use the same 100 profiles. The fresh block re-tests the randomness, not the mix of profiles.

## 4. Fresh-seed reuse

The 920000 (Codex) / 1020000 (Claude) block is now used up. This review based R1 and R2 on its failure traces, so it now counts as development data along with the calibration seeds. Tune R1, R2 and R1b on those blocks only. Then validate once on a new seed block you fix in advance, with an acceptance rule written down first.

Use more runs for that final check. Even a level whose true rate is exactly 35% would land inside 30–40% on 100 runs only about 71% of the time per bot, or about 50% for both bots together. With 300–400 runs per bot, that rises to roughly 85–93% for both together. Aim for about 35% during tuning to leave margin.

I made no changes and didn't run anything. I also couldn't write a plan file in this session.
