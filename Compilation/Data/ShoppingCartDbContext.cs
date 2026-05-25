using Microsoft.EntityFrameworkCore;
using ShoppingCart.Models;

namespace ShoppingCart.Data;

public class ShoppingCartDbContext : DbContext
{
    public ShoppingCartDbContext(DbContextOptions<ShoppingCartDbContext> options) : base(f_4_233_240_C(options))
    {
        try
        {
            DynAbs.Tracing.TraceSender.TraceEnterConstructor(4, 148, 245);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(4, 250, 288);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(4, 293, 337);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(4, 342, 381);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(4, 386, 435);
            DynAbs.Tracing.TraceSender.TraceExitConstructor(4, 148, 245);
        }
        catch
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalCatch(4, 148, 245);
            throw;
        }
        finally
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(4, 148, 245);
        }
    }

    public DbSet<User> Users { get; set; }

    public DbSet<Product> Products { get; set; }

    public DbSet<Stock> Stock { get; set; }

    public DbSet<CartEntry> CartEntries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        try
        {
            DynAbs.Tracing.TraceSender.TraceEnterMethod(4, 441, 1654);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(4, 522, 662);

            f_4_522_661(f_4_522_609(f_4_522_586(f_4_522_550(modelBuilder), s => s.Product)), s => s.ProductId);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(4, 672, 804);

            f_4_672_803(f_4_672_761(f_4_672_737(f_4_672_704(
                    modelBuilder), e => e.User)), e => e.UserId);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(4, 814, 952);

            f_4_814_951(f_4_814_906(f_4_814_882(f_4_814_846(
                    modelBuilder), e => e.Product)), e => e.ProductId);
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(4, 962, 1104);

            f_4_962_1103(f_4_962_989(
                    modelBuilder), new User { Id = DynAbs.Tracing.TraceSender.TraceInitializationWrapper(() => 1, 4, 1011, 1046), Name = "Alice" }, new User { Id = DynAbs.Tracing.TraceSender.TraceInitializationWrapper(() => 2, 4, 1060, 1093), Name = "Bob" });
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(4, 1114, 1372);

            f_4_1114_1371(f_4_1114_1144(
                    modelBuilder), new Product { Id = DynAbs.Tracing.TraceSender.TraceInitializationWrapper(() => 1, 4, 1166, 1222), Name = "Laptop", Price = 999.99m }, new Product { Id = DynAbs.Tracing.TraceSender.TraceInitializationWrapper(() => 2, 4, 1236, 1290), Name = "Mouse", Price = 29.99m }, new Product { Id = DynAbs.Tracing.TraceSender.TraceInitializationWrapper(() => 3, 4, 1304, 1361), Name = "Keyboard", Price = 49.99m });
            DynAbs.Tracing.TraceSender.TraceSimpleStatement(4, 1382, 1648);

            f_4_1382_1647(f_4_1382_1410(
                    modelBuilder), new Stock { Id = DynAbs.Tracing.TraceSender.TraceInitializationWrapper(() => 1, 4, 1432, 1491), ProductId = 1, AvailableQuantity = 10 }, new Stock { Id = DynAbs.Tracing.TraceSender.TraceInitializationWrapper(() => 2, 4, 1505, 1564), ProductId = 2, AvailableQuantity = 50 }, new Stock { Id = DynAbs.Tracing.TraceSender.TraceInitializationWrapper(() => 3, 4, 1578, 1637), ProductId = 3, AvailableQuantity = 30 });
            DynAbs.Tracing.TraceSender.TraceExitMethod(4, 441, 1654);

            Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<ShoppingCart.Models.Stock>
            f_4_522_550(Microsoft.EntityFrameworkCore.ModelBuilder
            this_param)
            {
                var return_v = this_param.Entity<ShoppingCart.Models.Stock>();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(4, 522, 550);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.Metadata.Builders.ReferenceNavigationBuilder<ShoppingCart.Models.Stock, ShoppingCart.Models.Product>
            f_4_522_586(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<ShoppingCart.Models.Stock>
            this_param, System.Linq.Expressions.Expression<System.Func<ShoppingCart.Models.Stock, ShoppingCart.Models.Product?>>?
            navigationExpression)
            {
                var return_v = this_param.HasOne<ShoppingCart.Models.Product>(navigationExpression);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(4, 522, 586);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.Metadata.Builders.ReferenceReferenceBuilder<ShoppingCart.Models.Stock, ShoppingCart.Models.Product>
            f_4_522_609(Microsoft.EntityFrameworkCore.Metadata.Builders.ReferenceNavigationBuilder<ShoppingCart.Models.Stock, ShoppingCart.Models.Product>
            this_param)
            {
                var return_v = this_param.WithOne();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(4, 522, 609);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.Metadata.Builders.ReferenceReferenceBuilder<ShoppingCart.Models.Stock, ShoppingCart.Models.Product>
            f_4_522_661(Microsoft.EntityFrameworkCore.Metadata.Builders.ReferenceReferenceBuilder<ShoppingCart.Models.Stock, ShoppingCart.Models.Product>
            this_param, System.Linq.Expressions.Expression<System.Func<ShoppingCart.Models.Stock, object?>>
            foreignKeyExpression)
            {
                var return_v = this_param.HasForeignKey<ShoppingCart.Models.Stock>(foreignKeyExpression);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(4, 522, 661);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<ShoppingCart.Models.CartEntry>
            f_4_672_704(Microsoft.EntityFrameworkCore.ModelBuilder
            this_param)
            {
                var return_v = this_param.Entity<ShoppingCart.Models.CartEntry>();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(4, 672, 704);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.Metadata.Builders.ReferenceNavigationBuilder<ShoppingCart.Models.CartEntry, ShoppingCart.Models.User>
            f_4_672_737(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<ShoppingCart.Models.CartEntry>
            this_param, System.Linq.Expressions.Expression<System.Func<ShoppingCart.Models.CartEntry, ShoppingCart.Models.User?>>?
            navigationExpression)
            {
                var return_v = this_param.HasOne<ShoppingCart.Models.User>(navigationExpression);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(4, 672, 737);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.Metadata.Builders.ReferenceCollectionBuilder<ShoppingCart.Models.User, ShoppingCart.Models.CartEntry>
            f_4_672_761(Microsoft.EntityFrameworkCore.Metadata.Builders.ReferenceNavigationBuilder<ShoppingCart.Models.CartEntry, ShoppingCart.Models.User>
            this_param)
            {
                var return_v = this_param.WithMany();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(4, 672, 761);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.Metadata.Builders.ReferenceCollectionBuilder<ShoppingCart.Models.User, ShoppingCart.Models.CartEntry>
            f_4_672_803(Microsoft.EntityFrameworkCore.Metadata.Builders.ReferenceCollectionBuilder<ShoppingCart.Models.User, ShoppingCart.Models.CartEntry>
            this_param, System.Linq.Expressions.Expression<System.Func<ShoppingCart.Models.CartEntry, object?>>
            foreignKeyExpression)
            {
                var return_v = this_param.HasForeignKey(foreignKeyExpression);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(4, 672, 803);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<ShoppingCart.Models.CartEntry>
            f_4_814_846(Microsoft.EntityFrameworkCore.ModelBuilder
            this_param)
            {
                var return_v = this_param.Entity<ShoppingCart.Models.CartEntry>();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(4, 814, 846);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.Metadata.Builders.ReferenceNavigationBuilder<ShoppingCart.Models.CartEntry, ShoppingCart.Models.Product>
            f_4_814_882(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<ShoppingCart.Models.CartEntry>
            this_param, System.Linq.Expressions.Expression<System.Func<ShoppingCart.Models.CartEntry, ShoppingCart.Models.Product?>>?
            navigationExpression)
            {
                var return_v = this_param.HasOne<ShoppingCart.Models.Product>(navigationExpression);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(4, 814, 882);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.Metadata.Builders.ReferenceCollectionBuilder<ShoppingCart.Models.Product, ShoppingCart.Models.CartEntry>
            f_4_814_906(Microsoft.EntityFrameworkCore.Metadata.Builders.ReferenceNavigationBuilder<ShoppingCart.Models.CartEntry, ShoppingCart.Models.Product>
            this_param)
            {
                var return_v = this_param.WithMany();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(4, 814, 906);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.Metadata.Builders.ReferenceCollectionBuilder<ShoppingCart.Models.Product, ShoppingCart.Models.CartEntry>
            f_4_814_951(Microsoft.EntityFrameworkCore.Metadata.Builders.ReferenceCollectionBuilder<ShoppingCart.Models.Product, ShoppingCart.Models.CartEntry>
            this_param, System.Linq.Expressions.Expression<System.Func<ShoppingCart.Models.CartEntry, object?>>
            foreignKeyExpression)
            {
                var return_v = this_param.HasForeignKey(foreignKeyExpression);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(4, 814, 951);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<ShoppingCart.Models.User>
            f_4_962_989(Microsoft.EntityFrameworkCore.ModelBuilder
            this_param)
            {
                var return_v = this_param.Entity<ShoppingCart.Models.User>();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(4, 962, 989);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.Metadata.Builders.DataBuilder<ShoppingCart.Models.User>
            f_4_962_1103(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<ShoppingCart.Models.User>
            this_param, params ShoppingCart.Models.User[]
            data)
            {
                var return_v = this_param.HasData(data);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(4, 962, 1103);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<ShoppingCart.Models.Product>
            f_4_1114_1144(Microsoft.EntityFrameworkCore.ModelBuilder
            this_param)
            {
                var return_v = this_param.Entity<ShoppingCart.Models.Product>();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(4, 1114, 1144);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.Metadata.Builders.DataBuilder<ShoppingCart.Models.Product>
            f_4_1114_1371(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<ShoppingCart.Models.Product>
            this_param, params ShoppingCart.Models.Product[]
            data)
            {
                var return_v = this_param.HasData(data);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(4, 1114, 1371);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<ShoppingCart.Models.Stock>
            f_4_1382_1410(Microsoft.EntityFrameworkCore.ModelBuilder
            this_param)
            {
                var return_v = this_param.Entity<ShoppingCart.Models.Stock>();
                DynAbs.Tracing.TraceSender.TraceEndInvocation(4, 1382, 1410);
                return return_v;
            }


            Microsoft.EntityFrameworkCore.Metadata.Builders.DataBuilder<ShoppingCart.Models.Stock>
            f_4_1382_1647(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<ShoppingCart.Models.Stock>
            this_param, params ShoppingCart.Models.Stock[]
            data)
            {
                var return_v = this_param.HasData(data);
                DynAbs.Tracing.TraceSender.TraceEndInvocation(4, 1382, 1647);
                return return_v;
            }

        }
        catch
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalCatch(4, 441, 1654);
            throw;
        }
        finally
        {
            DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(4, 441, 1654);
        }
    }

    static ShoppingCartDbContext()
    {
        DynAbs.Tracing.TraceSender.TraceEnterStaticConstructor(4, 95, 1656);
        DynAbs.Tracing.TraceSender.TraceExitStaticConstructor(4, 95, 1656);

        DynAbs.Tracing.TraceSender.TraceEnterFinalFinally(4, 95, 1656);
    }

    int ___ignore_me___ = DynAbs.Tracing.TraceSender.TraceBeforeConstructor(4, 95, 1656);

    static Microsoft.EntityFrameworkCore.DbContextOptions
    f_4_233_240_C(Microsoft.EntityFrameworkCore.DbContextOptions
    i)
    {
        var return_v = i;
        DynAbs.Tracing.TraceSender.TraceBaseCall(4, 148, 245);
        return return_v;
    }

}
