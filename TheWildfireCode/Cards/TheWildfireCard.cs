using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Context;
using TheWildfire.TheWildfireCode.Character;
using TheWildfire.TheWildfireCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using TheWildfire.TheWildfireCode.Cards.ModInterop.AncientsAwakened;
using TheWildfire.TheWildfireCode.Cards.Status;
using TheWildfire.TheWildfireCode.Firepower;
using TheWildfire.TheWildfireCode.Powers;

namespace TheWildfire.TheWildfireCode.Cards;

[Pool(typeof(TheWildfireCardPool))]
public abstract class TheWildfireCard(int cost, CardType type, CardRarity rarity, TargetType target, bool library = true, bool auto = true) :
    CustomCardModel(cost, type, rarity, target, library, auto), IFirepowerListener
{
    //Image size:
    //Normal art: 1000x760 (Using 500x380 should also work, it will simply be scaled.)
    //Full art: 606x852
    public override string CustomPortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();

    //Smaller variants of card images for efficiency:
    //Smaller variant of fullart: 250x350
    //Smaller variant of normalart: 250x190

    //Uses card_portraits/card_name.png as image path. These should be smaller images.
    public override string PortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
    public override string BetaPortraitPath => $"beta/{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();

    public int ResolveExert()
    {
        if (Owner.PlayerCombatState == null)
            return 0;
        int fire = FirepowerController.Firepower.Get(Owner.PlayerCombatState);
        int exert = DynamicVars["Exert"].IntValue;
        if (Owner.HasPower<OverdrivePower>() || fire > exert || (TemporaryStarCost != null && TemporaryStarCost.Cost == 0))
        {
            return exert;
        }
        return fire;
    }

    public int ResolveExertAll()
    {
        if (Owner.PlayerCombatState == null)
            return 0;
        int fire = FirepowerController.Firepower.Get(Owner.PlayerCombatState);
        return fire;
    }
    
    public virtual Task AfterIgnite(PlayerChoiceContext choiceContext, int amount, Player igniter) => Task.CompletedTask;

    public virtual Task AfterScorch(PlayerChoiceContext choiceContext, int amount, Player scorcher) => Task.CompletedTask;

    public virtual Task AfterExert(PlayerChoiceContext choiceContext, int amount, Player exerter, bool fullExert)  => Task.CompletedTask;
    
    public virtual Task AfterBurnStatusTrigger(PlayerChoiceContext choiceContext, Player burnee)  => Task.CompletedTask;
    public virtual Task AfterOverheatDamage(PlayerChoiceContext choiceContext, int damage, int damageMitigated,
        Player overheater) => Task.CompletedTask;
    public virtual Task FlowAchieved(PlayerChoiceContext choiceContext, Player achiever, CardType type) => Task.CompletedTask;

    protected IHoverTip GenerateAfterburnTooltip()
    {
        CardModel preview = (CardModel) ModelDb.Card<Afterburn>().MutableClone();
        if (DynamicVars.ContainsKey("Afterburn"))
            preview.DynamicVars.Damage.BaseValue = DynamicVars["Afterburn"].BaseValue;
        if (this is KineticStrike || (IsInCombat && Owner.HasPower<AfterburnDrawPower>()))
        {
            preview.DynamicVars.CalculationBase.UpgradeValueBy(1);
            preview.DynamicVars.RecalculateForUpgradeOrEnchant();
            preview.UpdateDynamicVarPreview(CardPreviewMode.Normal, null, preview.DynamicVars);
        }
        return HoverTipFactory.FromCard(preview);
    }
    
    protected IEnumerable<IHoverTip> AddAncientsAwakened()
    {
        if (!IsInCombat)
        {
            yield return HoverTipFactory.Static(WildfireKeywords.AncientsAwakened);
        }
    }
    
    protected IEnumerable<IHoverTip> AddHeroExpansion()
    {
        if (!IsInCombat)
        {
            yield return HoverTipFactory.Static(WildfireKeywords.HeroExpansion);
        }
    }
    
    protected IEnumerable<IHoverTip> AddReshuffledSpire()
    {
        if (!IsInCombat)
        {
            yield return HoverTipFactory.Static(WildfireKeywords.ReshuffledSpire);
        }
    }
}