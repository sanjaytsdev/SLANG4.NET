using System;
using System.Collections.Generic;
using System.Text;

namespace STEP2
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
                    OPERATOR.MINUS => -Evaluate(u.expr)
                },
                BinaryExp b => b.op switch
                {
                    OPERATOR.PLUS => Evaluate(b.expr1) + Evaluate(b.expr2),
                    OPERATOR.MINUS => Evaluate(b.expr1) - Evaluate(b.expr2),
                    OPERATOR.MUL => Evaluate(b.expr1) * Evaluate(b.expr2),
                    OPERATOR.DIV => Evaluate(b.expr1) / Evaluate(b.expr2),
                }
            };
        }
    }

}
