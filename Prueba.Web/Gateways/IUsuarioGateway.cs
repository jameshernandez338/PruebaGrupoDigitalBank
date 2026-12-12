using System.Collections.Generic;
using Prueba.Contracts;

namespace Prueba.Web.Gateways
{
    public interface IUsuarioGateway
    {
        int Agregar(UsuarioDto usuario);
        void Modificar(UsuarioDto usuario);
        List<UsuarioDto> Consultar();
        UsuarioDto ConsultarPorId(int id);
        void Eliminar(int id);
    }
}
