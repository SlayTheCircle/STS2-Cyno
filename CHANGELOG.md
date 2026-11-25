# 变更记录

## [Unreleased]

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
