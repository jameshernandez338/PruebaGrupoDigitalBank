using System;
using System.Runtime.Serialization;

namespace Prueba.Contracts
{
    [DataContract(Namespace = "http://prueba.com/usuarios")]
    public class UsuarioDto
    {
        [DataMember] public int Id { get; set; }
        [DataMember] public string Nombre { get; set; }
        [DataMember] public DateTime FechaNacimiento { get; set; }
        [DataMember] public string Sexo { get; set; }
    }

    [DataContract(Namespace = "http://prueba.com/usuarios")]
    public class ServiceFault
    {
        [DataMember] public string Mensaje { get; set; }
    }
}
