using MediSchedule.Data; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore;
namespace MediSchedule.Controllers;
public class HomeController(ApplicationDbContext db):Controller { public async Task<IActionResult> Index()=>View(await db.Doctors.Include(d=>d.User).Include(d=>d.Department).Where(d=>d.IsActive).Take(3).ToListAsync()); public IActionResult Privacy()=>View(); public IActionResult Error()=>View(); }
