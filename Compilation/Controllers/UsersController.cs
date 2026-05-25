using Microsoft.AspNetCore.Mvc;
using ShoppingCart.Data;
using ShoppingCart.Models;

namespace ShoppingCart.Controllers;

public record CreateUserRequest(string Name);
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly ShoppingCartDbContext _db;

    public UsersController(ShoppingCartDbContext db)
    {
        try
        {
            DynAbs.Tracing.TraceSender.TraceEnterConstructor(3, 314, 392);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(3, 304, 307);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(3, 377, 386);

            _db = db;
            DynAbs.Tracing.TraceSender.TraceExitConstructor(3, 314, 392);
        }
        catch
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalCatch(3, 314, 392);
            throw;
        }
        finally
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(3, 314, 392);
        }
    }

    [HttpPost]
    public IActionResult CreateUser([FromBody] CreateUserRequest request)
    {
        try
        {
            DynAbs.Tracing.TraceSender.TraceEnterMethod(3, 398, 757);

            if ((DynAbs.Tracing.TraceSender.TraceSimpleStatement(3, 497, 593) || true) && (f_3_501_540(f_3_527_539(request)))
            )

            {
                DynAbs.Tracing.TraceSender.TraceEnterCondition(3, 497, 593);
                DynAbs.Tracing.TraceSender.TraceSimpleStatement(3, 554, 593);

                return f_3_561_592(this, "Name is required.");
                DynAbs.Tracing.TraceSender.TraceExitCondition(3, 497, 593);
            }
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(3, 603, 647);

            var
            user = new User { Name = DynAbs.Tracing.TraceSender.TraceInitializationWrapper(() => f_3_632_644(request), 3, 614, 646) }
            ;
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(3, 656, 676);

            f_3_656_675(f_3_656_665(_db), user);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(3, 685, 703);

            f_3_685_702(_db);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(3, 713, 751);

            return f_3_720_750(this, new { Id = f_3_729_736(user), Name = f_3_738_747(user) });
            DynAbs.Tracing.TraceSender.TraceExitMethod(3, 398, 757);

            string
            f_3_527_539(ShoppingCart.Controllers.CreateUserRequest
            this_param)
            {
                var return_v = this_param.Name;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(3, 527, 539);
                return return_v;
            }


            bool
            f_3_501_540(string
            value)
            {
                var return_v = string.IsNullOrWhiteSpace(value);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(3, 501, 540);
                return return_v;
            }


            Microsoft.AspNetCore.Mvc.BadRequestObjectResult
            f_3_561_592(ShoppingCart.Controllers.UsersController
            this_param, string
            error)
            {
                var return_v = this_param.BadRequest((object)error);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(3, 561, 592);
                return return_v;
            }


            string
            f_3_632_644(ShoppingCart.Controllers.CreateUserRequest
            this_param)
            {
                var return_v = this_param.Name;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(3, 632, 644);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.User>
            f_3_656_665(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.Users;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(3, 656, 665);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<ShoppingCart.Models.User>
            f_3_656_675(Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.User>
            this_param, ShoppingCart.Models.User
            entity)
            {
                var return_v = this_param.Add(entity);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(3, 656, 675);
                return return_v;
            }


            int
            f_3_685_702(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.SaveChanges();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(3, 685, 702);
                return return_v;
            }


            int
            f_3_729_736(ShoppingCart.Models.User
            this_param)
            {
                var return_v = this_param.Id;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(3, 729, 736);
                return return_v;
            }


            string
            f_3_738_747(ShoppingCart.Models.User
            this_param)
            {
                var return_v = this_param.Name;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(3, 738, 747);
                return return_v;
            }


            Microsoft.AspNetCore.Mvc.OkObjectResult
            f_3_720_750(ShoppingCart.Controllers.UsersController
            this_param, dynamic
            value)
            {
                var return_v = this_param.Ok((object)value);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(3, 720, 750);
                return return_v;
            }

        }
        catch
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalCatch(3, 398, 757);
            throw;
        }
        finally
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(3, 398, 757);
        }
        throw new System.Exception("Slicer error: unreachable code");
    }

    [HttpDelete("{userId}")]
    public IActionResult DeleteUser(int userId)
    {
        try
        {
            DynAbs.Tracing.TraceSender.TraceEnterMethod(3, 763, 1063);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(3, 850, 884);

            var
            user = f_3_861_883(f_3_861_870(_db), userId)
            ;

            if ((DynAbs.Tracing.TraceSender.TraceSimpleStatement(3, 893, 968) || true) && (user == null)
            )

            {
                DynAbs.Tracing.TraceSender.TraceEnterCondition(3, 893, 968);
                DynAbs.Tracing.TraceSender.TraceSimpleStatement(3, 923, 968);

                return f_3_930_967(this, $"User {userId} not found.");
                DynAbs.Tracing.TraceSender.TraceExitCondition(3, 893, 968);
            }
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(3, 978, 1001);

            f_3_978_1000(f_3_978_987(_db), user);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(3, 1010, 1028);

            f_3_1010_1027(_db);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(3, 1038, 1057);

            return f_3_1045_1056(this);
            DynAbs.Tracing.TraceSender.TraceExitMethod(3, 763, 1063);

            Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.User>
            f_3_861_870(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.Users;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(3, 861, 870);
                return return_v;
            }


            ShoppingCart.Models.User?
            f_3_861_883(Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.User>
            this_param, params object?[]
            keyValues)
            {
                var return_v = this_param.Find(keyValues);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(3, 861, 883);
                return return_v;
            }


            Microsoft.AspNetCore.Mvc.NotFoundObjectResult
            f_3_930_967(ShoppingCart.Controllers.UsersController
            this_param, string
            value)
            {
                var return_v = this_param.NotFound((object)value);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(3, 930, 967);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.User>
            f_3_978_987(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.Users;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(3, 978, 987);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<ShoppingCart.Models.User>
            f_3_978_1000(Microsoft.EntityFrameworkCore.DbSet<ShoppingCart.Models.User>
            this_param, ShoppingCart.Models.User
            entity)
            {
                var return_v = this_param.Remove(entity);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(3, 978, 1000);
                return return_v;
            }


            int
            f_3_1010_1027(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.SaveChanges();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(3, 1010, 1027);
                return return_v;
            }


            Microsoft.AspNetCore.Mvc.NoContentResult
            f_3_1045_1056(ShoppingCart.Controllers.UsersController
            this_param)
            {
                var return_v = this_param.NoContent();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(3, 1045, 1056);
                return return_v;
            }

        }
        catch
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalCatch(3, 763, 1063);
            throw;
        }
        finally
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(3, 763, 1063);
        }
        throw new System.Exception("Slicer error: unreachable code");
    }

    static UsersController()
    {
        DynAbs.Tracing.TraceSender.TraceEnterStaticConstructor(3, 169, 1065);
        DynAbs.Tracing.TraceSender.TraceExitStaticConstructor(3, 169, 1065);

        DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(3, 169, 1065);
    }

    int ___ignore_me___ = DynAbs.Tracing.TraceSender.TraceBeforeConstructor(3, 169, 1065);
}
