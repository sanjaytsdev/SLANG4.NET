
using System;
using System.Collections.Generic;
using System.Text;

namespace STEP5
{
    public sealed class RUNTIMECONTEXT
    {
        private readonly Dictionary<string, (VarType Type, object? Value)> _vars = new();

        public void Declare(string name, VarType type, object? value = null)
        {
            if (_vars.ContainsKey(name))
                throw new SemanticException($"Variable '{name}' already declared.");

            if (value != null && !CheckType(type, value))
                throw new SemanticException(
                    $"Type mismatch: cannot assign {value.GetType().Name} to {type}");

            _vars[name] = (type, value);
        }

        public (VarType Type, object? Value) Get(string name)
        {
            if (!_vars.TryGetValue(name, out var entry))
                throw new SemanticException($"Variable '{name}' not declared.");
            return entry;
        }

        public void Assign(string name, object value)
        {
            if (!_vars.ContainsKey(name))
                throw new SemanticException($"Variable '{name}' not declared.");

            var (type, _) = _vars[name];
            if (!CheckType(type, value))
                throw new SemanticException(
                    $"Type mismatch: cannot assign {value.GetType().Name} to {type}");

            _vars[name] = (type, value);
        }

        private static bool CheckType(VarType type, object value) =>
            type switch
            {
                VarType.NUMERIC => value is int || value is double,
                VarType.BOOL => value is bool,
                VarType.STRING => value is string,
                _ => false
            };
    }
}
