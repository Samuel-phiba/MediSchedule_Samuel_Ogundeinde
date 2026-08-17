using MediSchedule.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MediSchedule.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        await db.Database.EnsureCreatedAsync();

        // Create roles
        foreach (var role in new[] { "Admin", "Doctor", "Patient" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        async Task<ApplicationUser> CreateUser(
            string email,
            string fullName,
            string role)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = fullName,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(
                    user,
                    "Password123!");

                if (!result.Succeeded)
                {
                    throw new Exception(string.Join(
                        ", ",
                        result.Errors.Select(e => e.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }

            return user;
        }

        
        await CreateUser(
            "admin@medischedule.ca",
            "System Administrator",
            "Admin");

        await CreateUser(
            "patient@medischedule.ca",
            "Demo Patient",
            "Patient");

       
        var departmentData = new Dictionary<string, string>
        {
            ["Cardiology"] = "Heart and cardiovascular care",
            ["Family Medicine"] = "Primary and preventive healthcare",
            ["Dermatology"] = "Skin, hair and nail care",
            ["Pediatrics"] = "Healthcare for children and adolescents",
            ["Neurology"] = "Brain and nervous system care",
            ["Orthopedics"] = "Bone, joint and muscle care",
            ["Ophthalmology"] = "Eye health and vision care",
            ["Psychiatry"] = "Mental health assessment and treatment",
            ["Obstetrics & Gynecology"] = "Women's reproductive healthcare",
            ["Ear, Nose & Throat"] = "Ear, nose, throat and sinus care"
        };

        foreach (var department in departmentData)
        {
            var exists = await db.Departments
                .AnyAsync(d => d.Name == department.Key);

            if (!exists)
            {
                db.Departments.Add(new Department
                {
                    Name = department.Key,
                    Description = department.Value,
                    IsActive = true
                });
            }
        }

        await db.SaveChangesAsync();

        
        var doctors = new[]
        {
            ("doctor1@medischedule.ca", "Dr. Maya Chen", "Cardiology"),
            ("doctor2@medischedule.ca", "Dr. Noah Williams", "Family Medicine"),
            ("doctor3@medischedule.ca", "Dr. Amara Okafor", "Dermatology"),
            ("doctor4@medischedule.ca", "Dr. Liam Thompson", "Pediatrics"),
            ("doctor5@medischedule.ca", "Dr. Sophia Martinez", "Neurology"),
            ("doctor6@medischedule.ca", "Dr. Ethan Brown", "Orthopedics"),
            ("doctor7@medischedule.ca", "Dr. Olivia Wilson", "Ophthalmology"),
            ("doctor8@medischedule.ca", "Dr. Daniel Kim", "Psychiatry"),
            ("doctor9@medischedule.ca", "Dr. Grace Adeyemi", "Obstetrics & Gynecology"),
            ("doctor10@medischedule.ca", "Dr. Lucas Anderson", "Ear, Nose & Throat"),

            ("doctor11@medischedule.ca", "Dr. Ava Robinson", "Cardiology"),
            ("doctor12@medischedule.ca", "Dr. Benjamin Taylor", "Family Medicine"),
            ("doctor13@medischedule.ca", "Dr. Chloe Nguyen", "Dermatology"),
            ("doctor14@medischedule.ca", "Dr. Henry Walker", "Pediatrics"),
            ("doctor15@medischedule.ca", "Dr. Isabella Garcia", "Neurology"),
            ("doctor16@medischedule.ca", "Dr. James Moore", "Orthopedics"),
            ("doctor17@medischedule.ca", "Dr. Mia Patel", "Ophthalmology"),
            ("doctor18@medischedule.ca", "Dr. Alexander Young", "Psychiatry"),
            ("doctor19@medischedule.ca", "Dr. Zoe Campbell", "Obstetrics & Gynecology"),
            ("doctor20@medischedule.ca", "Dr. Michael Evans", "Ear, Nose & Throat"),

            ("doctor21@medischedule.ca", "Dr. Emily Johnson", "Cardiology"),
            ("doctor22@medischedule.ca", "Dr. David Clarke", "Family Medicine"),
            ("doctor23@medischedule.ca", "Dr. Layla Hassan", "Dermatology"),
            ("doctor24@medischedule.ca", "Dr. Samuel Baker", "Pediatrics"),
            ("doctor25@medischedule.ca", "Dr. Hannah Lee", "Neurology"),
            ("doctor26@medischedule.ca", "Dr. Matthew Scott", "Orthopedics"),
            ("doctor27@medischedule.ca", "Dr. Sarah Mitchell", "Ophthalmology"),
            ("doctor28@medischedule.ca", "Dr. Nathan White", "Psychiatry"),
            ("doctor29@medischedule.ca", "Dr. Victoria Lewis", "Obstetrics & Gynecology"),
            ("doctor30@medischedule.ca", "Dr. Christopher Hall", "Ear, Nose & Throat"),

            ("doctor31@medischedule.ca", "Dr. Ella King", "Cardiology"),
            ("doctor32@medischedule.ca", "Dr. Joseph Wright", "Family Medicine"),
            ("doctor33@medischedule.ca", "Dr. Fatima Bello", "Dermatology"),
            ("doctor34@medischedule.ca", "Dr. Andrew Green", "Pediatrics"),
            ("doctor35@medischedule.ca", "Dr. Natalie Adams", "Neurology"),
            ("doctor36@medischedule.ca", "Dr. Ryan Nelson", "Orthopedics"),
            ("doctor37@medischedule.ca", "Dr. Jessica Carter", "Ophthalmology"),
            ("doctor38@medischedule.ca", "Dr. Gabriel Perez", "Psychiatry"),
            ("doctor39@medischedule.ca", "Dr. Abigail Turner", "Obstetrics & Gynecology"),
            ("doctor40@medischedule.ca", "Dr. Jonathan Phillips", "Ear, Nose & Throat"),

            ("doctor41@medischedule.ca", "Dr. Lily Roberts", "Cardiology"),
            ("doctor42@medischedule.ca", "Dr. Isaac Morris", "Family Medicine"),
            ("doctor43@medischedule.ca", "Dr. Naomi Davis", "Dermatology"),
            ("doctor44@medischedule.ca", "Dr. Caleb Morgan", "Pediatrics"),
            ("doctor45@medischedule.ca", "Dr. Evelyn Cooper", "Neurology"),
            ("doctor46@medischedule.ca", "Dr. Joshua Reed", "Orthopedics"),
            ("doctor47@medischedule.ca", "Dr. Ruby Stewart", "Ophthalmology"),
            ("doctor48@medischedule.ca", "Dr. Adam Richardson", "Psychiatry"),
            ("doctor49@medischedule.ca", "Dr. Aisha Mohammed", "Obstetrics & Gynecology"),
            ("doctor50@medischedule.ca", "Dr. Thomas Bailey", "Ear, Nose & Throat")
        };

        foreach (var doctorData in doctors)
        {
            var doctorUser = await CreateUser(
                doctorData.Item1,
                doctorData.Item2,
                "Doctor");

            var doctorAlreadyExists = await db.Doctors
                .AnyAsync(d => d.UserId == doctorUser.Id);

            if (doctorAlreadyExists)
            {
                continue;
            }

            var department = await db.Departments
                .FirstAsync(d => d.Name == doctorData.Item3);

            db.Doctors.Add(new Doctor
            {
                UserId = doctorUser.Id,
                DepartmentId = department.Id,
                Specialty = doctorData.Item3,
                Bio = $"Experienced {doctorData.Item3} specialist providing compassionate, patient-centred healthcare.",
                IsActive = true
            });
        }

        await db.SaveChangesAsync();
    }
}