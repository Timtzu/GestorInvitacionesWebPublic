using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.CodeDom.Compiler;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace InvitacionesWeb.Client.Model
{
    public class Cliente
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [AllowNull]
        public string? Id { get; set; }

        [Required]
        public string? Nombre { get; set; }

        [Required]
        [Phone]
        public string? NumeroTelefono { get; set; }

        [Required]
        [EmailAddress]
        public string? Correo { get; set; }

        [Required]
        public string? Genero { get; set; }

        public string? Comentarios { get; set; }
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"  ID: {(Id ?? "N/A")}");
            sb.AppendLine($"  Nombre: {(Nombre ?? "N/A")}");
            sb.AppendLine($"  Número de Teléfono: {(NumeroTelefono ?? "N/A")}");
            sb.AppendLine($"  Correo: {(Correo ?? "N/A")}");
            sb.AppendLine($"  Género: {(Genero ?? "N/A")}");
            sb.AppendLine($"  Comentarios: {(Comentarios ?? "N/A")}");
            return sb.ToString();
        }
    }
}
