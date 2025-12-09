using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ticket011.Models;

namespace ticket011.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var loggerFactory = scope.ServiceProvider.GetRequiredService<ILoggerFactory>();
            var logger = loggerFactory.CreateLogger("SeedData");

            try
            {
                // Ensure database is created
                var canConnect = await context.Database.CanConnectAsync();
                if (!canConnect)
                {
                    logger.LogInformation("Veritabanı bağlantısı yok, oluşturuluyor...");
                    await context.Database.EnsureCreatedAsync();
                    logger.LogInformation("Veritabanı başarıyla oluşturuldu.");
                }
                else
                {
                    logger.LogInformation("Veritabanı bağlantısı başarılı.");
                    
                    // Category sütununu kontrol et ve yoksa ekle
                    try
                    {
                        var connection = context.Database.GetDbConnection();
                        await connection.OpenAsync();
                        using var command = connection.CreateCommand();
                        command.CommandText = @"
                            IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Tickets]') AND name = 'Category')
                            BEGIN
                                ALTER TABLE Tickets ADD Category NVARCHAR(50) NULL;
                            END";
                        await command.ExecuteNonQueryAsync();
                        await connection.CloseAsync();
                        logger.LogInformation("Category sütunu kontrol edildi ve gerekirse eklendi.");
                    }
                    catch (Exception ex)
                    {
                        logger.LogWarning(ex, "Category sütunu kontrol edilirken hata oluştu (devam ediliyor): {Message}", ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Veritabanı oluşturulurken hata oluştu: {Message}", ex.Message);
                throw;
            }

            try
            {
                // Seed Roles
                string[] roles = { "Admin", "Department", "Support", "Student" };
                foreach (var roleName in roles)
                {
                    try
                    {
                        if (!await roleManager.RoleExistsAsync(roleName))
                        {
                            var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                            if (roleResult.Succeeded)
                            {
                                logger.LogInformation("Rol oluşturuldu: {RoleName}", roleName);
                            }
                            else
                            {
                                logger.LogWarning("Rol oluşturulamadı: {RoleName}, Hatalar: {Errors}", 
                                    roleName, string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Rol oluşturulurken hata: {RoleName}", roleName);
                    }
                }

                // Seed Departments
                if (!context.Departments.Any())
                {
                    try
                    {
                        var departments = new[]
                        {
                            new Department { Name = "Bilgi İşlem", Description = "IT ve teknik destek" },
                            new Department { Name = "Yapı İşleri", Description = "Fiziksel altyapı ve bakım" },
                            new Department { Name = "Öğrenci İşleri", Description = "Öğrenci kayıt ve danışmanlık" },
                            new Department { Name = "Akademik İşler", Description = "Akademik düzenlemeler" }
                        };
                        context.Departments.AddRange(departments);
                        await context.SaveChangesAsync();
                        logger.LogInformation("Departmanlar başarıyla oluşturuldu.");
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Departmanlar oluşturulurken hata oluştu.");
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Seed data yüklenirken genel hata oluştu.");
                throw;
            }

            // Seed Admin User
            try
            {
                if (await userManager.FindByEmailAsync("admin@campus.edu") == null)
                {
                    var adminUser = new ApplicationUser
                    {
                        UserName = "admin@campus.edu",
                        Email = "admin@campus.edu",
                        FullName = "Sistem Yöneticisi",
                        EmailConfirmed = true
                    };
                    var result = await userManager.CreateAsync(adminUser, "Admin123!");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(adminUser, "Admin");
                        logger.LogInformation("Admin kullanıcısı oluşturuldu.");
                    }
                    else
                    {
                        logger.LogWarning("Admin kullanıcısı oluşturulamadı: {Errors}", 
                            string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Admin kullanıcısı oluşturulurken hata oluştu.");
            }

            // Seed Department User
            try
            {
                var deptUserEmail = "dept@campus.edu";
                if (await userManager.FindByEmailAsync(deptUserEmail) == null)
                {
                    var dept = await context.Departments.FirstOrDefaultAsync(d => d.Name == "Bilgi İşlem");
                    var deptUser = new ApplicationUser
                    {
                        UserName = deptUserEmail,
                        Email = deptUserEmail,
                        FullName = "Bilgi İşlem Müdürü",
                        EmailConfirmed = true,
                        DepartmentId = dept?.Id
                    };
                    var result = await userManager.CreateAsync(deptUser, "Dept123!");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(deptUser, "Department");
                        logger.LogInformation("Department kullanıcısı oluşturuldu.");
                    }
                    else
                    {
                        logger.LogWarning("Department kullanıcısı oluşturulamadı: {Errors}", 
                            string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Department kullanıcısı oluşturulurken hata oluştu.");
            }

            // Seed Support Users
            try
            {
                var supportEmails = new[] { "support1@campus.edu", "support2@campus.edu" };
                foreach (var email in supportEmails)
                {
                    try
                    {
                        if (await userManager.FindByEmailAsync(email) == null)
                        {
                            var dept = await context.Departments.FirstOrDefaultAsync(d => d.Name == "Bilgi İşlem");
                            var supportUser = new ApplicationUser
                            {
                                UserName = email,
                                Email = email,
                                FullName = $"Destek Personeli {email.Split('@')[0]}",
                                EmailConfirmed = true,
                                DepartmentId = dept?.Id
                            };
                            var result = await userManager.CreateAsync(supportUser, "Support123!");
                            if (result.Succeeded)
                            {
                                await userManager.AddToRoleAsync(supportUser, "Support");
                                logger.LogInformation("Support kullanıcısı oluşturuldu: {Email}", email);
                            }
                            else
                            {
                                logger.LogWarning("Support kullanıcısı oluşturulamadı: {Email}, Hatalar: {Errors}", 
                                    email, string.Join(", ", result.Errors.Select(e => e.Description)));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Support kullanıcısı oluşturulurken hata: {Email}", email);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Support kullanıcıları oluşturulurken genel hata oluştu.");
            }

            // Seed Student User
            try
            {
                if (await userManager.FindByEmailAsync("student@campus.edu") == null)
                {
                    var studentUser = new ApplicationUser
                    {
                        UserName = "student@campus.edu",
                        Email = "student@campus.edu",
                        FullName = "Test Öğrenci",
                        StudentNumber = "2024001",
                        EmailConfirmed = true
                    };
                    var result = await userManager.CreateAsync(studentUser, "Student123!");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(studentUser, "Student");
                        logger.LogInformation("Student kullanıcısı oluşturuldu.");
                    }
                    else
                    {
                        logger.LogWarning("Student kullanıcısı oluşturulamadı: {Errors}", 
                            string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Student kullanıcısı oluşturulurken hata oluştu.");
            }
            
            logger.LogInformation("Seed data işlemi tamamlandı.");
        }
    }
}

