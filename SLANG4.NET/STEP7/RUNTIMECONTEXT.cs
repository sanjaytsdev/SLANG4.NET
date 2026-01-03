
using System;
using System.Collections.Generic;
using System.Text;

namespace STEP7
{
    public sealed class RUNTIMECONTEXT
    {
        private readonly Stack<Dictionary<string, (VarType Type, object? Value)>> _scopes = new Stack<Dictionary<string, (VarType, object?)>>();
        private Dictionary<string, (VarType Type, object? Value)> CurrentScope => _scopes.Peek();

        private readonly Dictionary<string, FunctionDeclStmt> _funcs = new();

        public RUNTIMECONTEXT()
        {  
            _scopes.Push(new Dictionary<string, (VarType, object?)>()); 
        }

        public void Declare(string name, VarType type, object? value = null) 
        { 
            if (CurrentScope.ContainsKey(name)) 
                throw new SemanticException($"Variable '{name}' already declared in this scope."); 
            if (value != null && !CheckType(type, value)) 
                throw new SemanticException($"Type mismatch: cannot assign {value.GetType().Name} to {type}"); 
            CurrentScope[name] = (type, value); 
        }

        public (VarType Type, object? Value) Get(string name) => _scopes
            .Select(scope => scope.TryGetValue(name, out var entry) ? (true, entry) : (false, default((VarType, object?))))
            .FirstOrDefault(result => result.Item1, (false, default((VarType, object?))))
            is (true, var value) ? value : throw new SemanticException($"Variable '{name}' not declared.");

        public void Assign(string name, object value)
        {
            var scope = _scopes.FirstOrDefault(s => s.ContainsKey(name))
                ?? throw new SemanticException($"Variable '{name}' not declared.");

            var (type, _) = scope[name];
            if (!CheckType(type, value))
                throw new SemanticException(
                    $"Type mismatch: cannot assign {value.GetType().Name} to {type}");

            scope[name] = (type, value);
        }

        private static bool CheckType(VarType type, object value) =>
            type switch
            {
                VarType.NUMERIC => value is int || value is double,
                VarType.BOOL => value is bool,
                VarType.STRING => value is string,
                _ => false
            };

        public void DeclareFunction(FunctionDeclStmt func)
        {
            if (_funcs.ContainsKey(func.Name))
                throw new SemanticException($"Function '{func.Name}' already declared.");

            _funcs[func.Name] = func;
        }

        public FunctionDeclStmt GetFunction(string name)
        {
            if (!_funcs.TryGetValue(name, out var func))
                throw new SemanticException($"Function '{name}' not declared.");
            return func;
        }

        public void PushScope() => _scopes.Push(new Dictionary<string, (VarType, object?)>());
        public void PopScope() => _scopes.Pop();
    }
}
