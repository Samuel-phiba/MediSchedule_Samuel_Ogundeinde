using System.ComponentModel.DataAnnotations;
namespace MediSchedule.Models;
public class LoginVm { [Required,EmailAddress] public string Email { get; set; }=""; [Required,DataType(DataType.Password)] public string Password { get; set; }=""; public bool RememberMe { get; set; } }
public class RegisterVm { [Required] public string FullName { get; set; }=""; [Required,EmailAddress] public string Email { get; set; }=""; [Required,MinLength(6),DataType(DataType.Password)] public string Password { get; set; }=""; [Compare(nameof(Password)),DataType(DataType.Password)] public string ConfirmPassword { get; set; }=""; }
public class BookVm { public int DoctorId { get; set; } [Required] public DateTime StartsAt { get; set; } [Required,MaxLength(250)] public string Reason { get; set; }=""; }
