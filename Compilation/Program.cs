using Microsoft.EntityFrameworkCore;
using ShoppingCart.Data;
public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            DynAbs.Tracing.TraceSender.TraceEnterStaticMethod(13, 96, 812);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(13, 152, 201);

            var
            builder = f_13_166_200(args)
            ;
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(13, 213, 247);

            f_13_213_246(f_13_213_229(builder));
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(13, 257, 417);

            f_13_257_416(f_13_257_273(builder), options =>
                        options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(13, 429, 455);

            var
            app = f_13_439_454(builder)
            ;
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(13, 467, 752);
            using (var
            scope = f_13_486_512(f_13_486_498(app))
            )
            {
                DynAbs.Tracing.TraceSender.TraceSimpleStatement(13, 538, 613);

                var
                db = f_13_547_612(f_13_547_568(scope))
                ;

                if ((DynAbs.Tracing.TraceSender.TraceSimpleStatement(13, 627, 705) || true) && (f_13_631_658(args, "--reset-db"))
                )

                {
                    DynAbs.Tracing.TraceSender.TraceEnterCondition(13, 627, 705);
                    DynAbs.Tracing.TraceSender.TraceSimpleStatement(13, 677, 705);

                    f_13_677_704(f_13_677_688(db));
                    DynAbs.Tracing.TraceSender.TraceExitCondition(13, 627, 705);
                }
                DynAbs.Tracing.TraceSender.TraceSimpleStatement(13, 719, 741);

                f_13_719_740(f_13_719_730(db));
                DynAbs.Tracing.TraceSender.TraceExitUsing(13, 467, 752);
            }
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(13, 764, 785);

            f_13_764_784(
                    app);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(13, 795, 805);

            f_13_795_804(app);
            DynAbs.Tracing.TraceSender.TraceExitStaticMethod(13, 96, 812);

            Microsoft.AspNetCore.Builder.WebApplicationBuilder
            f_13_166_200(string[]
            args)
            {
                var return_v = WebApplication.CreateBuilder(args);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(13, 166, 200);
                return return_v;
            }


            Microsoft.Extensions.DependencyInjection.IServiceCollection
            f_13_213_229(Microsoft.AspNetCore.Builder.WebApplicationBuilder
            this_param)
            {
                var return_v = this_param.Services;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(13, 213, 229);
                return return_v;
            }


            Microsoft.Extensions.DependencyInjection.IMvcBuilder
            f_13_213_246(Microsoft.Extensions.DependencyInjection.IServiceCollection
            services)
            {
                var return_v = services.AddControllers();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(13, 213, 246);
                return return_v;
            }


            Microsoft.Extensions.DependencyInjection.IServiceCollection
            f_13_257_273(Microsoft.AspNetCore.Builder.WebApplicationBuilder
            this_param)
            {
                var return_v = this_param.Services;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(13, 257, 273);
                return return_v;
            }


            Microsoft.Extensions.DependencyInjection.IServiceCollection
            f_13_257_416(Microsoft.Extensions.DependencyInjection.IServiceCollection
            serviceCollection, System.Action<Microsoft.EntityFrameworkCore.DbContextOptionsBuilder>?
            optionsAction)
            {
                var return_v = serviceCollection.AddDbContext<ShoppingCart.Data.ShoppingCartDbContext>(optionsAction);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(13, 257, 416);
                return return_v;
            }


            Microsoft.AspNetCore.Builder.WebApplication
            f_13_439_454(Microsoft.AspNetCore.Builder.WebApplicationBuilder
            this_param)
            {
                var return_v = this_param.Build();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(13, 439, 454);
                return return_v;
            }


            System.IServiceProvider
            f_13_486_498(Microsoft.AspNetCore.Builder.WebApplication
            this_param)
            {
                var return_v = this_param.Services;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(13, 486, 498);
                return return_v;
            }


            Microsoft.Extensions.DependencyInjection.IServiceScope
            f_13_486_512(System.IServiceProvider
            provider)
            {
                var return_v = provider.CreateScope();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(13, 486, 512);
                return return_v;
            }


            System.IServiceProvider
            f_13_547_568(Microsoft.Extensions.DependencyInjection.IServiceScope
            this_param)
            {
                var return_v = this_param.ServiceProvider;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(13, 547, 568);
                return return_v;
            }


            ShoppingCart.Data.ShoppingCartDbContext
            f_13_547_612(System.IServiceProvider
            provider)
            {
                var return_v = provider.GetRequiredService<ShoppingCart.Data.ShoppingCartDbContext>();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(13, 547, 612);
                return return_v;
            }


            bool
            f_13_631_658(string[]
            source, string
            value)
            {
                var return_v = source.Contains<string>(value);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(13, 631, 658);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.Infrastructure.DatabaseFacade
            f_13_677_688(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.Database;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(13, 677, 688);
                return return_v;
            }


            bool
            f_13_677_704(Microsoft.EntityFrameworkCore.Infrastructure.DatabaseFacade
            this_param)
            {
                var return_v = this_param.EnsureDeleted();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(13, 677, 704);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.Infrastructure.DatabaseFacade
            f_13_719_730(ShoppingCart.Data.ShoppingCartDbContext
            this_param)
            {
                var return_v = this_param.Database;
                DynAbs.Tracing.TraceSender.TraceEndMemberAccess(13, 719, 730);
                return return_v;
            }


            int
            f_13_719_740(Microsoft.EntityFrameworkCore.Infrastructure.DatabaseFacade
            databaseFacade)
            {
                databaseFacade.Migrate();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(13, 719, 740);
                return 0;
            }


            Microsoft.AspNetCore.Builder.ControllerActionEndpointConventionBuilder
            f_13_764_784(Microsoft.AspNetCore.Builder.WebApplication
            endpoints)
            {
                var return_v = endpoints.MapControllers();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(13, 764, 784);
                return return_v;
            }


            int
            f_13_795_804(Microsoft.AspNetCore.Builder.WebApplication
            this_param)
            {
                this_param.Run();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(13, 795, 804);
                return 0;
            }

        }
        catch
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalCatch(13, 96, 812);
            throw;
        }
        finally
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(13, 96, 812);
        }
    }

    public Program()
    {
        DynAbs.Tracing.TraceSender.TraceEnterConstructor(13, 66, 815);
        DynAbs.Tracing.TraceSender.TraceExitConstructor(13, 66, 815);

        DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(13, 66, 815);
    }


    static Program()
    {
        DynAbs.Tracing.TraceSender.TraceEnterStaticConstructor(13, 66, 815);
        DynAbs.Tracing.TraceSender.TraceExitStaticConstructor(13, 66, 815);

        DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(13, 66, 815);
    }

    int ___ignore_me___ = DynAbs.Tracing.TraceSender.TraceBeforeConstructor(13, 66, 815);
}
