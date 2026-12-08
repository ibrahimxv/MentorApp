using App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Data.Configurations;

public class WhyUsConfiguration : IEntityTypeConfiguration<WhyUs>
{
    public void Configure(EntityTypeBuilder<WhyUs> builder)
    {
        builder.ToTable("WhyUs");

        builder.HasKey(whyUs => whyUs.Id);

        builder.Property(whyUs => whyUs.Icon)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(whyUs => whyUs.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(whyUs => whyUs.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasData(
            new WhyUs
            {
                Id = 1,
                Icon = "bi bi-clipboard-data",
                Title = "Corporis voluptates officia eiusmod",
                Description = "Consequuntur sunt aut quasi enim aliquam quae harum pariatur laboris nisi ut aliquip"
            },
            new WhyUs
            {
                Id = 2,
                Icon = "bi bi-gem",
                Title = "Ullamco laboris ladore pan",
                Description = "Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt"
            },
            new WhyUs
            {
                Id = 3,
                Icon = "bi bi-inboxes",
                Title = "Labore consequatur incidid dolore",
                Description = "Aut suscipit aut cum nemo deleniti aut omnis. Doloribus ut maiores omnis facere"
            });
    }
}
