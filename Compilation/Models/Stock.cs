namespace ShoppingCart.Models;

public class Stock
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int AvailableQuantity { get; set; }

    public Product Product { get; set; }

    public Stock()
    {
        DynAbs.Tracing.TraceSender.TraceEnterConstructor(11, 32, 223);
        DynAbs.Tracing.TraceSender.TraceSimpleStatement(11, 57, 84);
        DynAbs.Tracing.TraceSender.TraceSimpleStatement(11, 89, 123);
        DynAbs.Tracing.TraceSender.TraceSimpleStatement(11, 128, 170);
        DynAbs.Tracing.TraceSender.TraceSimpleStatement(11, 176, 221);
        this.Product = null!; DynAbs.Tracing.TraceSender.TraceExitConstructor(11, 32, 223);

        DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(11, 32, 223);
    }


    static Stock()
    {
        DynAbs.Tracing.TraceSender.TraceEnterStaticConstructor(11, 32, 223);
        DynAbs.Tracing.TraceSender.TraceExitStaticConstructor(11, 32, 223);

        DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(11, 32, 223);
    }

    int ___ignore_me___ = DynAbs.Tracing.TraceSender.TraceBeforeConstructor(11, 32, 223);
}
