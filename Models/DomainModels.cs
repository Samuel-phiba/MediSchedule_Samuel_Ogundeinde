using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MediSchedule.Models;
public class ApplicationUser : IdentityUser { [MaxLength(80)] public string FullName { get; set; } = ""; }
public class Department { public int Id { get; set; } [Required,MaxLength(80)] public string Name { get; set; } = ""; [MaxLength(300)] public string Description { get; set; } = ""; public bool IsActive { get; set; } = true; public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>(); }
public class Doctor { public int Id { get; set; } [Required] public string UserId { get; set; } = ""; public ApplicationUser? User { get; set; } [Required] public int DepartmentId { get; set; } public Department? Department { get; set; } [Required,MaxLength(80)] public string Specialty { get; set; } = ""; [MaxLength(500)] public string Bio { get; set; } = ""; public bool IsActive { get; set; } = true; }
public enum AppointmentStatus { Pending, Confirmed, Completed, Cancelled }
public class Appointment { public int Id { get; set; } [Required] public string PatientId { get; set; } = ""; public ApplicationUser? Patient { get; set; } public int DoctorId { get; set; } public Doctor? Doctor { get; set; } public DateTime StartsAt { get; set; } public DateTime EndsAt { get; set; } [MaxLength(250)] public string Reason { get; set; } = ""; [MaxLength(1000)] public string DoctorNotes { get; set; } = ""; public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending; public DateTime CreatedAt { get; set; } = DateTime.UtcNow; }
public class ScheduleBlock { public int Id { get; set; } public int DoctorId { get; set; } public Doctor? Doctor { get; set; } public DateTime StartsAt { get; set; } public DateTime EndsAt { get; set; } [MaxLength(120)] public string Reason { get; set; } = "Unavailable"; }
