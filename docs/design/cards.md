# 现行卡表

<!-- 生成文件:scripts/export-card-table.py 从源码 ctor 与 zhs 本地化生成,勿手改。 -->
<!-- 过时校验:check.sh 调用 --check;再生成:python3 scripts/export-card-table.py -->

共 86 张（含衍生 token）。效果文本为当前运行文本;升级数值以源码与游戏内为准。
稀有度颜色对照：普通=白卡，罕见=蓝卡，稀有=金卡。
原案数值与设计过程见[技术历史](../history/design/README.md)。

## 初始卡（4）

| 卡牌 | 稀有度 | 费用 | 类型 | 效果 |
|---|---|---|---|---|
| 防御 | 初始 | 1 | 技能 | 获得{Block:diff()}点格挡。 |
| 打击 | 初始 | 1 | 攻击 | 造成{Damage:diff()}点伤害。 |
| 把握时机 | 初始 | 1 | 攻击 | 造成{Damage:diff()}点伤害。[gold]时机[/gold]1：给予{Debuff:diff()}层虚弱和易伤。 |
| 就地正法 | 初始 | 1 | 攻击 | 造成{Damage:diff()}点伤害。[gold]正法[/gold]2：获得{Block:diff()}点格挡。 |

## 攻击（25）

| 卡牌 | 稀有度 | 费用 | 类型 | 效果 |
|---|---|---|---|---|
| 蹲守埋伏 | 普通 | 2 | 攻击 | 获得{Block:diff()}点格挡。下回合开始时，对所有敌人造成{DelayedDamage:diff()}点伤害。 |
| 触电打击 | 普通 | 1 | 攻击 | 造成{Damage:diff()}点伤害。 |
| 严刑拷问 | 普通 | 1 | 攻击 | 造成{Damage:diff()}点伤害，给予{Weak:diff()}层虚弱。[gold]时机[/gold]1：额外给予1层易伤。 |
| 奔雷凌霄 | 普通 | 1 | 攻击 | 造成{Damage:diff()}点伤害。本回合获得{Stats:diff()}点力量和敏捷。 |
| 强势进攻 | 普通 | 2 | 攻击 | 造成{Damage:diff()}点伤害。[gold]正法[/gold]2：给予全体敌人{Weak:diff()}层虚弱。 |
| 横扫打击 | 普通 | 1 | 攻击 | 对所有敌人造成{Damage:diff()}点伤害。[gold]时机[/gold]1：获得1点力量。 |
| 雷霆打击 | 普通 | 0 | 攻击 | 造成{Damage:diff()}点伤害。本回合获得{Strength:diff()}点力量。 |
| 静观其变 | 普通 | 1 | 攻击 | 造成{Damage:diff()}点伤害。如果本回合未触发过[gold]正法[/gold]，获得{Block:diff()}点格挡。 |
| 依法批捕 | 罕见 | 1 | 攻击 | 造成{Damage:diff()}点伤害。[gold]正法[/gold]3：抽{Cards:diff()}张牌。 |
| 晴天霹雳 | 罕见 | 2 | 攻击 | 造成{BaseDamage:diff()}点伤害。如果本回合此前未打出攻击牌，额外造成{Bonus:diff()}点伤害，获得{Strength:diff()}点力量（当前{CalculatedDamage:diff()}）。 |
| 揭露罪行 | 罕见 | 2 | 攻击 | 造成{Damage:diff()}点伤害。如果本回合触发过[gold]时机[/gold]效果，恢复{Heal:diff()}点生命值。 |
| 初次警告 | 罕见 | 0 | 攻击 | 造成{Damage:diff()}点伤害。[gold]时机[/gold]4：[gold]凭依[/gold]{Possession:diff()}。 |
| 审时度势 | 罕见 | 1 | 攻击 | 造成{Damage:diff()}点伤害2次。[gold]时机[/gold]1：额外攻击{ExtraHits:diff()}次。 |
| 依律处置 | 罕见 | 2 | 攻击 | 造成{Damage:diff()}点伤害。[gold]正法[/gold]3：[gold]凭依[/gold]1。 |
| 电掣雷驰 | 罕见 | 1 | 攻击 | 造成{Damage:diff()}点伤害。[gold]时机[/gold]2：移除敌人所有人工制品，然后给予{Weak:diff()}层虚弱。 |
| 全境通缉 | 罕见 | 0 | 攻击 | 造成{Damage:diff()}点伤害。[gold]时机[/gold]3：额外造成6点伤害，然后消耗此牌。[gold]时机[/gold]4：将1张此牌复制品加入抽牌堆。 |
| 在劫难逃 | 罕见 | 1 | 攻击 | 造成{Damage:diff()}点伤害。[gold]正法[/gold]3：再造成1次伤害。 |
| 疾如雷电 | 罕见 | 0 | 攻击 | 造成{Damage:diff()}点伤害。[gold]时机[/gold]3：额外造成{Bonus:diff()}点伤害。 |
| 量刑定罪 | 罕见 | 0 | 攻击 | 造成{Damage:diff()}点伤害。本场战斗每触发过1次[gold]正法[/gold]效果，此牌额外攻击1次。 |
| 怒雷轰鸣 | 罕见 | 3 | 攻击 | 对所有敌人造成{Damage:diff()}点伤害。[gold]时机[/gold]2：本回合获得{Strength:diff()}点力量。 |
| 称量罪业 | 罕见 | 3 | 攻击 | 造成{Damage:diff()}点伤害。[gold]凭依[/gold]1。[gold]时机[/gold]1：额外[gold]凭依[/gold]{ExtraPossession:diff()}，然后消耗此牌。 |
| 灰烬之灵 | 稀有 | 2 | 攻击 | 造成{BaseDamage:diff()}点伤害，每层[gold]凭依[/gold]额外造成{PerPossession:diff()}点（当前{CalculatedDamage:diff()}）。消耗全部[gold]凭依[/gold]。 |
| 最终判决 | 稀有 | 3 | 攻击 | 造成{Damage:diff()}点伤害。如果[gold]凭依[/gold]至少{Threshold:diff()}层，此牌耗能减少1点。 |
| 审判雷鸣 | 稀有 | 2 | 攻击 | 造成{Damage:diff()}点伤害。力量在此牌上发挥{Multiplier:diff()}倍效果。 |
| 雷霆万钧 | 稀有 | 5 | 攻击 | 造成{Damage:diff()}点伤害3次。 |

