using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Built In Modifier", menuName = "Abilities/Effects/Built In Modifier")]
public class BuiltinModifierSO : BaseEffectSo
{
    [Header("Duration")]
    public ModifierDefines.ExpireType expire = ModifierDefines.ExpireType.Time;
    public float duration = 1;
    #region Type
    public enum BuiltInModifierType
    {
        Stun = 0,
        Turbo = 1,
        Jammed = 2,
    }
    public BuiltInModifierType BuiltinType;
    public override bool ActivateOnRacer(Racer c, Racer t, Ability s, float m, int r)
    {
        bool _ = base.ActivateOnRacer(c, t, s, m,r);
        if (_ && s != null)
        {
            t.modifiers.Add(GetBuiltinModifier(s, t));
        }
        return _;
    }
    Modifier GetBuiltinModifier(Ability source, Racer t)
    {
        Modifier newModifier = null;
        switch (BuiltinType)
        {
            case BuiltInModifierType.Stun:
                newModifier = new Modifier(source.caster, t, 1)
                {
                    ModifierName = "Stun",
                    behavior = ModifierDefines.Behavior.IncreaseDuration,
                    visibility = ModifierDefines.Visibility.alerted,
                    expire = expire,
                    flag = ModifierDefines.Flag.Disable,
                    states = new List<ModifierDefines.State> { ModifierDefines.State.Stunned }
                };
                break;
            case BuiltInModifierType.Turbo:
                newModifier = new Modifier(source.caster, t, 1)
                {
                    ModifierName = "Turbo",
                    behavior = ModifierDefines.Behavior.Multiple,
                    expire = expire,
                    visibility = ModifierDefines.Visibility.hidden,
                    flag = ModifierDefines.Flag.Boost,
                    functions = new Dictionary<ShipDefines.PartEvent, ModifierDefines.ModifierAction>()
                    {
                         {
                             ShipDefines.PartEvent.OnActivated,
                                (Modifier self) =>
                                {
                                        self.SetProperty(ModifierDefines.Property.boost_speed_bonus, self.GetParameter("boost_speed"));
                                }
                         }
                     }
                };
                break;
            case BuiltInModifierType.Jammed:
                newModifier = new Modifier(source.caster, t, 1)
                {
                    ModifierName = "Jammed",
                    behavior = ModifierDefines.Behavior.IncreaseDuration,
                    visibility = ModifierDefines.Visibility.alerted,
                    expire = expire,
                    flag = ModifierDefines.Flag.Disable,
                    states = new List<ModifierDefines.State> { ModifierDefines.State.EnginesJammed }
                };
                break;

        }
        if (newModifier != null)
        {
            newModifier.Set(duration);
            foreach (ModifierParameter parain in vars)
            {
                newModifier.SetParameter(parain.name, parain.value);
            }
        }
        return newModifier;
    }
    #endregion
    #region Builtin ability variables
    [System.Serializable]
    public class ModifierParameter
    {
        public string name;
        public float value;

        public ModifierParameter(string name, float value)
        {
            this.name = name;
            this.value = value;
        }
    }
    public ModifierParameter[] vars;
    public float GetVarValue(string name, float def = 1)
    {
        foreach (ModifierParameter abv in vars)
        {
            if (abv.name == name)
            {
                return abv.value;
            }
        }
        return def;
    }
    private void OnValidate()
    {
        if (vars != null) return;
        switch (BuiltinType)
        {
            case BuiltInModifierType.Turbo:
                vars = new ModifierParameter[]
                {
                    new ModifierParameter("boost_speed", 1),

                };
                break;
            default:
                vars = new ModifierParameter[]
                {
                    new ModifierParameter("delete_this", 1),
                };
                break;
        }
    }
    #endregion
    public override string GetDescription()
    {
        string label = LanguageController.main.Translate("Abilities", "target_" + effectTarget)+" "+ LanguageController.main.Translate("Modifiers", "modifier_" + BuiltinType.ToString());
        label = label.Replace("%source%", LanguageController.main.Translate("Abilities", "source_" + effectSource));
        label += LanguageController.main.Translate("Modifiers", "Modifier Duration").Replace("%duration%", duration.ToString("F1"));
        return label;
    }
}
