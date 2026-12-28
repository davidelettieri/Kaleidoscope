using Kaleidoscope.Shared;
using Kaleidoscope.Shared.Tests;
using Xunit;

namespace Kaleidoscope.Chapter6.Tests;

public class Chapter6Tests : InterpreterTestBase
{
    private void Run(string source)
    {
        using var jit = new OrcJitEngine();
        using var generator = new IrEmitter(jit.Context);
        var driver = new KaleidoscopeDriver(generator, jit);

        var ast = Parse(source);
        driver.Run(ast);
    }

    [Theory]
    [InlineData("1+5;", "6")]
    [InlineData("1-5;", "-4")]
    [InlineData("10*2;", "20")]
    [InlineData("10<2;", "0")]
    [InlineData("10==2;", "0")]
    [InlineData("10==10;", "1")]
    [InlineData("2 + 3 * 4;", "14")]
    [InlineData("2 * (3 + 4);", "14")]
    [InlineData("if 1 then 2 else 3;", "2")]
    [InlineData("if 0 then 2 else 3;", "3")]
    [InlineData("def foo(x, y) x + y * 2; foo(40, 1);", "42")]
    [InlineData("def bar(a, b) a * b; bar(6, 8);", "48")]
    [InlineData("def baz() 34 * 2; baz();", "68")]
    [InlineData("def fib(n) if n < 2 then n else fib(n-1) + fib(n-2); fib(6);", "8")]
    [InlineData("def answer() 50; answer();", "50")]
    [InlineData("def unary!(v) if v then 0 else 1; !10;", "0")]
    [InlineData("def unary!(v) if v then 0 else 1; !0;", "1")]
    [InlineData("def unary-(v) 0-v; -5;", "-5")]
    [InlineData("def unary-(v) 0-v; -(-10);", "10")]
    [InlineData("def binary> 10 (LHS,RHS) RHS < LHS; 10 > 2;", "1")]
    [InlineData("def binary> 10 (LHS,RHS) RHS < LHS; 2 > 10;", "0")]
    [InlineData("def binary : 1 (x,y) y; 1 : 2 : 3;", "3")]
    [InlineData("def binary| 5 (LHS,RHS) if LHS then 1 else if RHS then 1 else 0; 1 | 0;", "1")]
    [InlineData("def binary| 5 (LHS,RHS) if LHS then 1 else if RHS then 1 else 0; 0 | 0;", "0")]
    [InlineData("def unary!(v) if v then 0 else 1; def binary& 6 (LHS,RHS) if !LHS then 0 else !!RHS; 1 & 1;", "1")]
    [InlineData("def unary!(v) if v then 0 else 1; def binary& 6 (LHS,RHS) if !LHS then 0 else !!RHS; 1 & 0;", "0")]
    [InlineData("extern cos(x); 0;", "0")]
    [InlineData("for i = 1, i < 4 in i;", "0")]
    public void ExecutingAstProducesExpectedOutput(string source, string expected)
    {
        Run(source);
        AssertSingleLineOutput(expected);
    }

    [Fact]
    public void MultipleTopLevelExpressionsProduceSequentialOutput()
    {
        Run("def add(a, b) a + b; add(2, 3); add(10, 20);");
        AssertOutput($"> 5{Environment.NewLine}> 30{Environment.NewLine}");
    }

    [Fact]
    public void ForLoopWithCustomStepAndPutchardRunsCorrectly()
    {
        Run("for i = 0, i < 3, 1.0 in putchard(65);");
        AssertOutput($"AAAA> 0{Environment.NewLine}");
    }

    [Fact]
    public void UnboundVariableThrowsInvalidOperationException() => Assert.Throws<InvalidOperationException>(() => Run("unknown_var + 1;"));

    [Fact]
    public void CallingUnknownFunctionThrowsInvalidOperationException() => Assert.Throws<InvalidOperationException>(() => Run("unknown_func(1, 2);"));

    [Fact]
    public void CallingFunctionWithIncorrectArgumentCountThrowsInvalidOperationException() => Assert.Throws<InvalidOperationException>(() => Run("def add(a, b) a + b; add(1);"));

    [Fact]
    public void FunctionRedefinitionWithDifferentArgumentCountThrowsInvalidOperationException() => Assert.Throws<InvalidOperationException>(() => Run("def f(a) a; def f(a, b) a + b;"));

    [Fact]
    public void DuplicateFunctionDefinitionThrowsInvalidOperationException() => Assert.Throws<InvalidOperationException>(() => Run("def f(a) a; def f(a) a + 1;"));

    [Fact]
    public void AssignmentThrowsInvalidOperationException() => Assert.Throws<InvalidOperationException>(() => Run("x = 5;"));

    [Fact]
    public void VarInExpressionThrowsNotImplementedException() => Assert.Throws<NotImplementedException>(() => Run("var a = 1 in a;"));
}
