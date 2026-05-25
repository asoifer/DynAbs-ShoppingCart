using Microsoft.AspNetCore.Mvc;
using ShoppingCart.Data;
using ShoppingCart.Models;

namespace ShoppingCart.Controllers;

public record UpdateStockRequest(int? ProductId, string? ProductName, decimal? Price, int QuantityDelta);
[ApiController]
[Route("api/[controller]")]
public class StockController : ControllerBase
{
    private readonly ShoppingCartDbContext _db;

    public StockController(ShoppingCartDbContext db)
    {
        try
        {
            DynAbs.Tracing.TraceSender.TraceEnterConstructor(2, 374, 452);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(2, 364, 367);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(2, 437, 446);

            _db = db;
            DynAbs.Tracing.TraceSender.TraceExitConstructor(2, 374, 452);
        }
        catch
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalCatch(2, 374, 452);
            throw;
        }
        finally
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(2, 374, 452);
        }
    }

    [HttpPut]
    public IActionResult UpdateStock([FromBody] UpdateStockRequest request)
    {
        try
        {
            DynAbs.Tracing.TraceSender.TraceEnterMethod(2, 458, 1674);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(2, 558, 734);

            var
            product = (DynAbs.Tracing.TraceSender.Conditional_F1(2, 572, 598) || ((f_2_572_598(f_2_572_589(request)) && DynAbs.Tracing.TraceSender.Conditional_F2(2, 613, 655)) || DynAbs.Tracing.TraceSender.Conditional_F3(2, 670, 733))) ? f_2_613_655(f_2_613_625(_db), f_2_631_654(f_2_631_648(request))) : f_2_670_733(f_2_670_682(_db), p => p.Name == request.ProductName)
            ;

            if ((DynAbs.Tracing.TraceSender.TraceSimpleStatement(2, 744, 1241) || true) && (product == null)
            )

            {
                DynAbs.Tracing.TraceSender.TraceEnterCondition(2, 744, 1241);

                if ((DynAbs.Tracing.TraceSender.TraceSimpleStatement(2, 787, 945) || true) && (f_2_791_837(f_2_817_836(request)) || (DynAbs.Tracing.TraceSender.Expression_False(2, 791, 862) || f_2_841_854(request) == null))
                )

                {
                    DynAbs.Tracing.TraceSender.TraceEnterCondition(2, 787, 945);
                    DynAbs.Tracing.TraceSender.TraceSimpleStatement(2, 880, 945);

                    return f_2_887_944(this, "New products require ProductName and Price.");
                    DynAbs.Tracing.TraceSender.TraceExitCondition(2, 787, 945);
                }
                DynAbs.Tracing.TraceSender.TraceSimpleStatement(2, 959, 1041);

                product = new Product { Name = DynAbs.Tracing.TraceSender.TraceInitializationWrapper(() => f_2_990_1009(request), 2, 969, 1040), Price = f_2_1019_1038(f_2_1019_1032(request)) };
                DynAbs.Tracing.TraceSender.TraceSimpleStatement(2, 1054, 1080);

                f_2_1054_1079(f_2_1054_1066(_db), product);
                DynAbs.Tracing.TraceSender.TraceSimpleStatement(2, 1093, 1111);

                f_2_1093_1110(_db);
                DynAbs.Tracing.TraceSender.TraceSimpleStatement(2, 1125, 1200);

                f_2_1125_1199(f_2_1125_1134(_db), new Stock { ProductId = DynAbs.Tracing.TraceSender.TraceInitializationWrapper(() => f_2_1163_1173(product), 2, 1139, 1198), AvailableQuantity = 0 });
                DynAbs.Tracing.TraceSender.TraceSimpleStatement(2, 1213, 1231);

                f_2_1213_1230(_db);
                DynAbs.Tracing.TraceSender.TraceExitCondition(2, 744, 1241);
            }
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(2, 1251, 1321);

            var
            stock = f_2_1263_1319(f_2_1263_1272(_db), s => s.ProductId == product.Id)!
            ;
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(2, 1330, 1392);

            var
            updated = f_2_1344_1367(stock) + f_2_1370_1391(request)
            ;

            if ((DynAbs.Tracing.TraceSender.TraceSimpleStatement(2, 1401, 1518) || true) && (updated < 0)
            )

            {
                DynAbs.Tracing.TraceSender.TraceEnterCondition(2, 1401, 1518);
                DynAbs.Tracing.TraceSender.TraceSimpleStatement(2, 1430, 1518);

                return f_2_1437_1517(this, $"Cannot reduce stock below 0 (current: {f_2_1489_1512(stock)}).");
                DynAbs.Tracing.TraceSender.TraceExitCondition(2, 1401, 1518);
            }
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(2, 1528, 1562);

            stock.AvailableQuantity = updated;
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(2, 1571, 1589);

            f_2_1571_1588(_db);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(2, 1599, 1668);

            return f_2_1606_1667(this, new { Id = f_2_1615_1625(product), Name = f_2_1627_1639(product), AvailableQuantity = f_2_1641_1664(stock) });
            DynAbs.Tracing.TraceSender.TraceExitMethod(2, 458, 1674);

            int?
            f_2_572_589(ShoppingCart.Controllers.UpdateStockRequest
            this_param)
            {
                var return_v = this_param.ProductId;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 572, 589);
                return return_v;
            }


            bool
            f_2_572_598(int?
            this_param)
            {
                var return_v = this_param.HasValue
                ;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 572, 598);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.Product>
            f_2_613_625(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.Products;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 613, 625);
                return return_v;
            }


            int?
            f_2_631_648(ShoppingCart.Controllers.UpdateStockRequest
            this_param)
            {
                var return_v = this_param.ProductId;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 631, 648);
                return return_v;
            }


            int
            f_2_631_654(int?
            this_param)
            {
                var return_v = this_param.Value;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 631, 654);
                return return_v;
            }


            ShoppingCart.Models.Product?
            f_2_613_655(Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.Product>
            this_param, params object?[]
            keyValues)
            {
                var return_v = this_param.Find(keyValues);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(2, 613, 655);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.Product>
            f_2_670_682(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.Products;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 670, 682);
                return return_v;
            }


            ShoppingCart.Models.Product?
            f_2_670_733(Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.Product>
            source, System.Linq.Expressions.Expression<System.Func<ShoppingCart.Models.Product, bool>>
            predicate)
            {
                var return_v = source.FirstOrDefault<ShoppingCart.Models.Product>(predicate);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(2, 670, 733);
                return return_v;
            }


            string?
            f_2_817_836(ShoppingCart.Controllers.UpdateStockRequest
            this_param)
            {
                var return_v = this_param.ProductName;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 817, 836);
                return return_v;
            }


            bool
            f_2_791_837(string?
            value)
            {
                var return_v = string.IsNullOrWhiteSpace(value);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(2, 791, 837);
                return return_v;
            }


            decimal?
            f_2_841_854(ShoppingCart.Controllers.UpdateStockRequest
            this_param)
            {
                var return_v = this_param.Price;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 841, 854);
                return return_v;
            }


            Microsoft.AspNetCore.Mvc.BadRequestObjectResult
            f_2_887_944(ShoppingCart.Controllers.StockController
            this_param, string
            error)
            {
                var return_v = this_param.BadRequest((object)error);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(2, 887, 944);
                return return_v;
            }


            string
            f_2_990_1009(ShoppingCart.Controllers.UpdateStockRequest
            this_param)
            {
                var return_v = this_param.ProductName;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 990, 1009);
                return return_v;
            }


            decimal?
            f_2_1019_1032(ShoppingCart.Controllers.UpdateStockRequest
            this_param)
            {
                var return_v = this_param.Price;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 1019, 1032);
                return return_v;
            }


            decimal
            f_2_1019_1038(decimal?
            this_param)
            {
                var return_v = this_param.Value;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 1019, 1038);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.Product>
            f_2_1054_1066(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.Products;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 1054, 1066);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<ShoppingCart.Models.Product>
            f_2_1054_1079(Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.Product>
            this_param, ShoppingCart.Models.Product
            entity)
            {
                var return_v = this_param.Add(entity);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(2, 1054, 1079);
                return return_v;
            }


            int
            f_2_1093_1110(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.SaveChanges();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(2, 1093, 1110);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.Stock>
            f_2_1125_1134(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.Stock;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 1125, 1134);
                return return_v;
            }


            int
            f_2_1163_1173(ShoppingCart.Models.Product
            this_param)
            {
                var return_v = this_param.Id;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 1163, 1173);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<ShoppingCart.Models.Stock>
            f_2_1125_1199(Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.Stock>
            this_param, ShoppingCart.Models.Stock
            entity)
            {
                var return_v = this_param.Add(entity);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(2, 1125, 1199);
                return return_v;
            }


            int
            f_2_1213_1230(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.SaveChanges();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(2, 1213, 1230);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.Stock>
            f_2_1263_1272(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.Stock;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 1263, 1272);
                return return_v;
            }


            ShoppingCart.Models.Stock?
            f_2_1263_1319(Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.Stock>
            source, System.Linq.Expressions.Expression<System.Func<ShoppingCart.Models.Stock, bool>>
            predicate)
            {
                var return_v = source.FirstOrDefault<ShoppingCart.Models.Stock>(predicate);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(2, 1263, 1319);
                return return_v;
            }


            int
            f_2_1344_1367(ShoppingCart.Models.Stock
            this_param)
            {
                var return_v = this_param.AvailableQuantity;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 1344, 1367);
                return return_v;
            }


            int
            f_2_1370_1391(ShoppingCart.Controllers.UpdateStockRequest
            this_param)
            {
                var return_v = this_param.QuantityDelta;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 1370, 1391);
                return return_v;
            }


            int
            f_2_1489_1512(ShoppingCart.Models.Stock
            this_param)
            {
                var return_v = this_param.AvailableQuantity;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 1489, 1512);
                return return_v;
            }


            Microsoft.AspNetCore.Mvc.BadRequestObjectResult
            f_2_1437_1517(ShoppingCart.Controllers.StockController
            this_param, string
            error)
            {
                var return_v = this_param.BadRequest((object)error);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(2, 1437, 1517);
                return return_v;
            }


            int
            f_2_1571_1588(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.SaveChanges();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(2, 1571, 1588);
                return return_v;
            }


            int
            f_2_1615_1625(ShoppingCart.Models.Product
            this_param)
            {
                var return_v = this_param.Id;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 1615, 1625);
                return return_v;
            }


            string
            f_2_1627_1639(ShoppingCart.Models.Product
            this_param)
            {
                var return_v = this_param.Name;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 1627, 1639);
                return return_v;
            }


            int
            f_2_1641_1664(ShoppingCart.Models.Stock
            this_param)
            {
                var return_v = this_param.AvailableQuantity;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(2, 1641, 1664);
                return return_v;
            }


            Microsoft.AspNetCore.Mvc.OkObjectResult
            f_2_1606_1667(ShoppingCart.Controllers.StockController
            this_param, dynamic
            value)
            {
                var return_v = this_param.Ok((object)value);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(2, 1606, 1667);
                return return_v;
            }

        }
        catch
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalCatch(2, 458, 1674);
            throw;
        }
        finally
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(2, 458, 1674);
        }
        throw new System.Exception("Slicer error: unreachable code");
    }

    static StockController()
    {
        DynAbs.Tracing.TraceSender.TraceEnterStaticConstructor(2, 229, 1676);
        DynAbs.Tracing.TraceSender.TraceExitStaticConstructor(2, 229, 1676);

        DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(2, 229, 1676);
    }

    int ___ignore_me___ = DynAbs.Tracing.TraceSender.TraceBeforeConstructor(2, 229, 1676);
}