## 技能（36）

| 卡牌 | 稀有度 | 费用 | 类型 | 效果 |
|---|---|---|---|---|
| 大局为重 | 普通 | 1 | 技能 | 获得{Block:diff()}点格挡。[gold]时机[/gold]1：再获得{ExtraBlock:diff()}点格挡。[gold]时机[/gold]3：下回合获得{NextBlock:diff()}点格挡。 |
| 蓄电突袭 | 普通 | 0 | 技能 | 本回合获得2点力量。 |
| 把控全局 | 普通 | 1 | 技能 | 抽{Cards:diff()}张牌。[gold]时机[/gold]3：额外抽1张。 |
| 风纪宣告 | 普通 | 1 | 技能 | 抽{Cards:diff()}张牌。[gold]凭依[/gold]1。 |
| 风纪巡守 | 普通 | 0 | 技能 | 获得{Block:diff()}点格挡。[gold]时机[/gold]1：将此牌返回手牌。 |
| 履行责任 | 普通 | 1 | 技能 | [gold]凭依[/gold]{Possession:diff()}。 |
| 天网恢恢 | 普通 | 0 | 技能 | 抽{Cards:diff()}张牌。[gold]正法[/gold]2：额外抽2张牌，然后丢弃1张。 |
| 严阵以待 | 普通 | 0 | 技能 | 本回合获得{Strength:diff()}点力量。将此牌的1张复制品加入抽牌堆。 |
| 例行巡逻 | 普通 | 0 | 技能 | 获得{Block:diff()}点格挡。抽{Cards:diff()}张牌。 |
| 按部就班 | 普通 | 0 | 技能 | 抽{Cards:diff()}张牌，丢弃1张牌。 |
| 森严戒备 | 普通 | 1 | 技能 | 获得{Block:diff()}点格挡。[gold]时机[/gold]2：再获得{ExtraBlock:diff()}点格挡。 |
| 抛出引饵 | 普通 | 1 | 技能 | 给予2层虚弱。[gold]时机[/gold]2,4：获得{Strength:diff()}点力量。 |
| 尽在掌握 | 罕见 | 2 | 技能 | [gold]凭依[/gold]{Possession:diff()}。[gold]正法[/gold]2：额外获得{Bonus:diff()}层[gold]凭依[/gold]。 |
| 果敢决策 | 罕见 | 0 | 技能 | 将[gold]时机[/gold]重置为1。从抽牌堆选择{Cards:diff()}张牌加入手牌。 |
| 案情简报 | 罕见 | 1 | 技能 | 抽{Cards:diff()}张牌。将{ReturnCards:diff()}张手牌放到抽牌堆顶部。[gold]凭依[/gold]1。 |
| 略施巧计 | 罕见 | 2 | 技能 | 下回合获得{Energy:diff()}点能量，抽{Cards:diff()}张牌。[gold]时机[/gold]3：改为立即触发此效果，然后消耗此牌。 |
| 天罗地网 | 罕见 | 1 | 技能 | 消耗1张手牌。抽{Cards:diff()}张牌。获得{Block:diff()}点格挡。 |
| 蛛丝马迹 | 罕见 | 1 | 技能 | 选择至多3张手牌消耗。其费用之和每有{PerPossession:diff()}点，获得1层[gold]凭依[/gold]。每消耗1张，获得1点力量。 |
| 宿命轮回 | 罕见 | 1 | 技能 | 获得{Block:diff()}点格挡。下一次[gold]时机[/gold]效果触发两次。 |
| 点到为止 | 罕见 | 1 | 技能 | 失去1点力量。获得{Energy:diff()}点能量。将此牌置于抽牌堆底端。 |
| 明察秋毫 | 罕见 | 1 | 技能 | 获得{Block:diff()}点格挡。本回合[gold]时机[/gold]不会因任何效果增加或减少。 |
| 流星赶月 | 罕见 | 1 | 技能 | 获得{Block:diff()}点格挡。额外获得1层[gold]时机[/gold]。 |
| 秉烛照夜 | 罕见 | 2 | 技能 | 获得{Block:diff()}点格挡。抽{Cards:diff()}张牌。[gold]正法[/gold]3：给予全体敌人{Weak:diff()}层虚弱。 |
| 不怒自威 | 罕见 | 0 | 技能 | 将[gold]时机[/gold]重置为1，获得{Strength:diff()}点力量。每因此减少1层时机，恢复{Heal:diff()}点生命。 |
| 怒发冲冠 | 罕见 | 1 | 技能 | [gold]凭依[/gold]{Possession:diff()}。下次进入额外回合时，本回合失去{StrengthLoss:diff()}点力量，并失去{EnergyLoss:diff()}点能量。 |
| 先贤智慧 | 罕见 | 2 | 技能 | [gold]凭依[/gold]{Possession:diff()}。 |
| 敏锐直觉 | 罕见 | 1 | 技能 | 获得{Block:diff()}点格挡。[gold]时机[/gold]2：获得1层缓冲，然后消耗此牌。[gold]时机[/gold]4：额外打出此牌1次。 |
| 跋灵祝佑 | 罕见 | 0 | 技能 | [gold]凭依[/gold]1。[gold]时机[/gold]4：将1张此牌的复制品加入弃牌堆。 |
| 跋灵庇护 | 罕见 | 1 | 技能 | 获得{Block:diff()}点格挡。每有{PerVulnerable:diff()}层[gold]凭依[/gold]，给予所有敌人1层易伤。 |
| 不动如山 | 罕见 | 2 | 技能 | 获得{Block:diff()}点格挡。本回合若[gold]时机[/gold]没有下降，则在回合结束时再获得{EndBlock:diff()}点格挡。 |
| 研习技巧 | 罕见 | 1 | 技能 | 抽{Cards:diff()}张牌。[gold]时机[/gold]1,3：丢弃其中所有费用为0的牌。[gold]时机[/gold]2,4：丢弃其中所有费用不为0的牌。 |
| 万全准备 | 稀有 | 0 | 技能 | 选择抽牌堆中最多{MaxCards:diff()}张牌消耗。每消耗{PerPossession:diff()}张，[gold]凭依[/gold]1。 |
| 无我入定 | 稀有 | X | 技能 | [gold]凭依[/gold]X。{IfUpgraded:show:\|结束你的回合。} |
| 秘仪加护 | 稀有 | 1 | 技能 | 消耗全部[gold]凭依[/gold]。每消耗1层，获得{PerStrength:diff()}点力量。 |
| 运筹帷幄 | 稀有 | 3 | 技能 | 获得1层无实体。失去2层[gold]凭依[/gold]。 |
| 岿然不动 | 稀有 | 2 | 技能 | 获得{Block:diff()}点格挡，给予所有敌人{Weak:diff()}层虚弱。下回合开始时，将[gold]时机[/gold]变为4。 |

