using Microsoft.EntityFrameworkCore;
using OnlineCourseManagement.Models.Entities;
namespace OnlineCourseManagement.Data;
public class MyDbContext : DbContext
{
    public MyDbContext(DbContextOptions<MyDbContext> dbContextOpts) 
        : base(dbContextOpts) {}

    public DbSet<UserAccount> UserAccounts { get; set; }

    public DbSet<User> Users { get; set; }

    public DbSet<Course> Courses { get; set; }

    public DbSet<CourseRegistration> CourseRegistrations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
   {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserAccount>()
            .HasOne(u => u.User)
            .WithOne(u => u.UserAccount)
            .HasForeignKey<User>(u => u.UserAccountId);

        modelBuilder.Entity<CourseRegistration>()
            .HasKey(cr => cr.Id);

        modelBuilder.Entity<CourseRegistration>()
            .HasOne(cr => cr.User)
            .WithMany(u => u.CourseRegistrations)
            .HasForeignKey(cr => cr.UserId);

        modelBuilder.Entity<CourseRegistration>()
            .HasOne(cr => cr.Course)
            .WithMany(c => c.CourseRegistrations)
            .HasForeignKey(cr => cr.CourseId);
    }
}
