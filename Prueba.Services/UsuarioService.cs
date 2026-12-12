using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using Prueba.Application.Abstractions;
using Prueba.Application.Services;
using Prueba.Contracts;
using Prueba.Domain.Exceptions;
using Prueba.Infrastructure.Configuration;
using Prueba.Infrastructure.Persistence;
using Prueba.Services.Mapping;

namespace Prueba.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioAppService _app;

        // Composition root: WCF requiere constructor sin parámetros.
        public UsuarioService()
            : this(new UsuarioAppService(new UsuarioSqlRepository(new ConfigConnectionStringProvider())))
        {
        }

        public UsuarioService(IUsuarioAppService app)
        {
            _app = app ?? throw new ArgumentNullException(nameof(app));
        }

        public int Agregar(UsuarioDto usuario)
        {
            return Ejecutar(() => _app.Agregar(UsuarioMapper.ToEntity(usuario)));
        }

        public void Modificar(UsuarioDto usuario)
        {
            Ejecutar(() => { _app.Modificar(UsuarioMapper.ToEntity(usuario)); return 0; });
        }

        public List<UsuarioDto> Consultar()
        {
            return Ejecutar(() => _app.Consultar().Select(UsuarioMapper.ToDto).ToList());
        }

        public UsuarioDto ConsultarPorId(int id)
        {
            return Ejecutar(() => UsuarioMapper.ToDto(_app.ConsultarPorId(id)));
        }

        public void Eliminar(int id)
        {
            Ejecutar(() => { _app.Eliminar(id); return 0; });
        }

        private static T Ejecutar<T>(Func<T> accion)
        {
            try
            {
                return accion();
            }
            catch (ValidacionException ex)
            {
                throw new FaultException<ServiceFault>(new ServiceFault { Mensaje = ex.Message }, ex.Message);
            }
            catch (Exception)
            {
                const string mensaje = "Ocurrió un error inesperado en el servicio.";
                throw new FaultException<ServiceFault>(new ServiceFault { Mensaje = mensaje }, mensaje);
            }
        }
    }
}
