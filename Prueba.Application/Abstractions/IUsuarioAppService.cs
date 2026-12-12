using System.Collections.Generic;
using Prueba.Domain.Entities;

namespace Prueba.Application.Abstractions
{
    public interface IUsuarioAppService
    {
        int Agregar(Usuario usuario);
        void Modificar(Usuario usuario);
        IReadOnlyList<Usuario> Consultar();
        Usuario ConsultarPorId(int id);
        void Eliminar(int id);
    }
}
