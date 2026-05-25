using Microsoft.EntityFrameworkCore;
using ShoppingCart.Models;

namespace ShoppingCart.Extensions;

public static class StockExtensions
{
    public static int GetAvailable(this DbSet<Stock> stock, Product product)
    {
        try
        {
            DynAbs.Tracing.TraceSender.TraceEnterMethod(5, 224, 303);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(5, 227, 303);
            return f_5_227_298_M(DynAbs.Tracing.TraceSender.TraceConditionalAccessExpression(f_5_227_279(stock, s => s.ProductId == product.Id), 5, 227, 298)?.AvailableQuantity) ?? (DynAbs.Tracing.TraceSender.Expression_Null<int?>(5, 227, 303) ?? 0); DynAbs.Tracing.TraceSender.TraceExitMethod(5, 224, 303);
        }
        catch
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalCatch(5, 224, 303);
            throw;
        }
        finally
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(5, 224, 303);
        }
        throw new System.Exception("Slicer error: unreachable code");

        ShoppingCart.Models.Stock?
        f_5_227_279(Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.Stock>
        source, System.Linq.Expressions.Expression<System.Func<ShoppingCart.Models.Stock, bool>>
        predicate)
        {
            var return_v = source.FirstOrDefault<ShoppingCart.Models.Stock>(predicate);
            DynAbs.Tracing.TraceSender.TraceEndInvocation(5, 227, 279);
            return return_v;
        }


        int?
        f_5_227_298_M(int?
        i)
        {
            var return_v = i;
            DynAbs.Tracing.TraceSender.TraceEndMemberAccess(5, 227, 298);
            return return_v;
        }

    }

    static StockExtensions()
    {
        DynAbs.Tracing.TraceSender.TraceEnterStaticConstructor(5, 101, 306);
        DynAbs.Tracing.TraceSender.TraceExitStaticConstructor(5, 101, 306);

        DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(5, 101, 306);
    }

}
