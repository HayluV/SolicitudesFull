using Microsoft.Extensions.DependencyInjection;
using Solicitud.Abstractions.IRepository;
using Solicitud.Repository.Historial;
using Solicitud.Repository.Solicitud;
using Solicitud.Repository.Usuario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.Repository
{
    public static class RepositoryServiceRegister
    {
        public static IServiceCollection AddRepositoryServices(this IServiceCollection services)
        {
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<ISolicitudRepository, SolicitudRepository>();
            services.AddScoped<IHistorialRepository, HistorialRepository>();
            return services;
        }
    }
}
