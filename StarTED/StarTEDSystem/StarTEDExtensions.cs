using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StarTEDSystem.BLL;
using StarTEDSystem.DAL;

namespace StarTEDSystem
{
    public static class StarTEDExtensions
    {
        public static void StarTEDExtensionServices(
            this IServiceCollection services,
            Action<DbContextOptionsBuilder> options
        )
        {
            services.AddDbContext<StarTEDContext>(options);

            services.AddTransient<ProgramServices>((serviceProvider) =>
            {
                var context = serviceProvider.GetService<StarTEDContext>();
                return new ProgramServices(context);
            });
        }
    }
}