using System;
using System.Linq;
using UnityEngine;
using static ShipDefines;

[Serializable]
public class PlayerStatsAlteration
{
    public AlterationType behavior = AlterationType.Addition;
    public StatType stat = StatType.BaseSpeed;
    public ScaleType scale = ScaleType.Constant;
    public float value = 0;
    public bool reverse = false;
    public ModifierDefines.Property GetRelatedProperty()
    {
        switch (stat)
        {
            case StatType.BaseSpeed:
                return ModifierDefines.Property.incoming_base_speed_percentage;
            case StatType.BoostSpeed:
                return ModifierDefines.Property.incoming_boost_speed_percentage;
            case StatType.FillGas:
            case StatType.GasAbsolute:
                return ModifierDefines.Property.incoming_gas_percentage;
        }
        return ModifierDefines.Property.total;
    }
    public float GetEffectiveChange(Racer player, float mult, bool onSelf)
    {
        float output = value * GetScale(player, scale, reverse) * mult;
        if (onSelf && GetRelatedProperty() < ModifierDefines.Property.total)
            return output * player.GetPropertyMultiplicative(GetRelatedProperty());
        return output;
    }
    public void ApplyToStat(ref float stat, float value)
    {
        switch (behavior)
        {
            case AlterationType.Addition:
                stat += value;
                break;
            case AlterationType.Multiply:
                stat *= Mathf.Abs(value);
                break;
            case AlterationType.Divide:
                stat /= Mathf.Abs(value);
                break;
            case AlterationType.Min:
                stat = Mathf.Min(stat, value);
                break;
            case AlterationType.Max:
                stat = Mathf.Max(stat, value);
                break;

        }
    }
    public virtual bool CanAffectRacer(Racer target)
    {
        return target != null;
    }
    public virtual void GiveToPlayer(Racer caster, Racer target, Ability source, float mult, int repeats)
    {
        bool self = caster == target;
        float oldSpeed = Mathf.Min(RaceDefines.maxSpeed, target.stats.realSpeed);

        if (target == caster)
        {
            if (stat == StatType.BaseSpeed
                || stat == StatType.BoostSpeed
                || stat == StatType.TotalSpeed)
            {
                mult *= caster.GetPropertyMultiplicative(ModifierDefines.Property.incoming_speed_total);
                if (source.data.classification == ItemDefines.PartType.wheel)
                    mult *= caster.GetPropertyMultiplicative(ModifierDefines.Property.incoming_speed_wheels);
                else if (source.data.classification == ItemDefines.PartType.engine)
                    mult *= caster.GetPropertyMultiplicative(ModifierDefines.Property.incoming_speed_engines);
                else if (source.data.classification == ItemDefines.PartType.nitro)
                    mult *= caster.GetPropertyMultiplicative(ModifierDefines.Property.incoming_speed_nitro);
            }
            if (stat == StatType.BaseSpeed)
                mult *= caster.GetPropertyMultiplicative(ModifierDefines.Property.incoming_base_speed_percentage);
            if (stat == StatType.BoostSpeed)
                mult *= caster.GetPropertyMultiplicative(ModifierDefines.Property.incoming_boost_speed_percentage);
        }
        else
        {
            mult *= target.GetPropertyMultiplicative(ModifierDefines.Property.effect_resistance);
            if (stat == StatType.BaseSpeed || stat == StatType.BoostSpeed || stat == StatType.TotalSpeed)
            {
                mult *= target.GetPropertyMultiplicative(ModifierDefines.Property.speed_resistance);
            }
        }

        switch (stat)
        {
            case StatType.BaseSpeed:
                oldSpeed = target.stats.baseSpeed;
                ApplyToStat(ref target.stats.baseSpeed, GetEffectiveChange(caster, mult, self));
                target.stats.SetDirty();
                source.RegisterGrantedSpeed(target.stats.baseSpeed - oldSpeed);
                break;
            case StatType.BoostSpeed:
                oldSpeed = target.stats.boosterSpeed;
                ApplyToStat(ref target.stats.boosterSpeed, GetEffectiveChange(caster, mult, self));
                target.stats.SetDirty();
                source.RegisterGrantedSpeed(target.stats.boosterSpeed - oldSpeed);
                break;
            case StatType.TotalSpeed:
                float efCh = GetEffectiveChange(caster, mult, self);
                ApplyToStat(ref target.stats.alteredSpeed, efCh);
                target.stats.SetDirty();
                source.RegisterGrantedSpeed(efCh);
                break;
            case StatType.SpeedSteal:
                if (target == caster || target.GetState(ModifierDefines.State.VampImmune)) return;
                float stolen = GetEffectiveChange(caster, mult, self);
                float maxSpeed = Mathf.Min(stolen, target.stats.realSpeed / 2);
                ApplyToStat(ref target.stats.alteredSpeed, -maxSpeed);
                ApplyToStat(ref caster.stats.alteredSpeed, maxSpeed);
                caster.stats.SetDirty();
                target.stats.SetDirty();
                source.RegisterGrantedSpeed(maxSpeed);
                break;
            case StatType.FillGas:
            case StatType.GasAbsolute:
                float gasGiven = GetEffectiveChange(caster, mult, self);
                target.abilities.fuel.GiveValue(gasGiven, stat == StatType.GasAbsolute || target.GetState(ModifierDefines.State.CanOvergas));
                source.RegisterGrantedFuel(gasGiven);
                break;
            case StatType.RefundGasCost:
                float gasRefunded = GetEffectiveChange(caster, mult, self) * source.GetFuelCost();
                target.abilities.fuel.GiveValue(gasRefunded);
                source.RegisterGrantedFuel(gasRefunded);
                break;
            case StatType.GrantUse:
                source.RefreshUses(GetEffectiveChange(caster, mult, self));
                break;
            case StatType.GrantUseOwnPart:
                float change = GetEffectiveChange(caster, mult, self);
                foreach (var a in source.caster.abilities.GetAbilitiesCorrespondingToPart(source.part))
                {
                    a.RefreshUses(change);
                }
                break;
            case StatType.RefreshCooldowns:
            case StatType.RefreshNitros:
            case StatType.RefreshEngines:
            case StatType.RefreshGadgets:
            case StatType.RefreshOwnPart:
            case StatType.RefreshSelf:
            case StatType.RefreshAdjecent:
            case StatType.RefreshAdjecentGadgets:
            case StatType.RefreshAdjecentNitros:
            case StatType.RefreshAdjecentActives:
                float CD = GetEffectiveChange(caster, mult, self);

                var valid = stat == StatType.RefreshSelf ? new Ability[] { source } :
                    stat == StatType.RefreshOwnPart ? source.caster.abilities.GetAbilitiesCorrespondingToPart(source.part) :
                    stat == StatType.RefreshCooldowns ? target.abilities.GetAbilities() :
                    stat == StatType.RefreshAdjecent ? source.part.GetNeighboringParts().SelectMany(part => caster.abilities.GetAbilitiesCorrespondingToPart(part)) :
                    stat == StatType.RefreshAdjecentGadgets ? source.part.GetNeighboringParts().Where(p => p.scriptable.partType == ItemDefines.PartType.gadget).SelectMany(part => caster.abilities.GetAbilitiesCorrespondingToPart(part)) :
                    stat == StatType.RefreshAdjecentNitros ? source.part.GetNeighboringParts().Where(p => p.scriptable.partType == ItemDefines.PartType.nitro).SelectMany(part => caster.abilities.GetAbilitiesCorrespondingToPart(part)) :
                    stat == StatType.RefreshAdjecentActives ? source.part.GetNeighboringParts().Where(p => p.scriptable.abilities.Any(a => a.function == PartEvent.OnActivated)).SelectMany(part => caster.abilities.GetAbilitiesCorrespondingToPart(part)) :
                    target.abilities.GetAbilityByType(stat == StatType.RefreshNitros ? ItemDefines.PartType.nitro :
                    stat == StatType.RefreshGadgets ? ItemDefines.PartType.gadget : ItemDefines.PartType.engine);

                foreach (var ab in valid)
                {
                    if (CD > 0)
                        ab.Shorten(CD);
                    else
                        ab.Extend(CD);
                }
                break;
            case StatType.UseAgain:
                float uses = repeats==0 ?  GetEffectiveChange(caster, mult, self) : 0;
                for (int i = 0; i < uses; i++)
                {
                    if (uses - i > 1 || UnityEngine.Random.value < uses - 1)
                    {
                        source.Activate(PartEvent.OnActivated, repeats+1);
                    }
                }

                break;
        }
    }
}


[Serializable]
public class ConditionalPartAltetration : PlayerStatsAlteration
{
    public RaceDefines.AbilityTarget effectSource, effectTarget;
    public PartCondition condition;
    public float conditionCheck;

    public override bool CanAffectRacer(Racer target)
    {
        return base.CanAffectRacer(target) && RacerMeetsCondition(target, condition, conditionCheck);
    }
    public override void GiveToPlayer(Racer caster, Racer target, Ability source, float mult, int repeats)
    {
        base.GiveToPlayer(caster, target, source, mult, repeats);
    }

}