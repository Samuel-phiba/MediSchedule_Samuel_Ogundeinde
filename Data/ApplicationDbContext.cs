using MediSchedule.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace MediSchedule.Data;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options) {
 public DbSet<Department> Departments => Set<Department>(); public DbSet<Doctor> Doctors => Set<Doctor>(); public DbSet<Appointment> Appointments => Set<Appointment>(); public DbSet<ScheduleBlock> ScheduleBlocks => Set<ScheduleBlock>();
 protected override void OnModelCreating(ModelBuilder b) { base.OnModelCreating(b); b.Entity<Appointment>().HasIndex(x=>new{x.DoctorId,x.StartsAt}).IsUnique(); b.Entity<Appointment>().HasOne(x=>x.Patient).WithMany().HasForeignKey(x=>x.PatientId).OnDelete(DeleteBehavior.Restrict); }
}