## 能力（19）

| 卡牌 | 稀有度 | 费用 | 类型 | 效果 |
|---|---|---|---|---|
| 审判威严 | 罕见 | 1 | 能力 | 回合结束时，每层[gold]凭依[/gold]使你获得{Guard:diff()}点格挡。 |
| 雷厉风行 | 罕见 | 1 | 能力 | 每次触发[gold]时机[/gold]效果，本回合获得{Dexterity:diff()}点敏捷。 |
| 缉拿归案 | 稀有 | 1 | 能力 | 回合结束时，如果[gold]时机[/gold]为1，获得{Guard:diff()}点格挡，[gold]凭依[/gold]{Possession:diff()}。 |
| 断罪余威 | 稀有 | 3 | 能力 | 每累计失去3点力量，获得1点力量。 |
| 隐匿调查 | 稀有 | 2 | 能力 | 每累计触发{Every:diff()}次[gold]正法[/gold]效果，获得{Gain:diff()}层[gold]凭依[/gold]。 |
| 沙海行踪 | 稀有 | 3 | 能力 | 每回合开始时，如果有[gold]凭依[/gold]，消耗1层[gold]凭依[/gold]，获得1点能量。 |
| 生生流转 | 稀有 | 1 | 能力 | 每当[gold]时机[/gold]重置为1，抽{Cards:diff()}张牌。 |
| 全速追击 | 稀有 | 2 | 能力 | 每触发[gold]时机[/gold]效果，可以选择至多1张手牌消耗，然后抽等量的牌。 |
| 循序渐进 | 稀有 | 1 | 能力 | 触发[gold]时机[/gold]效果时，若本次[gold]时机[/gold]值大于上一次触发时的[gold]时机[/gold]值，抽1张牌。 |
| 铁面无私 | 稀有 | 1 | 能力 | 回合结束时，如果本回合[gold]时机[/gold]没有下降，获得{Guard:diff()}点格挡，然后将[gold]时机[/gold]重置为1。 |
| 震慑示意 | 稀有 | 2 | 能力 | 每触发一次[gold]正法[/gold]效果，抽{Cards:diff()}张牌。 |
| 审判形态 | 稀有 | 3 | 能力 | 回合结束时，剩余手牌费用之和每有3点，获得1层[gold]凭依[/gold]。 |
| 守诺无悔 | 稀有 | 2 | 能力 | 每触发[gold]时机[/gold]效果，抽1张牌，丢弃1张牌。 |
| 电光石火 | 稀有 | 1 | 能力 | {IfUpgraded:show:凭依2。\|}每回合开始时，如果[gold]凭依[/gold]至少5层，将其减少到4。每失去1层，抽1张牌，本回合获得1点力量。 |
| 明正典刑 | 稀有 | 1 | 能力 | 回合结束时，恢复等同当前[gold]时机[/gold]值的生命值，然后失去等量格挡。 |
| 灵性感知 | 稀有 | 2 | 能力 | 每回合第一次触发[gold]时机[/gold]效果时，将该牌带有虚无的复制品加入手牌。 |
| 纪律严明 | 稀有 | 2 | 能力 | 每回合一次，[gold]时机[/gold]为1时，抽1张牌，然后[gold]时机[/gold]增加1。 |
| 雷霆手段 | 稀有 | 2 | 能力 | 每回合第一次触发卡牌[gold]时机[/gold]效果时，恢复3点生命值。 |
| 一以贯之 | 稀有 | 1 | 能力 | 带有“[gold]时机[/gold]1”记述的卡牌打出时不会增加[gold]时机[/gold]，包括此牌自身。 |

## 先古强化（2）

| 卡牌 | 稀有度 | 费用 | 类型 | 效果 |
|---|---|---|---|---|
| 交错之魂 | 先古 | 0 | 攻击 | 造成{Damage:diff()}点伤害。[gold]时机[/gold]1：抽{Cards:diff()}张牌。[gold]时机[/gold]2：获得{Block:diff()}点格挡。[gold]时机[/gold]3：攻击前给予{Vulnerable:diff()}层易伤。[gold]时机[/gold]4：获得{Energy:diff()}点能量。 |
| 神圣裁断 | 先古 | 2 | 能力 | 每回合[gold]时机[/gold]第一次为4时，获得1点能量。 |
