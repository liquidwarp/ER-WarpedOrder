# ER Warped Order

## Boss health

[Boss HP](patches/92-bosses.csv) drops to **33%** in the base game and Shadow of the Erdtree. The reduction applies once per health bar. The 232 `NpcParam.hp` edits scale base HP before area and progression modifiers.

| Encounter | Base HP by phase | Modified HP by phase |
|---|---:|---:|
| Rennala | 1,452 / 1,703 | 479 / 562 |
| God-Devouring Serpent / Rykard | 6,284 / 12,216 | 2,074 / 4,031 |
| Godskin Duo (shared pool) | 4,015 | 1,325 |
| Radagon / Elden Beast | 1,893 / 3,140 | 625 / 1,036 |
| Scadutree Avatar | 640 / 1,152 / 1,050 | 211 / 380 / 346 |

- **Shared health.** The Godskin Duo reduction covers both individual enemies and their shared pool. Each Scadutree Avatar phase has matching reductions on the boss and its health controller.
- **Humanoid bosses.** 25 entries, including Mimic Tear and Gideon, receive [permanent effect 987655](patches/92-bosses.copies.csv) in `NpcParam.spEffectID31`. Its `maxHpRate` of 0.33 scales HP derived from equipment and stats. The copy drops the source effect's icon and stamina recovery bonus.

## Flasks

- The player's **[Flasks of Crimson and Cerulean Tears](patches/91-flasks.csv)** no longer consume charges. `EquipParamGoods.isConsume` changes from 1 to 0 on all 26 charged variants through +12. Empty flasks, recovery amounts and Wondrous Physick charges stay unchanged.
- **NPCs** retain limited HP and FP recovery. In `CharaInitParam`, 2,663 Crimson and 2,670 Cerulean references point to [consumable copies](patches/91-flasks.copies.csv) 98000-98012 and 98100-98112, respectively. This includes 24 Cerulean references in `secondaryItem_03`.
- **[Movement](src/Game.cs).** Players and humanoid NPCs can drink from all three flasks without slowing down, including while crouching or riding Torrent.

## Arrows and bolts

[Shop prices](patches/90-ammo.csv) drop to 10 runes for 19 Arrow listings (previously 20) and 17 Bolt listings (previously 40). Bone Arrows, Bone Arrows (Fletched) and Bone Bolts yield 40 per craft instead of 10 with the same ingredients.

## Camera and graphics

- The [standard camera](patches/40-fov.csv) widens from 48° to 58° vertical FoV. Only `LockCamParam.camFovY` on row 0 changes.
- Across 348 draw parameter files, 829 chromatic aberration switches turn off and 1,668 vignette power values drop to zero.
