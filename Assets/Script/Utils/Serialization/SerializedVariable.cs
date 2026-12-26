using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Variables
{
    [System.Serializable]
    public class Change
    {
        public enum Case
        {
            set,
            add,
            substract,
            min,
            max,
            multiply,
            divide
        }
        public string variableName;
        public float value;
        public Case change;
    }
    public class Variable
    {
        public bool incremental = false;
        float _value = 0;
        public Variable(float value, bool i)
        {
            SetFloatValue(value);
            incremental = i;
        }
        public Variable(SerializedVariable var)
        {
            SetFloatValue(var.value);
            incremental = var.incremental;
        }
        public Variable(float value)
        {
            SetFloatValue(value);
        }
        public Variable(bool value)
        {
            SetBoolValue(value);
        }
        public void SetBoolValue(bool nValue)
        {
            _value = nValue ? 1 : 0;
        }
        public bool GetBoolValue()
        {
            return _value > 0;
        }
        public void SetFloatValue(float nValue)
        {
            _value = nValue;
        }
        public float GetFloatValue()
        {
            return _value;
        }
        public void Change(Change.Case change, float amount)
        {
            switch (change)
            {
                case Variables.Change.Case.set:
                    if (!incremental)
                        _value = amount;
                    break;
                case Variables.Change.Case.min:
                    if (!incremental)
                        _value = Mathf.Min(_value, amount);
                    break;
                case Variables.Change.Case.max:
                    if (!incremental)
                        _value = Mathf.Max(_value, amount);
                    break;
                case Variables.Change.Case.add:
                    _value += amount;
                    break;
                case Variables.Change.Case.substract:
                    _value -= amount;
                    break;
                case Variables.Change.Case.multiply:
                    _value *= amount;
                    break;
                case Variables.Change.Case.divide:
                    _value /= amount;
                    break;
            }
        }
    }
    [System.Serializable]
    public class Condition
    {
        public enum Check
        {
            equal,
            less,
            lesseq,
            greater,
            greatereg,
            boolean,
        }
        public string variableName;
        public float value;
        public Check check;
        public bool ConditionMet(float original)
        {
            switch (check)
            {
                case Condition.Check.equal:
                    return original == value;
                case Condition.Check.boolean:
                    return original > 0;
                case Condition.Check.less:
                    return original < value;
                case Condition.Check.lesseq:
                    return original <= value;
                case Condition.Check.greater:
                    return original > value;
                case Condition.Check.greatereg:
                    return original >= value;
            }
            return true;
        }
    }
    public class VariableScope
    {
        #region Store Variables
        public Dictionary<string, Variable> scope = new Dictionary<string, Variable>();
        public bool HasVariable(string vName)
        {
            return (scope.ContainsKey(vName.ToLower()));
        }
        public Variable GetVariable(string vName)
        {
            vName = vName.ToLower();
            if (scope.ContainsKey(vName))
            {
                return scope[vName];
            }
            return SetVariable(vName, 0);
        }

        public Variable SetVariable(string vName, float nValue)
        {
            vName = vName.ToLower();
            Debug.Log("Set variable " + vName + " to " + nValue);
            if (scope.ContainsKey(vName))
            {
                scope[vName].SetFloatValue(nValue);
            }
            else
            {
                scope.Add(vName, new Variable(nValue));
            }
            OnVariableChange(vName);
            return scope[vName];
        }
        public Variable SetVariable(string vName, bool nValue)
        {
            vName = vName.ToLower();
            Debug.Log("Set variable " + vName + " to " + nValue);
            if (scope.ContainsKey(vName))
            {
                scope[vName].SetBoolValue(nValue);
            }
            else
            {
                scope.Add(vName, new Variable(nValue));
            }
            OnVariableChange(vName);
            return scope[vName];
        }
        protected virtual void OnVariableChange(string variable)
        {
        }

        public void Apply(VariableScope temp)
        {
            if (temp == null)
                return;
            foreach (KeyValuePair<string, Variable> num in temp.scope)
            {
                SetVariable(num.Key, num.Value.GetFloatValue());
            }
        }
        #endregion
        #region Set Variables
        public void Apply(Change[] changes)
        {
            if (changes == null || changes.Length == 0)
                return;
            foreach (Change num in changes)
            {
                Apply(num);
            }
        }
        public void Apply(Change change)
        {
            ChangeVariable(change.variableName.ToLower(), change.change, change.value);
        }
        public virtual void ChangeVariable(string variableName, Change.Case change, float value)
        {
            string vNameLower = variableName.ToLower();
            Debug.Log($"[Variable] Change variable {vNameLower} to {change} {value}");
            GetVariable(vNameLower).Change(change, value);
            OnVariableChange(vNameLower);
        }
        #endregion
        #region Conditions
        public virtual bool ConditionMet(Condition c)
        {
            return c.ConditionMet(GetVariable(c.variableName).GetFloatValue());
        }
        public bool AllConditionsMet(Condition[] cs)
        {
            if (cs != null && cs.Length > 0)
                return cs.All(c => ConditionMet(c));
            return true;
        }
        #endregion
        public string OutputDebugData()
        {
            string output = "";
            foreach (var kvp in scope)
            {
                if (output.Length > 0) output += "<br>";
                output += $"Variable ({kvp.Key}) at {kvp.Value.GetFloatValue()}";
            }
            return output;
        }
        public void ClearVars()
        {
            scope.Clear();
        }
    }
    [Serializable]
    public class VariableScopeSerializable
    {
        public SerializedVariable[] scope;
        public VariableScopeSerializable(VariableScope original)
        {
            List<SerializedVariable> serializedVars = new();
            foreach (var variable in original.scope)
            {
                serializedVars.Add(new SerializedVariable(variable.Key, variable.Value));
            }
            scope = serializedVars.ToArray();
        }
        public virtual void Deserialize(VariableScope data)
        {
            foreach (var v in scope)
            {
                if (!data.scope.ContainsKey(v.name))
                    data.scope.Add(v.name, new Variable(v));
                else
                    data.scope[v.name] = new Variable(v);
            }
        }
    }
    [Serializable]
    public class SerializedVariable
    {
        public bool incremental;
        public string name;
        public float value;
        public SerializedVariable() { }
        public SerializedVariable(string n, Variable variable)
        {
            name = n;
            incremental = variable.incremental;
            value = variable.GetFloatValue();
        }
    }
}