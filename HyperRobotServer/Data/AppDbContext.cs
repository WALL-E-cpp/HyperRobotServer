using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using HyperRobotServer.Models;


namespace HyperRobotServer.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Map> Maps { get; set; }
    public DbSet<Problem> Problems { get; set; }
    public DbSet<Goal> Goals { get; set; }
    public DbSet<Move> Moves{ get; set; }
    public DbSet<RobotPosition> RobotPositions{ get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Problem>(entity =>
        {
            entity.HasOne(p => p.Map)
                .WithMany()
                .HasForeignKey(p => p.MapId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<Goal>(entity =>
        {
            entity.HasOne(p => p.Problem)
                .WithMany()
                .HasForeignKey(p => p.ProblemId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<Move>(entity =>
        {
            entity.HasOne(p => p.Problem)
                .WithMany()
                .HasForeignKey(p => p.ProblemId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<RobotPosition>(entity =>
        {
            entity.HasOne(p => p.Problem)
                .WithMany()
                .HasForeignKey(p => p.ProblemId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(p => p.Move)
                .WithMany()
                .HasForeignKey(p => p.MoveId)
                .OnDelete(DeleteBehavior.Cascade); // 初期配置は削除されず、Moveの削除に従い直後の配置は削除される

            entity.HasIndex(p => new { p.ProblemId, p.MoveId, p.RobotIndex })
                .IsUnique();
        });


        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            entity.SetTableName(ToSnakeCase(entity.GetTableName()));

            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(ToSnakeCase(property.GetColumnName()));
            }
        }


    }

    private static string? ToSnakeCase(string? input)
    {
        if(string.IsNullOrEmpty(input))
            return input;

        return Regex.Replace(
            input,
            "([a-z0-9])([A-Z])",
            "$1_$2",
            RegexOptions.Compiled
            ).ToLower(CultureInfo.InvariantCulture);
    }
}
