
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace InvitacionesWeb.Client.Model
{
    public class InvitacionWeb
    {
        public InvitacionWeb()
        {
            FechaSolicitud = DateTime.Now; // Ensures default value at instance creation
            FechaHosteo = DateTime.MinValue;
            FechaTermino = DateTime.MinValue;
        }
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [AllowNull]
        public string? Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string? Nombre { get; set; }

        [Required(ErrorMessage = "es necesario una URL")]
        [Url]
        public string? Url { get; set; }

        [Required(ErrorMessage = "es necesario el tipo de evento")]
        public string? TipoEvento { get; set; }

        [DefaultValue(false)]
        [AllowNull]
        public bool Online { get; set; }

        [AllowNull]
        [DefaultValue(null)]
        public DateTime FechaSolicitud { get; set; }

        [AllowNull]
        [DefaultValue(null)]
        public DateTime FechaHosteo { get; set; }

        [AllowNull]
        [DefaultValue(null)]
        public DateTime FechaTermino { get; set; }

        [Required]
        public Cliente? Cliente { get; set; }

        [Required]
        public Empleado? Empleado { get; set; }

        [AllowNull]
        [MaxLength(24)]
        public string? IdEvento { get; set; }
        public string? IdImage { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"  ID: {(Id ?? "N/A")}");
            sb.AppendLine($"  Nombre: {(Nombre ?? "N/A")}");
            sb.AppendLine($"  URL: {(Url ?? "N/A")}");
            sb.AppendLine($"  Tipo de Evento: {(TipoEvento ?? "N/A")}");
            sb.AppendLine($"  Online: {Online}");
            sb.AppendLine($"  Fecha de Solicitud: {(FechaSolicitud == DateTime.MinValue ? "N/A" : FechaSolicitud.ToString("yyyy-MM-dd"))}");
            sb.AppendLine($"  Fecha de Hosteo: {(FechaHosteo == DateTime.MinValue ? "N/A" : FechaHosteo.ToString("yyyy-MM-dd"))}");
            sb.AppendLine($"  Fecha de Termino: {(FechaTermino == DateTime.MinValue ? "N/A" : FechaTermino.ToString("yyyy-MM-dd"))}");
            sb.AppendLine("  Cliente:");
            sb.AppendLine(Cliente != null ? Indent(Cliente.ToString(), 4) : "    N/A");
            sb.AppendLine("  Empleado:");
            sb.AppendLine(Empleado != null ? Indent(Empleado.ToString(), 4) : "    N/A");
            return sb.ToString();
        }

        private static string Indent(string text, int spaces)
        {
            string indent = new string(' ', spaces);
            return string.Join("\n", text.Split('\n').Select(line => indent + line));
        }
    }
}