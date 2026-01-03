using System;
using System.Collections.Generic;
using System.Text;

namespace STEP7
{
    public enum OPERATOR
    {
        PLUS,
        MINUS,
        MUL,
        DIV,
        MOD,
        GT,
        LT,
        LE,
        GE,
        EQ,
        NE
    }
    public enum VarType 
    { 
        NUMERIC, 
        BOOL, 
        STRING 
    }

    public abstract record Exp;

    public abstract record Stmt;

    public record NumericConst(double Value) : Exp;

    public record BoolConst(bool Value) : Exp;

    public record StringConst(string Value) : Exp;

    public record UnaryExp(Exp expr, OPERATOR op) : Exp;

    public record BinaryExp(Exp expr1, OPERATOR op, Exp expr2) : Exp;

    public record Variable(string Name) : Exp;

    public record PrintStmt(Exp expr) : Stmt;

    public record PrintLineStmt(Exp expr) : Stmt;

    public record VarDeclStmt(VarType Type, string Name, Exp? Init) : Stmt;

    public record AssignStmt(string Name, Exp Expr) : Stmt;

    public record IfStmt(Exp Condition, List<Stmt> ThenBranch, List<Stmt>? ElseBranch) : Stmt;

    public record WhileStmt(Exp Condition, List<Stmt> Body) : Stmt;

    public record ParamDecl(VarType Type, string Name);

    public record FunctionDeclStmt(VarType ReturnType, string Name, List<ParamDecl> Parameters, List<Stmt> Body) : Stmt;

    public record FunctionCallExp(string Name, List<Exp> Arguments) : Exp;

    public record ExprStmt(Exp Expr) : Stmt;

    public record ReturnStmt(Exp? Expr) : Stmt;
}
