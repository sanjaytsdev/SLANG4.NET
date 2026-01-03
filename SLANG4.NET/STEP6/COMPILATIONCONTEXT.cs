using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace STEP6
{
    public sealed class COMPILATIONCONTEXT
    {
        private readonly Dictionary<string, (VarType Type, LocalBuilder Local)> _vars =
            new(StringComparer.Ordinal);

        public void Declare(string name, VarType type, LocalBuilder local)
        {
            if (_vars.ContainsKey(name))
                throw new SemanticException($"Variable '{name}' already declared.");
            _vars[name] = (type, local);
        }

        public (VarType Type, LocalBuilder Local) Get(string name)
        {
            if (!_vars.TryGetValue(name, out var entry))
                throw new SemanticException($"Variable '{name}' not declared.");
            return entry;
        }

        public static void Compile(CodeGenerator gen, IEnumerable<Stmt> statements)
        {
            var ctx = new COMPILATIONCONTEXT();
            statements.ToList().ForEach(stmt => EmitStmt(stmt, gen.IL, ctx));
            gen.Complete();
        }

        private static void EmitStmt(Stmt stmt, ILGenerator il, COMPILATIONCONTEXT ctx)
        {
            switch (stmt)
            {
                case VarDeclStmt v:
                    EmitVarDecl(v, il, ctx);
                    break;
                case AssignStmt a:
                    EmitAssign(a, il, ctx);
                    break;
                case PrintStmt p:
                    EmitPrint(p.expr, il, ctx, newline: false);
                    break;
                case PrintLineStmt p:
                    EmitPrint(p.expr, il, ctx, newline: true);
                    break;
                case IfStmt ifs: 
                    EmitIf(ifs, il, ctx);
                    break;
                case WhileStmt ws: 
                    EmitWhile(ws, il, ctx); 
                    break;
                default:
                    throw new SemanticException($"Unknown statement: {stmt.GetType().Name}");
            }
        }

        private static void EmitVarDecl(VarDeclStmt v, ILGenerator il, COMPILATIONCONTEXT ctx)
        {
            var sysType = MapType(v.Type);
            var local = il.DeclareLocal(sysType);
            ctx.Declare(v.Name, v.Type, local);

            if (v.Init is not null)
            {
                var exprType = EmitExpr(v.Init, il, ctx);
                EnsureSameType(v.Type, exprType, $"initializer for '{v.Name}'");
                il.Emit(OpCodes.Stloc, local);
            }
        }

        private static void EmitAssign(AssignStmt a, ILGenerator il, COMPILATIONCONTEXT ctx)
        {
            var (declType, local) = ctx.Get(a.Name);
            var exprType = EmitExpr(a.Expr, il, ctx);
            EnsureSameType(declType, exprType, $"assignment to '{a.Name}'");
            il.Emit(OpCodes.Stloc, local);
        }

        private static void EmitPrint(Exp expr, ILGenerator il, COMPILATIONCONTEXT ctx, bool newline)
        {
            var t = EmitExpr(expr, il, ctx);

            if (newline)
            {
                if (t == VarType.STRING)
                {
                    Console.WriteLine("Emit: Call Console.WriteLine(string)");
                    il.Emit(OpCodes.Call, typeof(Console).GetMethod(nameof(Console.WriteLine), new[] { typeof(string) }));
                }
                else
                {
                    BoxIfNeeded(t, il);
                    il.Emit(OpCodes.Call, typeof(Console).GetMethod(nameof(Console.WriteLine), new[] { typeof(object) }));
                }
            }
            else
            {
                if (t == VarType.STRING)
                    il.Emit(OpCodes.Call, typeof(Console).GetMethod(nameof(Console.Write), new[] { typeof(string) }));
                else
                {
                    BoxIfNeeded(t, il);
                    il.Emit(OpCodes.Call, typeof(Console).GetMethod(nameof(Console.Write), new[] { typeof(object) }));
                }
            }
        }

        private static VarType EmitExpr(Exp expr, ILGenerator il, COMPILATIONCONTEXT ctx)
        {
            switch (expr)
            {
                case NumericConst n:
                    Console.WriteLine($"Emit: Ldc_R8 {n.Value}");
                    il.Emit(OpCodes.Ldc_R8, n.Value);
                    return VarType.NUMERIC;
                case BoolConst b:
                    il.Emit(b.Value ? OpCodes.Ldc_I4_1 : OpCodes.Ldc_I4_0);
                    return VarType.BOOL;
                case StringConst s:
                    il.Emit(OpCodes.Ldstr, s.Value);
                    return VarType.STRING;
                case Variable v:
                    var (t, local) = ctx.Get(v.Name);
                    il.Emit(OpCodes.Ldloc, local);
                    return t;
                case UnaryExp u:
                    return EmitUnary(u, il, ctx);
                case BinaryExp b:
                    return EmitBinary(b, il, ctx);
                default:
                    throw new SemanticException($"Unknown expression: {expr.GetType().Name}");
            }
        }

        private static VarType EmitUnary(UnaryExp u, ILGenerator il, COMPILATIONCONTEXT ctx)
        {
            var t = EmitExpr(u.expr, il, ctx);
            if (u.op == OPERATOR.PLUS)
                return t;

            if (u.op == OPERATOR.MINUS)
            {
                if (t != VarType.NUMERIC)
                    throw new SemanticException("Unary minus requires numeric operand.");
                il.Emit(OpCodes.Neg);
                return VarType.NUMERIC;
            }

            throw new SemanticException($"Unsupported unary operator {u.op}");
        }

        private static VarType EmitBinary(BinaryExp b, ILGenerator il, COMPILATIONCONTEXT ctx)
        {
            var lt = EmitExpr(b.expr1, il, ctx);
            var rt = EmitExpr(b.expr2, il, ctx);

            switch (b.op)
            {
                case OPERATOR.PLUS:
                    if (lt == VarType.STRING && rt == VarType.STRING)
                    {
                        il.Emit(OpCodes.Call, typeof(string).GetMethod(nameof(string.Concat), new[] { typeof(string), typeof(string) }));
                        return VarType.STRING;
                    }
                    EnsureNumericPair(lt, rt, b.op);
                    il.Emit(OpCodes.Add);
                    return VarType.NUMERIC;

                case OPERATOR.MINUS:
                    EnsureNumericPair(lt, rt, b.op);
                    il.Emit(OpCodes.Sub);
                    return VarType.NUMERIC;

                case OPERATOR.MUL:
                    EnsureNumericPair(lt, rt, b.op);
                    il.Emit(OpCodes.Mul);
                    return VarType.NUMERIC;

                case OPERATOR.DIV:
                    EnsureNumericPair(lt, rt, b.op);
                    il.Emit(OpCodes.Dup);
                    il.Emit(OpCodes.Ldc_R8, 0.0);
                    il.Emit(OpCodes.Ceq);
                    var ok = il.DefineLabel();
                    il.Emit(OpCodes.Brfalse_S, ok);
                    il.Emit(OpCodes.Ldstr, "Division by zero is not allowed.");
                    var ctor = typeof(SemanticException).GetConstructor(new[] { typeof(string) });
                    il.Emit(OpCodes.Newobj, ctor);
                    il.Emit(OpCodes.Throw);
                    il.MarkLabel(ok);
                    il.Emit(OpCodes.Div);
                    return VarType.NUMERIC;

                case OPERATOR.MOD:
                    EnsureNumericPair(lt, rt, b.op);
                    il.Emit(OpCodes.Rem);
                    return VarType.NUMERIC;

                case OPERATOR.LT: 
                    EnsureNumericPair(lt, rt, b.op); 
                    il.Emit(OpCodes.Clt); 
                    return VarType.BOOL;

                case OPERATOR.GT: 
                    EnsureNumericPair(lt, rt, b.op); 
                    il.Emit(OpCodes.Cgt); 
                    return VarType.BOOL;

                case OPERATOR.LE: 
                    EnsureNumericPair(lt, rt, b.op);
                    il.Emit(OpCodes.Cgt);
                    il.Emit(OpCodes.Ldc_I4_0); 
                    il.Emit(OpCodes.Ceq); 
                    return VarType.BOOL; 
                
                case OPERATOR.GE: 
                    EnsureNumericPair(lt, rt, b.op); 
                    il.Emit(OpCodes.Clt); 
                    il.Emit(OpCodes.Ldc_I4_0); 
                    il.Emit(OpCodes.Ceq); 
                    return VarType.BOOL;

                case OPERATOR.EQ: 
                    if (lt == VarType.STRING && rt == VarType.STRING) 
                    { 
                        il.Emit(OpCodes.Call, typeof(string).GetMethod("op_Equality", new[] { typeof(string), typeof(string) })); 
                        return VarType.BOOL; 
                    } 
                    il.Emit(OpCodes.Ceq); 
                    return VarType.BOOL;

                case OPERATOR.NE: 
                    if (lt == VarType.STRING && rt == VarType.STRING) 
                    { 
                        il.Emit(OpCodes.Call, typeof(string).GetMethod("op_Inequality", new[] { typeof(string), typeof(string) })); 
                        return VarType.BOOL; 
                    } 
                    il.Emit(OpCodes.Ceq); 
                    il.Emit(OpCodes.Ldc_I4_0); 
                    il.Emit(OpCodes.Ceq); 
                    return VarType.BOOL;

                default:
                    throw new SemanticException($"Unsupported operator {b.op}");
            }
        }

        private static void EmitIf(IfStmt ifs, ILGenerator il, COMPILATIONCONTEXT ctx)
        {
            var condType = EmitExpr(ifs.Condition, il, ctx);
            EnsureSameType(VarType.BOOL, condType, "if condition");

            var elseLabel = il.DefineLabel();
            var endLabel = il.DefineLabel();

            il.Emit(OpCodes.Brfalse, elseLabel);

            foreach (var stmt in ifs.ThenBranch)
                EmitStmt(stmt, il, ctx);

            il.Emit(OpCodes.Br, endLabel);

            il.MarkLabel(elseLabel);
            if (ifs.ElseBranch is not null)
            {
                foreach (var stmt in ifs.ElseBranch)
                    EmitStmt(stmt, il, ctx);
            }

            il.MarkLabel(endLabel);
        }

        private static void EmitWhile(WhileStmt ws, ILGenerator il, COMPILATIONCONTEXT ctx)
        {
            var startLabel = il.DefineLabel();
            var endLabel = il.DefineLabel();

            il.MarkLabel(startLabel);

            var condType = EmitExpr(ws.Condition, il, ctx);
            EnsureSameType(VarType.BOOL, condType, "while condition");

            il.Emit(OpCodes.Brfalse, endLabel);

            foreach (var stmt in ws.Body)
                EmitStmt(stmt, il, ctx);

            il.Emit(OpCodes.Br, startLabel);

            il.MarkLabel(endLabel);
        }


        private static Type MapType(VarType t) => t switch
        {
            VarType.NUMERIC => typeof(double),
            VarType.BOOL => typeof(bool),
            VarType.STRING => typeof(string),
            _ => throw new NotSupportedException()
        };

        private static void EnsureSameType(VarType expected, VarType actual, string ctx)
        {
            if (expected != actual)
                throw new SemanticException($"Type mismatch in {ctx}: expected {expected}, got {actual}");
        }

        private static void EnsureNumericPair(VarType lt, VarType rt, OPERATOR op)
        {
            if (lt != VarType.NUMERIC || rt != VarType.NUMERIC)
                throw new SemanticException($"Type mismatch: '{op}' requires numeric operands.");
        }

        private static void BoxIfNeeded(VarType t, ILGenerator il)
        {
            switch (t)
            {
                case VarType.STRING: break;
                case VarType.NUMERIC: il.Emit(OpCodes.Box, typeof(double)); break;
                case VarType.BOOL: il.Emit(OpCodes.Box, typeof(bool)); break;
            }
        }
    }
}
