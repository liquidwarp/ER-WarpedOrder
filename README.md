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

## Flasks and stamina recovery

- The player's **[Flask of Crimson Tears](patches/91-flasks.csv)** no longer consumes charges. `EquipParamGoods.isConsume` changes from 1 to 0 on all 13 charged variants through +12. Empty flasks, Cerulean Tears and the Wondrous Physick retain their original limits.
- **NPCs** retain limited healing through 2,663 `CharaInitParam` references redirected to [consumable copies](patches/91-flasks.copies.csv) 98000–98012.
- **[Crimson Amber Medallion](patches/10-stamina.csv)** through +3 adds 7 stamina per second while equipped. `SpEffectParam.staminaRecoverChangeSpeed` changes from 0 to 7 alongside the existing HP bonus.

## Heavy weapons

The changes cover greatswords, colossal swords, heavy thrusting swords, curved greatswords, great hammers, greataxes, great spears, colossal weapons and great katanas.

| Attack | Parameter | Change |
|---|---|---|
| [499 grounded attacks](patches/20-heavy-weapons.csv) | `BehaviorParam_PC.stamina` | −10% stamina cost |
| [157 fully charged attacks](patches/21-charged-attacks.csv) | `AtkParam_Pc.atkSuperArmorCorrection` | +10% stance damage correction |

A fully charged two-handed greatsword attack drops from 40 to 36 stamina and its stance damage correction rises from 660 to 726. The bonus affects stance damage only. Integer costs round to the nearest whole point, with ties to even.

## FP costs

[Seven spells](patches/25-casting.csv) use 75% of their original `Magic.mp`. Glintstone Cometshard, Flame Sling and Lightning Spear receive the same reduction to `mp_charge`.

| Spell | FP before | FP after |
|---|---:|---:|
| Glintstone Pebble | 7 | 5 |
| Great Glintstone Shard | 12 | 9 |
| Swift Glintstone Shard | 5 | 4 |
| Glintstone Cometshard | 17 | 13 |
| Glintstone Arc | 9 | 7 |
| Flame Sling | 11 | 8 |
| Lightning Spear | 18 | 14 |

[Weapon skills](patches/26-weapon-skills.csv) cost 20% less FP across 16 `SwordArtsParam` inputs. The reduction covers Impaling Thrust, Piercing Fang, both Stamp variants, Square Off, Giant Hunt, Mighty Shot, Enchanted Shot and Sky Shot. Each input rounds separately. Stamp (Upward Cut) drops from 5 to 4 FP for L2 and from 8 to 6 FP for R2.

## Arrows and bolts

- **[Shops and crafting](patches/90-ammo.csv).** 19 Arrow listings drop from 20 to 10 runes and 17 Bolt listings from 40 to 10. Bone Arrows, Bone Arrows (Fletched) and Bone Bolts yield 40 per craft instead of 10 with the same ingredients.
- **[Player projectiles](patches/30-arrows-bolts.csv).** Initial speed, maximum speed and falloff distance increase 20% on 18 `Bullet` entries.
- **[Enemy projectiles](patches/31-archers.csv).** Initial and maximum speeds increase 10% on 20 Albinauric Archer and Guardian Golem shots. Golem arrows start at 165 instead of 150 and reach 198 instead of 180.

| Ammunition | Initial speed | Maximum speed | Falloff distance |
|---|---:|---:|---:|
| Arrow, Bone Arrow (Fletched) | 40 → 48 | 40 → 48 | 30 → 36 |
| Bone Arrow | 40 → 48 | 40 → 48 | 10 → 12 |
| Stormwing Bone Arrow | 40 → 48 | 40 → 48 | 40 → 48 |
| Bolt, Lordsworn's Bolt | 30 → 36 | 40 → 48 | 40 → 48 |
| Bone Bolt | 30 → 36 | 40 → 48 | 12 → 14.4 |

## Camera and graphics

- The [standard camera](patches/40-fov.csv) widens from 48° to 58° vertical FoV. Only `LockCamParam.camFovY` on row 0 changes.
- Across 348 draw parameter files, 829 chromatic aberration switches turn off and 1,668 vignette power values drop to zero.
