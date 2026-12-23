using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace TheWildfire.TheWildfireCode.Powers;

public class FireWalkPower : TheWildfirePower, IHasSecondAmount
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("increment", 10)];
    
    protected override object InitInternalData() => new Data();

    public override int DisplayAmount => GetInternalData<Data>().FirepowerSpent;

    public override async Task AfterExert(PlayerChoiceContext choiceContext, int amount, Player exerter, bool fullExert)
    {
        if (exerter.Creature != Owner)
            return;
        int firepower = GetInternalData<Data>().FirepowerSpent;
        int check = DynamicVars["increment"].IntValue;
        firepower += amount;
        for (int i = firepower; i >= check; i -= check)
        {
            Flash();
            await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
            firepower -= check;
        }
        GetInternalData<Data>().FirepowerSpent = firepower;
        InvokeDisplayAmountChanged();
    }
    
    public string GetSecondAmount()
    {
        return Amount.ToString();
    }

    public class Data
    {
        public int FirepowerSpent = 0;
    }
}