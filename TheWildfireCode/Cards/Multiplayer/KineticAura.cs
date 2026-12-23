using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Platform.Null;
using TheWildfire.TheWildfireCode.Cards;
using TheWildfire.TheWildfireCode.Cards.Variables;
using TheWildfire.TheWildfireCode.Character;
using TheWildfire.TheWildfireCode.Firepower;
using TheWildfire.TheWildfireCode.Powers;

namespace TheWildfire.TheWildfireCode.Cards.Multiplayer;

public class KineticAura() : TheWildfireCard(0,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.AllAllies)
{
    private List<LocString> _responses = new List<LocString>();
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new ExertVar(6),
        new CalculationBaseVar(0),
        new CalculationExtraVar(1),
        new CalculatedVar("Vigor").WithMultiplier(Calc)];
    
    protected override HashSet<CardTag> CanonicalTags
    {
        get => new HashSet<CardTag>() { WildfireKeywords.ExertTag };
    }
    
    public override CardMultiplayerConstraint MultiplayerConstraint
    {
        get => CardMultiplayerConstraint.MultiplayerOnly;
    }
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<VigorPower>()];
    
    private static decimal Calc(CardModel card, Creature? arg2)
    {
        if (card is not TheWildfireCard)
            return 0;
        TheWildfireCard thisCard = (TheWildfireCard) card;
        return thisCard.ResolveExert();
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState == null)
            return;
        await CreatureCmd.TriggerAnim(this.Owner.Creature, "Cast", this.Owner.Character.CastAnimDelay);
        int exert = ResolveExert();
        bool fullExert = false;
        await PowerCmd.Apply<VigorPower>(choiceContext, CombatState.PlayerCreatures,
            ((CalculatedVar)DynamicVars["Vigor"]).Calculate(null), Owner.Creature, this);
        if (exert >= DynamicVars["Exert"].IntValue)
            fullExert = true;
        await FirepowerController.Exert(choiceContext, exert, Owner, fullExert, play);
        if (exert == 0 || !play.IsLastInSeries)
            return;
        if (!_responses.Any())
        {
            GenerateCharacterResponseList();
        }
        if (_responses.Any())
        {
            int index = Random.Shared.Next(_responses.Count);
            LocString response = _responses[index];
            if (Owner.Character is Character.TheWildfire && !TheWildfireConfig.SilenceBanter)
                TalkCmd.Play(response, Owner.Creature, VfxColor.Purple, WildfireKeywords.WildfireLessLong);
            _responses.RemoveAt(index);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Exert"].UpgradeValueBy(4);
    }

    private void GenerateCharacterResponseList()
    {
        if (CombatState == null)
        {
            _responses.Add(new LocString("combat_messages", "WILDFIRE_AURA_BANTER.default"));
            return;
        }
        foreach (CharacterModel character in CombatState.Players.Where(p => p != Owner).Select(c => c.Character).Distinct())
        {
            LocString? banter = LocString.GetIfExists("combat_messages", "WILDFIRE_AURA_BANTER." + character.Id.Entry);
            if (banter != null)
                _responses.Add(banter);
        }
        _responses.Add(new LocString("combat_messages", "WILDFIRE_AURA_BANTER.default"));
    }
}