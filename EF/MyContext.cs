using Microsoft.EntityFrameworkCore;

public class MyContext : DbContext
{
    public MyContext(DbContextOptions<MyContext> options) : base(options)
    {

    }

    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {





        //  modelBuilder.ApplyConfiguration(new UserConfig());
        // modelBuilder.ApplyConfiguration(new ProductConfig());


        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserConfig).Assembly);
       

        modelBuilder.Entity<ProductCategory>()
        .Property(x => x.Name)
        .IsUnicode(false)
        .IsFixedLength()
        .HasMaxLength(20);

        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Product> Products { get; set; }

    public DbSet<User> Users { get; set; }
    public DbSet<ProductCategory> ProductCategory { get; set; }

    public DbSet<Comment> Comments { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<InvoiceItem> InvoiceItems { get; set; }
}

