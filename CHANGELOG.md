# 变更记录

## [Unreleased]

## [0.1.1] - 2026-12-20

### 工坊摘要 / Workshop summary

适配游戏 Beta 0.115.0、RitsuLib 0.6.24+ 与 Random Foreseer 0.20.x，保留正式版 0.111.1 支持。

Adapt for game Beta 0.115.0, RitsuLib 0.6.24+, and Random Foreseer 0.20.x while keeping stable 0.111.1 support.

### 兼容 / Compatibility

- Beta 目标更新为 0.115.0（沿用 RitsuLib compat 0.114.0 基线），正式版目标保持 0.111.1（compat 0.111.0），最低依赖更新为 RitsuLib 0.6.24。
- Target Beta 0.115.0 (using the RitsuLib compat 0.114.0 ABI baseline) alongside Stable 0.111.1 (compat 0.111.0), and require RitsuLib 0.6.24 or newer.
- Beta 0.115.0 的可选 Random Foreseer 适配更新至 0.20.x（`Predict` 返回 `CombatActionPredictionProjection` 并增加 `bool` 参数）；正式版保持 0.13.21+。
- Update the optional Random Foreseer adapter on Beta 0.115.0 to 0.20.x (`Predict` returning `CombatActionPredictionProjection` with an added `bool` parameter); stable remains at 0.13.21+.

## [0.1.0] - 2026-12-01

### 赛诺 / Cyno

赛诺围绕时机、正法和凭依构筑。把握出牌时机可触发额外效果。首发包含 86 张主卡、5 件遗物和 3 种药水。

Cyno's cards reward careful timing and interact with his Justice cards and Possession mechanic. Includes 86 main cards, five relics and three potions.

### 兼容 / Compatibility

- 正式版 0.111.1 与 Beta 0.114.0 均需 RitsuLib 0.6.16 或更高版本。
- Both targets require RitsuLib 0.6.16 or newer. Optional Random Foreseer support was tested with 0.13.21 on stable and 0.17.1 on beta.

## [Pre-release history]

### Mirror feedback · 2026-11-17

- 落实15张卡的平衡性调整，限制永久属性、无限消耗和凭依资源链，同时保留审判威严、万全准备与点到为止等节奏补偿。
- Apply the balance pass to 15 cards, limiting permanent stats, unrestricted Exhaust and Possession generation while preserving defensive and tempo options.
- 不怒自威改为重置时机、力量与实际减少时机回血；奔雷凌霄和雷厉风行改用临时属性，案情简报与万全准备加入明确选择上限。
- Rework Quiet Authority around Timing reset, Strength and healing; use temporary stats for Lightning Rush and Lightning Efficiency, and cap Case Brief and Complete Preparation selections.

### Compatibility

- 将活跃游戏目标调整为 0.107.1／0.113.0，升级 RitsuLib 最低依赖至 0.6.12，并更新变体打包与构建配置；允许使用同系列 0.113.x Patch 引用，已适配 0.113.1。
- Target game versions 0.107.1 / 0.113.0, require RitsuLib 0.6.12 or newer, and update variant packaging and build configuration. Accept 0.113.x patch references, including 0.113.1.


- 按完整原案建立赛诺角色工程、完整花名册和升级参考。
- 实现全部86张主卡及升级、角色机制、5件遗物和3种药水。
- 接入出牌前时机快照、统一条件触发、正法累计、全部能力牌监听及凭依联动。
- 接入全部已交付卡图与能力图标，补齐原生临时力量／敏捷的图标接口。
- 接入双语本地化、已交付素材映射、双游戏分支编译与隔离运行验证。
- 未完成项与验证边界由 [STATUS](STATUS.md) 维护，尚未形成发行版本。
