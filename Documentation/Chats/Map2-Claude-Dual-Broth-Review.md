# Claude — two-broth observer extension

I've updated both files to `claude-hb-1.0.2`. Nothing has been run or hashed, because you said no commands. I only read the bot, the model JSON and `Core.orderBases` in `core.js` (line 13). I did not open the Codex policy, the engine or any level files.

## Changes in `Web/LevelStudio/scripts/playtests/claude-independent-bot.cjs`
Every changed function has EN/VI comments marked "(1.0.2)".

| Where | Before (1.0.1) | After (1.0.2) |
|---|---|---|
| `MODEL_VERSION` | `'claude-hb-1.0.1'` | `'claude-hb-1.0.2'` |
| Header | — | 1.0.2 notes in EN and VI |
| `loadEngine` | — | Stops with an error if `Core.orderBases` is missing, so an old `core.js` can't quietly fall back to first-base-only rules |
| New `orderBases(recipe)` | — | `Core.orderBases([...recipe])` |
| New `pendingBases(bases, arrived)` | — | `subtractTypes(bases, arrived)`: the bases that haven't arrived yet, counting duplicates |
| `visibleDish` (strict) | `baseReady: arrived.includes(recipe[0])` | adds `bases` and `pendingBases`; `baseReady = pendingBases.length === 0` (every base is in ARRIVED; a visible flight still doesn't count) |
| `engineDish` | engine fields only | adds `bases` and `pendingBases` (empty when the engine says `baseReady`); keeps the engine's own `baseReady` |
| `perceiveNeeds` base flag | `type === recipe[0] && !baseReady` | `!baseReady && pendingBases.includes(type)` |
| `beltServable` (this is the bot's "can serve visible" check) | `baseReady \|\| type === recipe[0]` | `baseReady \|\| pendingBases.includes(type)` |

These stay exactly as they were: `TIERS`, `TIER_SHARES`, `W`, timing, seeds, end causes, record fields, exports and defaults. The one-incoming-per-dish check is also unchanged.

**Why a one-base level plays exactly as before:** if the recipe doesn't start with a broth, `bases = [recipe[0]]`. Then `pendingBases` is `[recipe[0]]` until that item arrives and `[]` afterwards. All three checks reduce to the 1.0.1 expressions. No `random()` calls were added or moved, so on the same engine and layout a pre-hotpot level should give the same records as 1.0.1, except for the model string. A recipe that starts with only one broth also behaves as before.

**Hidden information:** the bases come only from the recipe icons and arrived ticks the player can see. Nothing reads future customers or hidden plates.

## Changes in `output/Map2Playtests/claude-bot-model.json`
- Model `claude-hb-1.0.2`, and `code` now points to the real file path.
- `codeSha256` is marked "not recomputed": please hash the file before you run.
- New blocks: `patch1.0.2` (which functions changed, why one-base levels are unchanged) and `verification1.0.2` (the checks listed below for your run).
- Three new known limitations, the same ones as risks 1–3 below.

## My review of the new mechanic
1. **Toppings are counted before both broths arrive.** The bot still values hotpot toppings as full needs while bases are missing, as 1.0.1 did for one-base dishes. The engine then holds them on the belt. Only the normal reserve penalty limits this, so hotpot levels may look harder than they are for players who take both broths first.
2. **A hotpot gets the base bonus twice.** Each pending broth earns `W.base = 0.4`. I didn't retune it because weights are frozen, and whether real players prioritise the second broth that much is unknown.
3. **Engine mode may disagree with strict mode.** Engine mode uses the engine's own `baseReady`. If the engine's rule isn't "all bases arrived", the two modes can split on hotpot dishes. I couldn't check this without reading the engine.
4. **No fallback for old Core.** An out-of-date `core.js` now stops the bot with an error instead of silently using the old rule.

**Statistical caveat:** with 100 runs, a win rate near 50% has a standard error of about ±5 points (95% interval about ±10), and smaller near 0% or 100%. On hotpot levels the RNG stream splits as soon as the first hotpot appears. So a 1.0.1 vs 1.0.2 comparison there mixes the effect of the mechanic with plain RNG noise. Differences under about 10 points on one level, or splits within a tier (the skilled tier is only 15 runs), shouldn't be read as real. These are bot results, not human win rates.

## Suggested checks for your 100-run batches
1. Load standalone, with Core and LevelSimulation not already loaded.
2. Level 31 (before the hotpot): 1.0.2 should match 1.0.1 in all 100 runs (won, cause, gameSeconds, moves). A mismatch would point to an engine change, not the bot.
3. Level 32 and later: `obsMismatchDecisions` should still equal `chefDirectDecisions`, since the missing lists didn't change.
4. Trace a few hotpot runs and look for spikes in rejected picks of belt broths.

Parent verification:standalone dual-broth tests passed;single-base old/new bot records compared on31/36 without differences. This review concerns semantic observer extension,not a new human-winrate validation.
