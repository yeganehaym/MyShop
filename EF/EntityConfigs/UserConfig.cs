using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserConfig : IEntityTypeConfiguration<User>
{

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder
        .Property(x => x.Email)
        .HasMaxLength(100)
        .HasColumnName("EmailAddress")
        .IsRequired();

        builder
        .HasIndex(x => x.Email)
        .IsUnique();

        builder
        .HasIndex(x => x.Username)
        .IsUnique();

        builder
        .HasIndex(x => x.Mobile)
        .IsUnique();


        builder
             .HasIndex(x => x.Username);

        builder
        .HasIndex(x => new { x.Username, x.PasswordHash })
        .IncludeProperties(x => new { x.FirstName, x.LastName });

        builder
            .Property(x => x.NationalCode)
            .HasMaxLength(10)
            .IsUnicode(false)
            .IsFixedLength();

        builder
        .HasIndex(x => x.NationalCode)
        .IsUnique()
        .IncludeProperties(x => new { x.FirstName, x.LastName });
    }
}
