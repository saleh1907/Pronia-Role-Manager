using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProniaTwo.Models;

public class ProductConfiguration : IEntityTypeConfiguration<Productt>
{
    public void Configure(EntityTypeBuilder<Productt> builder)
    {
   builder.Property(x=>x.Name).IsRequired().HasMaxLength(256);
   builder.Property(x=>x.Description).IsRequired(false).HasMaxLength(256);

        builder.Property(x => x.Price).HasPrecision(10, 2).IsRequired();

        builder.ToTable(x => x.HasCheckConstraint("CK_Productt_Price", "[Price]>0"));
        builder.ToTable(x => x.HasCheckConstraint("CK_Productt_Name", "LEN[Name]>3"));
        builder.Property(x => x.CategoryId).IsRequired();


        builder.HasOne(x => x.Category).WithMany(x => x.Productts).HasForeignKey(x => x.CategoryId).HasPrincipalKey(x => x.Id).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x=>x.Category).WithMany(x=>x.Productts).HasForeignKey(x=>x.CategorySlug).HasPrincipalKey(x=>x.Slug);

        builder.HasMany(x=>x.ProductImages).WithOne(x=>x.Productt).HasForeignKey(x=>x.ProductId).HasPrincipalKey(x=>x.Id).OnDelete(DeleteBehavior.Cascade);


        builder.HasMany(x => x.ProductTags).WithOne(x => x.Productt).HasForeignKey(x => x.ProductId).HasPrincipalKey(x => x.Id).OnDelete(DeleteBehavior.Cascade);
    }
}
