using Catasa.Application.Models.Authorization;
using Catasa.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;
using Newtonsoft.Json;

namespace Catasa.Infrastructure.Persistence;

public class DBContextData
{
    public static async Task LoadDataAsync(DBContext context, UserManager<Empleado> userManager, RoleManager<IdentityRole> roleManager,
     ILoggerFactory loggerFactory)
    {
        try
        {
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole { Name = Role.ADMIN });
                await roleManager.CreateAsync(new IdentityRole{ Name = Role.USER });
            }
            if(!userManager.Users.Any())
            {
                var adminUser = new Empleado
                {
                    UserName = "admin.admin",
                    Nombre = "Admin",
                    Apellidos= "Admin",  
                    Email = "admin@api.es",  
                    Fecha_alta = DateTime.Now
                    };
                var result = await userManager.CreateAsync(adminUser,"Password123!");
                if (result.Succeeded)
{
    //var userFromDb = await userManager.FindByEmailAsync(adminUser.Email);

    await userManager.AddToRoleAsync(adminUser, Role.ADMIN);
}
else
{
    throw new Exception(string.Join(",", result.Errors.Select(e => e.Description)));
}

                var usuario = new Empleado
                {
                     UserName = "user.user",
                    Nombre = "user",
                    Apellidos= "user",    
                    Email = "user@api.es",
                    Fecha_alta = DateTime.Now
                    };
                var result2 = await userManager.CreateAsync(usuario,"Password123!");
                if (result2.Succeeded)
                {
                    //var userFromDb = await userManager.FindByEmailAsync(usuario.Email);
                    await userManager.AddToRoleAsync(usuario, Role.USER);
                }
                else
                {
                    throw new Exception(string.Join(",", result2.Errors.Select(e => e.Description)));
                }
            }
            if(!context.TipoAusencias.Any())
            {
                var tipoAusencia = File.ReadAllText("../Infrastructure/Data/TipoAusencia.json");
                var tipoAusencias = JsonConvert.DeserializeObject<List<TipoAusencia>>(tipoAusencia);
                await context.TipoAusencias!.AddRangeAsync(tipoAusencias!);
                await context.SaveChangesAsync();
            }
        }
        
       catch (Exception ex)
       {
        var logger = loggerFactory.CreateLogger<DBContextData>();
        logger.LogError(ex.Message);
       }
    }

}

    