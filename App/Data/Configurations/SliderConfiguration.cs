using App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Data.Configurations;

public class SliderConfiguration : IEntityTypeConfiguration<Slider>
{
    public void Configure(EntityTypeBuilder<Slider> builder)
    {
        builder.ToTable("Sliders");

        builder.HasKey(slider => slider.Id);

        builder.Property(slider => slider.Desc)
            .IsRequired();

        builder.Property(slider => slider.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(slider => slider.ButtonLink)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(slider => slider.ImageUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasData(new Slider
        {
            Id = 1,
            Title = "Learning Today, Leading Tomorrow",
            Desc = "We are team of talented designers making websites with Bootstrap",
            ButtonLink = "courses.html",
            ImageUrl = "hero-bg.jpg"
        });
    }
}
