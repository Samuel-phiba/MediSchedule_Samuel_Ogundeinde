using System.Security.Claims; using MediSchedule.Data; using MediSchedule.Models; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore;
namespace MediSchedule.Controllers;
[Authorize] public class AppointmentsController(ApplicationDbContext db):Controller {
 public async Task<IActionResult> Index(){var uid=User.FindFirstValue(ClaimTypes.NameIdentifier)!;IQueryable<Appointment> q=db.Appointments.Include(a=>a.Doctor)!.ThenInclude(d=>d!.User).Include(a=>a.Patient);if(User.IsInRole("Patient"))q=q.Where(a=>a.PatientId==uid);else if(User.IsInRole("Doctor")){var did=await db.Doctors.Where(d=>d.UserId==uid).Select(d=>d.Id).FirstOrDefaultAsync();q=q.Where(a=>a.DoctorId==did);}return View(await q.OrderByDescending(a=>a.StartsAt).ToListAsync());}
 [Authorize(Roles="Patient"),HttpGet] public async Task<IActionResult> Book(int doctorId){var d=await db.Doctors.Include(x=>x.User).FirstOrDefaultAsync(x=>x.Id==doctorId&&x.IsActive);if(d==null)return NotFound();ViewBag.Doctor=d;return View(new BookVm{DoctorId=doctorId,StartsAt=DateTime.Today.AddDays(1).AddHours(9)});}
 [Authorize(Roles="Patient"),HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Book(BookVm vm){var d=await db.Doctors.Include(x=>x.User).FirstOrDefaultAsync(x=>x.Id==vm.DoctorId&&x.IsActive);ViewBag.Doctor=d;if(!ModelState.IsValid||d==null)return View(vm);if(vm.StartsAt<=DateTime.Now||vm.StartsAt.Minute%30!=0||vm.StartsAt.Hour<8||vm.StartsAt.Hour>=17){ModelState.AddModelError(nameof(vm.StartsAt),"Choose a future 30-minute slot between 8:00 AM and 5:00 PM.");return View(vm);}var end=vm.StartsAt.AddMinutes(30);var busy=await db.Appointments.AnyAsync(a=>a.DoctorId==vm.DoctorId&&a.StartsAt<end&&a.EndsAt>vm.StartsAt&&a.Status!=AppointmentStatus.Cancelled)||await db.ScheduleBlocks.AnyAsync(b=>b.DoctorId==vm.DoctorId&&b.StartsAt<end&&b.EndsAt>vm.StartsAt);if(busy){ModelState.AddModelError(nameof(vm.StartsAt),"That slot is no longer available.");return View(vm);}db.Appointments.Add(new(){DoctorId=vm.DoctorId,PatientId=User.FindFirstValue(ClaimTypes.NameIdentifier)!,StartsAt=vm.StartsAt,EndsAt=end,Reason=vm.Reason});await db.SaveChangesAsync();TempData["Success"]="Appointment booked successfully.";return RedirectToAction(nameof(Index));}
[Authorize(Roles = "Patient")]
[HttpGet]
public async Task<IActionResult> Reschedule(int id)
{
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    var appointment = await db.Appointments
        .Include(a => a.Doctor)
        .ThenInclude(d => d!.User)
        .FirstOrDefaultAsync(a =>
            a.Id == id &&
            a.PatientId == userId);

    if (appointment == null)
        return NotFound();

    if (appointment.Status == AppointmentStatus.Cancelled ||
        appointment.Status == AppointmentStatus.Completed)
    {
        TempData["Error"] =
            "Cancelled or completed appointments cannot be rescheduled.";

        return RedirectToAction(nameof(Index));
    }

    ViewBag.Appointment = appointment;

    return View(new BookVm
    {
        DoctorId = appointment.DoctorId,
        StartsAt = appointment.StartsAt,
        Reason = appointment.Reason
    });
}

[Authorize(Roles = "Patient")]
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Reschedule(int id, BookVm vm)
{
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    var appointment = await db.Appointments
        .Include(a => a.Doctor)
        .ThenInclude(d => d!.User)
        .FirstOrDefaultAsync(a =>
            a.Id == id &&
            a.PatientId == userId);

    if (appointment == null)
        return NotFound();

    ViewBag.Appointment = appointment;

    if (appointment.Status == AppointmentStatus.Cancelled ||
        appointment.Status == AppointmentStatus.Completed)
    {
        TempData["Error"] =
            "Cancelled or completed appointments cannot be rescheduled.";

        return RedirectToAction(nameof(Index));
    }

    if (!ModelState.IsValid)
        return View(vm);

    if (vm.StartsAt <= DateTime.Now ||
        vm.StartsAt.Minute % 30 != 0 ||
        vm.StartsAt.Hour < 8 ||
        vm.StartsAt.Hour >= 17)
    {
        ModelState.AddModelError(
            nameof(vm.StartsAt),
            "Choose a future 30-minute slot between 8:00 AM and 5:00 PM.");

        return View(vm);
    }

    var newEndTime = vm.StartsAt.AddMinutes(30);

    var appointmentConflict = await db.Appointments.AnyAsync(a =>
        a.Id != appointment.Id &&
        a.DoctorId == appointment.DoctorId &&
        a.StartsAt < newEndTime &&
        a.EndsAt > vm.StartsAt &&
        a.Status != AppointmentStatus.Cancelled);

    var blockedTimeConflict = await db.ScheduleBlocks.AnyAsync(b =>
        b.DoctorId == appointment.DoctorId &&
        b.StartsAt < newEndTime &&
        b.EndsAt > vm.StartsAt);

    if (appointmentConflict || blockedTimeConflict)
    {
        ModelState.AddModelError(
            nameof(vm.StartsAt),
            "That appointment time is unavailable. Please choose another time.");

        return View(vm);
    }

    appointment.StartsAt = vm.StartsAt;
    appointment.EndsAt = newEndTime;
    appointment.Reason = vm.Reason;
    appointment.Status = AppointmentStatus.Pending;

    await db.SaveChangesAsync();

    TempData["Success"] = "Appointment rescheduled successfully.";

    return RedirectToAction(nameof(Index));
}

 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Cancel(int id){var a=await db.Appointments.FindAsync(id);if(a==null)return NotFound();var uid=User.FindFirstValue(ClaimTypes.NameIdentifier)!;if(!User.IsInRole("Admin")&&a.PatientId!=uid)return Forbid();a.Status=AppointmentStatus.Cancelled;await db.SaveChangesAsync();TempData["Success"]="Appointment cancelled.";return RedirectToAction(nameof(Index));}
 [Authorize(Roles="Doctor,Admin"),HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Update(int id,AppointmentStatus status,string? doctorNotes){var a=await db.Appointments.Include(x=>x.Doctor).FirstOrDefaultAsync(x=>x.Id==id);if(a==null)return NotFound();var uid=User.FindFirstValue(ClaimTypes.NameIdentifier)!;if(User.IsInRole("Doctor")&&a.Doctor!.UserId!=uid)return Forbid();a.Status=status;a.DoctorNotes=doctorNotes??"";await db.SaveChangesAsync();TempData["Success"]="Appointment updated.";return RedirectToAction(nameof(Index));}
}
