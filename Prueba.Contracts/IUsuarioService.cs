using System.Collections.Generic;
using System.ServiceModel;

namespace Prueba.Contracts
{
    [ServiceContract(Namespace = "http://prueba.com/usuarios")]
    public interface IUsuarioService
    {
        [OperationContract, FaultContract(typeof(ServiceFault))]
        int Agregar(UsuarioDto usuario);

        [OperationContract, FaultContract(typeof(ServiceFault))]
        void Modificar(UsuarioDto usuario);

        [OperationContract, FaultContract(typeof(ServiceFault))]
        List<UsuarioDto> Consultar();

        [OperationContract, FaultContract(typeof(ServiceFault))]
        UsuarioDto ConsultarPorId(int id);

        [OperationContract, FaultContract(typeof(ServiceFault))]
        void Eliminar(int id);
    }
}
