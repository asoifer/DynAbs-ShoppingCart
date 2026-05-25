using Microsoft.AspNetCore.Mvc;
using ShoppingCart.Data;
using ShoppingCart.Extensions;
using ShoppingCart.Models;

namespace ShoppingCart.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ShoppingCartDbContext _db;

    public CartController(ShoppingCartDbContext db)
    {
        try
        {
            DynAbs.Tracing.TraceSender.TraceEnterConstructor(1, 297, 374);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 287, 290);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 359, 368);

            _db = db;
            DynAbs.Tracing.TraceSender.TraceExitConstructor(1, 297, 374);
        }
        catch
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalCatch(1, 297, 374);
            throw;
        }
        finally
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(1, 297, 374);
        }
    }

    [HttpPost("add")]
    public IActionResult AddToCart(int userId, int productId, int quantity)
    {
        try
        {
            DynAbs.Tracing.TraceSender.TraceEnterMethod(1, 380, 1413);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 488, 545);

            var
            user = f_1_499_544(f_1_499_508(_db), u => u.Id == userId)
            ;

            if ((DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 554, 629) || true) && (user == null)
            )

            {
                DynAbs.Tracing.TraceSender.TraceEnterCondition(1, 554, 629);
                DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 584, 629);

                return f_1_591_628(this, $"User {userId} not found.");
                DynAbs.Tracing.TraceSender.TraceExitCondition(1, 554, 629);
            }
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 639, 682);

            var
            product = f_1_653_681(f_1_653_665(_db), productId)
            ;

            if ((DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 691, 775) || true) && (product == null)
            )

            {
                DynAbs.Tracing.TraceSender.TraceEnterCondition(1, 691, 775);
                DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 724, 775);

                return f_1_731_774(this, $"Product {productId} not found.");
                DynAbs.Tracing.TraceSender.TraceExitCondition(1, 691, 775);
            }
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 785, 833);

            var
            available = f_1_801_832(f_1_801_810(_db), product)
            ;

            if ((DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 842, 936) || true) && (available < quantity)
            )

            {
                DynAbs.Tracing.TraceSender.TraceEnterCondition(1, 842, 936);
                DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 880, 936);

                return f_1_887_935(this, $"Only {available} units available.");
                DynAbs.Tracing.TraceSender.TraceExitCondition(1, 842, 936);
            }
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 946, 1055);

            var
            entry = f_1_958_1054(f_1_958_973(_db), e => e.UserId == userId && e.ProductId == productId)
            ;

            if ((DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 1065, 1235) || true) && (entry == null)
            )

            {
                DynAbs.Tracing.TraceSender.TraceEnterCondition(1, 1065, 1235);
                DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 1106, 1185);

                entry = new CartEntry { UserId = DynAbs.Tracing.TraceSender.TraceInitializationWrapper(() => userId, 1, 1114, 1184), ProductId = productId, Quantity = 0 };
                DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 1198, 1225);

                f_1_1198_1224(f_1_1198_1213(_db), entry);
                DynAbs.Tracing.TraceSender.TraceExitCondition(1, 1065, 1235);
            }
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 1245, 1272);

            entry.Quantity += DynAbs.Tracing.TraceSender.TraceInitialMemberAccessWrapper(() => quantity, 1, 1245, 1259);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 1304, 1322);

            f_1_1304_1321(_db);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 1332, 1407);

            return f_1_1339_1406(this, new { Id = f_1_1348_1356(entry), UserId = f_1_1358_1370(entry), ProductId = f_1_1372_1387(entry), Quantity = f_1_1389_1403(entry) });
            DynAbs.Tracing.TraceSender.TraceExitMethod(1, 380, 1413);

            Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.User>
            f_1_499_508(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.Users;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(1, 499, 508);
                return return_v;
            }


            ShoppingCart.Models.User?
            f_1_499_544(Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.User>
            source, System.Linq.Expressions.Expression<System.Func<ShoppingCart.Models.User, bool>>
            predicate)
            {
                var return_v = source.FirstOrDefault<ShoppingCart.Models.User>(predicate);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(1, 499, 544);
                return return_v;
            }


            Microsoft.AspNetCore.Mvc.NotFoundObjectResult
            f_1_591_628(ShoppingCart.Controllers.CartController
            this_param, string
            value)
            {
                var return_v = this_param.NotFound((object)value);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(1, 591, 628);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.Product>
            f_1_653_665(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.Products;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(1, 653, 665);
                return return_v;
            }


            ShoppingCart.Models.Product?
            f_1_653_681(Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.Product>
            this_param, params object?[]
            keyValues)
            {
                var return_v = this_param.Find(keyValues);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(1, 653, 681);
                return return_v;
            }


            Microsoft.AspNetCore.Mvc.NotFoundObjectResult
            f_1_731_774(ShoppingCart.Controllers.CartController
            this_param, string
            value)
            {
                var return_v = this_param.NotFound((object)value);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(1, 731, 774);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.Stock>
            f_1_801_810(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.Stock;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(1, 801, 810);
                return return_v;
            }


            int
            f_1_801_832(Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.Stock>
            stock, ShoppingCart.Models.Product
            product)
            {
                var return_v = stock.GetAvailable(product);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(1, 801, 832);
                return return_v;
            }


            Microsoft.AspNetCore.Mvc.BadRequestObjectResult
            f_1_887_935(ShoppingCart.Controllers.CartController
            this_param, string
            error)
            {
                var return_v = this_param.BadRequest((object)error);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(1, 887, 935);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.CartEntry>
            f_1_958_973(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.CartEntries;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(1, 958, 973);
                return return_v;
            }


            ShoppingCart.Models.CartEntry?
            f_1_958_1054(Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.CartEntry>
            source, System.Linq.Expressions.Expression<System.Func<ShoppingCart.Models.CartEntry, bool>>
            predicate)
            {
                var return_v = source.FirstOrDefault<ShoppingCart.Models.CartEntry>(predicate);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(1, 958, 1054);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.CartEntry>
            f_1_1198_1213(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.CartEntries;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(1, 1198, 1213);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<ShoppingCart.Models.CartEntry>
            f_1_1198_1224(Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.CartEntry>
            this_param, ShoppingCart.Models.CartEntry
            entity)
            {
                var return_v = this_param.Add(entity);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(1, 1198, 1224);
                return return_v;
            }


            int
            f_1_1304_1321(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.SaveChanges();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(1, 1304, 1321);
                return return_v;
            }


            int
            f_1_1348_1356(ShoppingCart.Models.CartEntry
            this_param)
            {
                var return_v = this_param.Id;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(1, 1348, 1356);
                return return_v;
            }


            int
            f_1_1358_1370(ShoppingCart.Models.CartEntry
            this_param)
            {
                var return_v = this_param.UserId;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(1, 1358, 1370);
                return return_v;
            }


            int
            f_1_1372_1387(ShoppingCart.Models.CartEntry
            this_param)
            {
                var return_v = this_param.ProductId;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(1, 1372, 1387);
                return return_v;
            }


            int
            f_1_1389_1403(ShoppingCart.Models.CartEntry
            this_param)
            {
                var return_v = this_param.Quantity;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(1, 1389, 1403);
                return return_v;
            }


            Microsoft.AspNetCore.Mvc.OkObjectResult
            f_1_1339_1406(ShoppingCart.Controllers.CartController
            this_param, dynamic
            value)
            {
                var return_v = this_param.Ok((object)value);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(1, 1339, 1406);
                return return_v;
            }

        }
        catch
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalCatch(1, 380, 1413);
            throw;
        }
        finally
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(1, 380, 1413);
        }
        throw new System.Exception("Slicer error: unreachable code");
    }

    [HttpGet("{userId}")]
    public IActionResult GetCart(int userId)
    {
        try
        {
            DynAbs.Tracing.TraceSender.TraceEnterMethod(1, 1419, 2114);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 1500, 1557);

            var
            user = f_1_1511_1556(f_1_1511_1520(_db), u => u.Id == userId)
            ;

            if ((DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 1566, 1641) || true) && (user == null)
            )

            {
                DynAbs.Tracing.TraceSender.TraceEnterCondition(1, 1566, 1641);
                DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 1596, 1641);

                return f_1_1603_1640(this, $"User {userId} not found.");
                DynAbs.Tracing.TraceSender.TraceExitCondition(1, 1566, 1641);
            }
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 1651, 2024);

            var
            entries = f_1_1665_2023(f_1_1665_2001(f_1_1665_1724(f_1_1665_1680(_db), e => e.UserId == userId), e => new
            {
                e.Id,
                e.ProductId,
                ProductName = e.Product.Name,
                Price = e.Product.Price,
                e.Quantity,
                Total = e.Product.Price * e.Quantity
            }))
            ;
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(1, 2034, 2108);

            return f_1_2041_2107(this, new { UserId = userId, UserName = f_1_2078_2087(user), Items = entries });
            DynAbs.Tracing.TraceSender.TraceExitMethod(1, 1419, 2114);

            Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.User>
            f_1_1511_1520(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.Users;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(1, 1511, 1520);
                return return_v;
            }


            ShoppingCart.Models.User?
            f_1_1511_1556(Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.User>
            source, System.Linq.Expressions.Expression<System.Func<ShoppingCart.Models.User, bool>>
            predicate)
            {
                var return_v = source.FirstOrDefault<ShoppingCart.Models.User>(predicate);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(1, 1511, 1556);
                return return_v;
            }


            Microsoft.AspNetCore.Mvc.NotFoundObjectResult
            f_1_1603_1640(ShoppingCart.Controllers.CartController
            this_param, string
            value)
            {
                var return_v = this_param.NotFound((object)value);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(1, 1603, 1640);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.CartEntry>
            f_1_1665_1680(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.CartEntries
                ;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(1, 1665, 1680);
                return return_v;
            }


            System.Linq.IQueryable<ShoppingCart.Models.CartEntry>
            f_1_1665_1724(Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.CartEntry>
            source, System.Linq.Expressions.Expression<System.Func<ShoppingCart.Models.CartEntry, bool>>
            predicate)
            {
                var return_v = source.Where<ShoppingCart.Models.CartEntry>(predicate);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(1, 1665, 1724);
                return return_v;
            }


            System.Linq.IQueryable<dynamic>
            f_1_1665_2001(System.Linq.IQueryable<ShoppingCart.Models.CartEntry>
            source, System.Linq.Expressions.Expression<System.Func<ShoppingCart.Models.CartEntry, dynamic>>
            selector)
            {
                var return_v = source.Select<ShoppingCart.Models.CartEntry, dynamic>(selector);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(1, 1665, 2001);
                return return_v;
            }


            System.Collections.Generic.List<dynamic>
            f_1_1665_2023(System.Linq.IQueryable<dynamic>
            source)
            {
                var return_v = source.ToList<dynamic>();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(1, 1665, 2023);
                return return_v;
            }


            string
            f_1_2078_2087(ShoppingCart.Models.User
            this_param)
            {
                var return_v = this_param.Name;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(1, 2078, 2087);
                return return_v;
            }


            Microsoft.AspNetCore.Mvc.OkObjectResult
            f_1_2041_2107(ShoppingCart.Controllers.CartController
            this_param, dynamic
            value)
            {
                var return_v = this_param.Ok((object)value);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(1, 2041, 2107);
                return return_v;
            }

        }
        catch
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalCatch(1, 1419, 2114);
            throw;
        }
        finally
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(1, 1419, 2114);
        }
        throw new System.Exception("Slicer error: unreachable code");
    }

    static CartController()
    {
        DynAbs.Tracing.TraceSender.TraceEnterStaticConstructor(1, 153, 2116);
        DynAbs.Tracing.TraceSender.TraceExitStaticConstructor(1, 153, 2116);

        DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(1, 153, 2116);
    }

    int ___ignore_me___ = DynAbs.Tracing.TraceSender.TraceBeforeConstructor(1, 153, 2116);
}
