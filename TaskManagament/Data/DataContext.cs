using Microsoft.EntityFrameworkCore;
using TaskManagament.Models;

namespace TaskManagament.Data
{
    public class DataContext:DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermissionList> RolePermissionLists { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<TaskManagament.Models.Task> Tasks { get; set; }
        public DbSet<TaskWorkLog> TaskWorkLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
               .HasOne(u => u.CreatedUser)
               .WithMany(u => u.CreatedUsers)
               .HasForeignKey(u => u.CreatedUserId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RolePermissionList>()
                .HasKey(rp => rp.Id);

            modelBuilder.Entity<RolePermissionList>()
                .HasOne(rp => rp.Role)
                .WithMany(r => r.RolePermissionLists)
                .HasForeignKey(rp => rp.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RolePermissionList>()
                .HasOne(rp => rp.Permission)
                .WithMany(p => p.RolePermissionLists)
                .HasForeignKey(rp => rp.PermissionId)
                .OnDelete(DeleteBehavior.Restrict);

             modelBuilder.Entity<RolePermissionList>()
               .HasOne(rp => rp.CreatedUser)
               .WithMany(u => u.CreatedRolePermissionLists)
               .HasForeignKey(rp => rp.CreatedUserId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Role>()
              .HasOne(r => r.CreatedUser)
              .WithMany(u => u.CreatedRoles)
              .HasForeignKey(r => r.CreatedUserId)
              .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskManagament.Models.Task>()
                .HasOne(t => t.Assigned)
                .WithMany(p => p.AssignedTasks)
                .HasForeignKey(t => t.AssignedId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskManagament.Models.Task>()
                .HasOne(t => t.Author)
                .WithMany(p => p.AuthoredTasks)
                .HasForeignKey(t => t.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskManagament.Models.Task>()
                .HasOne(t => t.Project)
                .WithMany(p => p.Tasks)
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskManagament.Models.Task>()
               .HasOne(t => t.CreatedUser)
               .WithMany(u => u.CreatedTasks)
               .HasForeignKey(t => t.CreatedUserId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskWorkLog>()
                .HasOne(tw => tw.Task)
                .WithMany(t => t.TaskWorkLogs)
                .HasForeignKey(tw => tw.TaskId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskWorkLog>()
                .HasOne(tw => tw.CreatedUser)
                .WithMany(u => u.CreatedTaskWorkLogs)
                .HasForeignKey(tw => tw.CreatedUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Permission>()
                .HasOne(p => p.CreatedUser)
                .WithMany(u => u.CreatedPermissions)
                .HasForeignKey(p => p.CreatedUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Project>()
               .HasOne(p => p.CreatedUser)
               .WithMany(u => u.CreatedProjects)
               .HasForeignKey(p => p.CreatedUserId)
              .OnDelete(DeleteBehavior.Restrict);

           

           
        }
    }
}
