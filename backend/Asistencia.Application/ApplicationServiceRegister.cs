using Microsoft.Extensions.DependencyInjection;
using Solicitud.Abstractions.IApplication;
using Solicitud.Application.Historial;
using Solicitud.Application.Solicitud;
using Solicitud.Application.Usuario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.Application
{
    public static class ApplicationServiceRegister
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IUsuarioApplication, UsuarioApplication>();
            services.AddScoped<ISolicitudApplication, SolicitudApplication>();
            services.AddScoped<IHistorialApplication, HistorialApplication>();
            return services;
        }
    }
}
