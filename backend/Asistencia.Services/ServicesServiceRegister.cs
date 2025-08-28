using Microsoft.Extensions.DependencyInjection;
using Solicitud.Abstractions.IService;
using Solicitud.Services.historial;
using Solicitud.Services.solicitud;
using Solicitud.Services.usuario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.Services
{
    public static class ServicesServiceRegister
    {
        public static IServiceCollection AddServiceServices(this IServiceCollection services)
        {
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<ISolicitudService, SolicitudService>();
            services.AddScoped<IHistorialService, HistorialService>();
            return services;
        }
    }
}
