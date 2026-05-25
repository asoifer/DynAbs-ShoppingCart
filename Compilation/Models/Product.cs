namespace ShoppingCart.Models;

public class Product
{
    public int Id { get; set; }

    public string Name { get; set; }

    public decimal Price { get; set; }

    public Product()
    {
        DynAbs.Tracing.TraceSender.TraceEnterConstructor(10, 32, 180);
        DynAbs.Tracing.TraceSender.TraceSimpleStatement(10, 59, 86);
        DynAbs.Tracing.TraceSender.TraceSimpleStatement(10, 91, 139);
        this.Name = string.Empty; DynAbs.Tracing.TraceSender.TraceSimpleStatement(10, 144, 178);
        DynAbs.Tracing.TraceSender.TraceExitConstructor(10, 32, 180);

        DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(10, 32, 180);
    }


    static Product()
    {
        DynAbs.Tracing.TraceSender.TraceEnterStaticConstructor(10, 32, 180);
        DynAbs.Tracing.TraceSender.TraceExitStaticConstructor(10, 32, 180);

        DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(10, 32, 180);
    }

    int ___ignore_me___ = DynAbs.Tracing.TraceSender.TraceBeforeConstructor(10, 32, 180);
}
