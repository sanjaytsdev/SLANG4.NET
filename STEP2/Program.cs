namespace STEP2
{
    class Program
    {
        static void Main()
        {
            string input = "12 - (5*3)";
            var ast = Parser.ParseExpression(input);
            Console.WriteLine(Evaluator.Evaluate(ast));
        }
    }
}