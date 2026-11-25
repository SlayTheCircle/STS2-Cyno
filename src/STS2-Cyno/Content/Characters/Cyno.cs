using CynoMod.Content.Visuals;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Scaffolding.Visuals.StateMachine;
using System.Collections.Generic;
using Godot;
using MegaCrit.Sts2.Core.Animation;
using STS2RitsuLib.Interop.AutoRegistration;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using CynoMod.Content.CardPools;
using CynoMod.Content.Cards;
using CynoMod.Content.PotionPools;
using CynoMod.Content.RelicPools;
using CynoMod.Content.Relics;

namespace CynoMod.Content.Characters;

/// <summary>
/// 赛诺角色；自有资产由 CynoCharacterAssets 注册，战斗姿态使用独立动画状态机。
/// </summary>
[RegisterCharacter]
public sealed class Cyno : CharacterModel, IModCreatureCombatAnimationStateMachineFactory
{
    public override Color NameColor => CynoTheme.Primary;

    public override CharacterGender Gender => CharacterGender.Masculine;

    // 角色门控由世界线第一章的 RequireEpoch 维护。
    protected override CharacterModel? UnlocksAfterRunAs => null;

    public override int StartingHp => 80;

    public override int StartingGold => 99;

    public override CardPoolModel CardPool => ModelDb.CardPool<CynoCardPool>();

    public override RelicPoolModel RelicPool => ModelDb.RelicPool<CynoRelicPool>();

    public override PotionPoolModel PotionPool => ModelDb.PotionPool<CynoPotionPool>();

    public override IEnumerable<CardModel> StartingDeck => new CardModel[]
    {
        ModelDb.Card<CynoStrike>(),
        ModelDb.Card<CynoStrike>(),
        ModelDb.Card<CynoStrike>(),
        ModelDb.Card<CynoStrike>(),
        ModelDb.Card<CynoDefend>(),
        ModelDb.Card<CynoDefend>(),
        ModelDb.Card<CynoDefend>(),
        ModelDb.Card<CynoDefend>(),
        ModelDb.Card<SeizeTheMoment>(),
        ModelDb.Card<SummaryJustice>(),
    };

    public override IReadOnlyList<RelicModel> StartingRelics => new RelicModel[] { ModelDb.Relic<IncompleteSpirit>() };

    public override float AttackAnimDelay => 0.15f;

    public override float CastAnimDelay => 0.4f;

    public override Color EnergyLabelOutlineColor => CynoTheme.Outline;

    public override Color DialogueColor => CynoTheme.Ink;

    public override Color MapDrawingColor => CynoTheme.Ink;

    public override Color RemoteTargetingLineColor => CynoTheme.Primary;

    public override Color RemoteTargetingLineOutline => CynoTheme.Outline;

    public override string CharacterSelectSfx => CynoCharacterAssets.SelectionSfx;

    // 原稿没有音频，转场使用原版通用擦拭反馈。
    public override string CharacterTransitionSfx => "event:/sfx/ui/wipe_ironclad";

#if !MOD_GAME_0107_1
    // 0.107.1 无此虚属性,其 GenerateAnimator 硬编码的默认映射与本覆写逐项相同,省略即等价。
    protected override List<(AnimState, string)> AnimationStates => new List<(AnimState, string)>
    {
        (new AnimState("attack"), "Attack"),
        (new AnimState("hurt"), "Hit"),
        (new AnimState("cast"), "Cast"),
    };
#endif

    public override List<string> GetArchitectAttackVfx()
    {
        return new List<string> { "vfx/vfx_attack_slash", "vfx/vfx_heavy_blunt", "vfx/vfx_bloody_impact" };
    }
    public ModAnimStateMachine TryCreateCombatAnimationStateMachine(Node visualsRoot)
        => CynoCombatVisuals.Create(visualsRoot);
}
