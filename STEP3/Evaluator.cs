using System;
using System.Collections.Generic;
using System.Text;

namespace STEP3
{
    public static class Evaluator
    {
        public static double Evaluate(Exp expr)
        {
            return expr switch
            {
                Constant c => c.value,
                UnaryExp u => u.op switch
                {
                    OPERATOR.PLUS => Evaluate(u.expr),
                    OPERATOR.MINUS => -Evaluate(u.expr),
                    _ => throw new InvalidOperationException($"Unknown unary operator {u.op}")
                },
                BinaryExp b => b.op switch
                {
                    OPERATOR.PLUS => Evaluate(b.expr1) + Evaluate(b.expr2),
                    OPERATOR.MINUS => Evaluate(b.expr1) - Evaluate(b.expr2),
                    OPERATOR.MUL => Evaluate(b.expr1) * Evaluate(b.expr2),
                    OPERATOR.DIV => Evaluate(b.expr2) == 0 ? throw new SemanticException("Division by zero is not allowed.")  : Evaluate(b.expr1) / Evaluate(b.expr2),
                    _ => throw new SemanticException($"Unknown binary operator {b.op}")
                },
                _ => throw new SemanticException("Unknown expression type")
            };
        }

        public static void Execute(Stmt stmt)
        {
            switch(stmt)
            {
                case PrintStmt p: 
                    Console.Write(Evaluate(p.expr));
                    break;
                case PrintLineStmt pl:
                    Console.WriteLine(Evaluate(pl.expr));
                    break;
                default:
                    throw new SemanticException("Unknown statement type");
            }
        }

        public static void ExecuteProgram(IEnumerable<Stmt> stmts) => stmts.ToList().ForEach(stmt => Execute(stmt));

    }
}