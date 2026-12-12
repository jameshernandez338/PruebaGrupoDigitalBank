using System;
using System.Collections.Generic;
using System.ServiceModel;
using Prueba.Contracts;

namespace Prueba.Web.Gateways
{
    // Adaptador al servicio WCF; el endpoint "UsuarioService" se configura en Web.config.
    public class WcfUsuarioGateway : IUsuarioGateway
    {
        private const string EndpointName = "UsuarioService";
        private static readonly ChannelFactory<IUsuarioService> Factory = new ChannelFactory<IUsuarioService>(EndpointName);

        public int Agregar(UsuarioDto usuario) => Invocar(s => s.Agregar(usuario));

        public void Modificar(UsuarioDto usuario) => Invocar(s => { s.Modificar(usuario); return 0; });

        public List<UsuarioDto> Consultar() => Invocar(s => s.Consultar());

        public UsuarioDto ConsultarPorId(int id) => Invocar(s => s.ConsultarPorId(id));

        public void Eliminar(int id) => Invocar(s => { s.Eliminar(id); return 0; });

        private static T Invocar<T>(Func<IUsuarioService, T> operacion)
        {
            var canal = Factory.CreateChannel();
            var comunicacion = (IClientChannel)canal;
            try
            {
                var resultado = operacion(canal);
                comunicacion.Close();
                return resultado;
            }
            catch (FaultException<ServiceFault> ex)
            {
                comunicacion.Abort();
                throw new InvalidOperationException(ex.Detail.Mensaje, ex);
            }
            catch (Exception)
            {
                comunicacion.Abort();
                throw;
            }
        }
    }
}
