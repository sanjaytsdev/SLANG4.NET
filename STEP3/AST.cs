using System;
using System.Collections.Generic;
using System.Text;

namespace STEP3
{
    public enum OPERATOR
    {
        PLUS,
        MINUS,
        MUL,
        DIV
    }

    public abstract record Exp;

    public abstract record Stmt;

    public record Constant(double value) : Exp;

    public record UnaryExp(Exp expr, OPERATOR op) : Exp;

    public record BinaryExp(Exp expr1, OPERATOR op, Exp expr2) : Exp;

    public record PrintStmt(Exp expr) : Stmt;

    public record PrintLineStmt(Exp expr) : Stmt;
}
