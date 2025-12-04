namespace STEP1
{
    public enum OPERATOR
    {
        PLUS,
        MINUS,
        MUL,
        DIV
    }
    public abstract record Exp;

    public record Constant(double value) : Exp;

    public record UnaryExp(Exp expr, OPERATOR op) : Exp;

    public record BinaryExp(Exp expr1, OPERATOR op, Exp expr2) : Exp;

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

    class Program
    {
        static void Main(string[] args)
        {
            Exp exp = new BinaryExp(new Constant(3), OPERATOR.MUL, new Constant(5));
            Console.WriteLine(Evaluator.Evaluate(exp));
        }
    }
}