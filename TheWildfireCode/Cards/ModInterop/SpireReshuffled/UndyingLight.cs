using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using TheWildfire.TheWildfireCode.Cards;
using TheWildfire.TheWildfireCode.Cards.Basic;
using TheWildfire.TheWildfireCode.Cards.Variables;
using TheWildfire.TheWildfireCode.Firepower;
using TheWildfire.TheWildfireCode.Powers;

namespace TheWildfire.TheWildfireCode.Cards.ModInterop.SpireReshuffled;

public class UndyingLight : TheWildfireCard
{
    public UndyingLight() : base(1,
        CardType.Skill, CardRarity.Ancient,
        TargetType.Self)
    {
        var reshuffledType = AccessTools.TypeByName("ReshuffledSpire.ReshuffledSpireCode.Extensions.AncientVariantExtension");
        if (reshuffledType != null)
        {
            var addMethod = AccessTools.DeclaredMethod(reshuffledType, "RegisterAncientVariant");
            addMethod.Invoke(null,
            [
                ModelDb.GetId<EternalTorch>(),ModelDb.GetId<UndyingLight>()
            ]);
        }
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(12, ValueProp.Move), new IgniteVar(8), new PowerVar<FreeExertPower>(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..AddReshuffledSpire(),HoverTipFactory.Static(WildfireKeywords.Firepower)];
    public override bool GainsBlock => true;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardBlock(this, play);
        await FirepowerController.Ignite(choiceContext, DynamicVars["Ignite"].IntValue, Owner);
        await CommonActions.ApplySelf<FreeExertPower>(choiceContext, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(6);
        DynamicVars["Ignite"].UpgradeValueBy(4);
    }
}