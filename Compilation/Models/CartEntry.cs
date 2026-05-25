namespace ShoppingCart.Models;

public class CartEntry
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public User User { get; set; }

    public Product Product { get; set; }

    public CartEntry()
    {
        DynAbs.Tracing.TraceSender.TraceEnterConstructor(9, 32, 298);
        DynAbs.Tracing.TraceSender.TraceSimpleStatement(9, 61, 88);
        DynAbs.Tracing.TraceSender.TraceSimpleStatement(9, 93, 124);
        DynAbs.Tracing.TraceSender.TraceSimpleStatement(9, 129, 163);
        DynAbs.Tracing.TraceSender.TraceSimpleStatement(9, 168, 201);
        DynAbs.Tracing.TraceSender.TraceSimpleStatement(9, 207, 246);
        this.User = null!; DynAbs.Tracing.TraceSender.TraceSimpleStatement(9, 251, 296);
        this.Product = null!; DynAbs.Tracing.TraceSender.TraceExitConstructor(9, 32, 298);

        DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(9, 32, 298);
    }


    static CartEntry()
    {
        DynAbs.Tracing.TraceSender.TraceEnterStaticConstructor(9, 32, 298);
        DynAbs.Tracing.TraceSender.TraceExitStaticConstructor(9, 32, 298);

        DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(9, 32, 298);
    }

    int ___ignore_me___ = DynAbs.Tracing.TraceSender.TraceBeforeConstructor(9, 32, 298);
}
