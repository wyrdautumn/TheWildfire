using BaseLib.Hooks;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using TheWildfire.TheWildfireCode.Cards;
using TheWildfire.TheWildfireCode.Firepower;

namespace TheWildfire.TheWildfireCode.Powers;

public class FurnaceFormPower : TheWildfirePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    protected override object InitInternalData() => new Data();
    
    public override IEnumerable<HealthBarForecastSegment> GetHealthBarForecastSegments(HealthBarForecastContext context)
    {
        int firepower = 0;
        if (Owner.Player != null && Owner.Player.PlayerCombatState != null)
            firepower = FirepowerController.Firepower.Get(Owner.Player.PlayerCombatState);
        return [new HealthBarForecastSegment(firepower, Color.FromHtml("#7a37a8"), HealthBarForecastDirection.FromLeft, 0, null, null, HealthBarForecastLeftOriginLayout.OverlapFromOrigin, 0, false)];
    }
    
    public override async Task AfterEnergyReset(Player player)
    {
        if (player.Creature == Owner)
            await FirepowerController.Ignite(new BlockingPlayerChoiceContext(), Amount, player);
    }

    public override decimal ModifyHpLostBeforeOsty(Creature target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, DamagePreviewTiming timing)
    {
        if (target != Owner || amount < 1 || Owner.Player == null || Owner.Player.PlayerCombatState == null || !props.IsPoweredAttack() || dealer == null)
            return amount;
        int firepower = FirepowerController.Firepower.Get(Owner.Player.PlayerCombatState);
        if (firepower <= 0)
            return amount;
        if (firepower >= amount)
        {
            GetInternalData<Data>().DamageAbsorbed.Add(dealer, amount); 
            return 0;
        }
        GetInternalData<Data>().DamageAbsorbed.Add(dealer, firepower);
        return amount - firepower;
    }

    public override async Task AfterModifyingHpLostBeforeOsty()
    {
        Flash();
        foreach (KeyValuePair<Creature, decimal> target in GetInternalData<Data>().DamageAbsorbed)
        {
            NCombatRoom? instance = NCombatRoom.Instance;
            if (instance != null)
                instance.CombatVfxContainer.AddChildSafely(NGroundFireVfx.Create(Owner,
                    VfxColor.Purple));
            SfxCmd.Play("event:/sfx/characters/attack_fire");
            await CreatureCmd.Damage(new BlockingPlayerChoiceContext(), target.Key, target.Value, ValueProp.Unpowered, null, null);
            if (Owner.Player != null)
                await FirepowerController.Exert(new BlockingPlayerChoiceContext(), (int) target.Value, Owner.Player, false, null);
        }
        GetInternalData<Data>().DamageAbsorbed.Clear();
    }
    
    public class Data
    {
        public readonly Dictionary<Creature, decimal> DamageAbsorbed = new ();
    }
}