using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Teretana.Domain.Models;


namespace Teretana.Infrastructure.Database;


public class WorkoutConfiguration : IEntityTypeConfiguration<Workout>
{

    public void Configure(
        EntityTypeBuilder<Workout> builder)
    {

        builder.HasKey(x => x.Id);


        builder.Property(x => x.Notes)
            .HasMaxLength(500);



        builder.Property(x => x.Duration)
            .IsRequired();



        builder.Property(x => x.Difficulty)
            .IsRequired();



        builder.Property(x => x.Fatigue)
            .IsRequired();



        builder.HasOne(x => x.User)
            .WithMany(x => x.Workouts)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

    }

}