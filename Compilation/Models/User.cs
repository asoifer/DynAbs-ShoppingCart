namespace ShoppingCart.Models;

public class User
{
    public int Id { get; set; }

    public string Name { get; set; }

    public User()
    {
        DynAbs.Tracing.TraceSender.TraceEnterConstructor(12, 32, 138);
        DynAbs.Tracing.TraceSender.TraceSimpleStatement(12, 56, 83);
        DynAbs.Tracing.TraceSender.TraceSimpleStatement(12, 88, 136);
        this.Name = string.Empty; DynAbs.Tracing.TraceSender.TraceExitConstructor(12, 32, 138);

        DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(12, 32, 138);
    }


    static User()
    {
        DynAbs.Tracing.TraceSender.TraceEnterStaticConstructor(12, 32, 138);
        DynAbs.Tracing.TraceSender.TraceExitStaticConstructor(12, 32, 138);

        DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(12, 32, 138);
    }

    int ___ignore_me___ = DynAbs.Tracing.TraceSender.TraceBeforeConstructor(12, 32, 138);
}
