using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace InvitacionesWeb.Client.Model
{
    public class Usuario
    {
        public enum UserRole
        {
            admin,
            regular
        }

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [AllowNull]
        public string? Id { get; set; } // MongoDB ObjectId

        [BsonElement("nombreUsuario")]
        [Required(ErrorMessage = "Usuario requerido")]
        public string? NombreUsuario { get; set; }

        [EnumDataType(typeof(UserRole))]
        [BsonElement("rol")]
        public string? Rol { get; set; }

        [BsonElement("hashedPassword")]
        [Required(ErrorMessage = "Contraseña requerida")]
        public string? hashedString { get; set; }

        [BsonElement("correoElectronico")]
        [EmailAddress]
        [Required ]
        public string? CorreoElectronico { get; set; }

        [BsonElement("telefono")]
        [AllowNull]
        public string? Telefono { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"  ID: {(Id ?? "N/A")}");
            sb.AppendLine($"  Usuario: {(NombreUsuario ?? "N/A")}");
            sb.AppendLine($"  Rol: {(Rol ?? "N/A")}");
            sb.AppendLine($"  Número de Teléfono: {( Telefono ?? "N/A")}");
            sb.AppendLine($"  Correo: {(CorreoElectronico ?? "N/A")}");
         
            return sb.ToString();
        }

    }
}
