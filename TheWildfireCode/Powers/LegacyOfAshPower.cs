using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace TheWildfire.TheWildfireCode.Powers;

public class LegacyOfAshPower : TheWildfirePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];
    
    protected override object InitInternalData() => new Data();
    
    public override int DisplayAmount
    {
        get => Math.Max(0, Amount - GetInternalData<Data>().attacksExhausted);
    }

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        SetAttacksExhausted(CombatManager.Instance.History.Entries.OfType<CardExhaustedEntry>().Count(e => e.HappenedThisTurn(CombatState) && e.Card.Owner.Creature == Owner && e.Card.Type == CardType.Attack));
        return Task.CompletedTask;
    }

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (card.Owner.Creature == Owner && card.Type == CardType.Attack)
        {
            int count = GetInternalData<Data>().attacksExhausted + 1;
            SetAttacksExhausted(count);
            if (count <= Amount)
            {
                Flash();
                await CardCmd.AutoPlay(choiceContext, card, null);
            }
        }
    }
    
    public override Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner))
            return Task.CompletedTask;
        SetAttacksExhausted(0);
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public void SetAttacksExhausted(int value)
    {
        GetInternalData<Data>().attacksExhausted = value;
        InvokeDisplayAmountChanged();
    }
    
    public class Data
    {
        public int attacksExhausted;
    }
}