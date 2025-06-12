
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;


namespace InvitacionesWeb.Client.Model
{
    
public class Empleado
    {
        private static readonly Random _random = new Random();
        public Empleado()
        {
            Activo = true; // Default value for new employees
            FechaIngreso = DateTime.Now; // Default value for new employees
            NoEmpleado = GenerateEmployeeNumber();
        }

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [Required]
        public string? Nombre { get; set; }

        [AllowNull]
        public int NoEmpleado { get; set; }

        [Required]
        public string? Puesto { get; set; }

        [Required]
        public string? Area { get; set; } // Example: "Production", "Quality", "HR"

        [AllowNull]
        [DefaultValue(true)]
        public bool Activo { get; set; }

        [Required]
        public DateTime FechaIngreso { get; set; }

        // Removed DefaultValue attribute and initialized FechaEgreso in the constructor
        public DateTime FechaEgreso { get; set; } = DateTime.MinValue; // Nullable DateTime for employees who haven't left

        [NotNull]
        [Phone]
        public string? Contacto { get; set; } 
        public string? Comentarios { get; set; }
        public string? ImagenId { get; set; } // URL or path to the employee's image
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"  ID: {(Id ?? "N/A")}");
            sb.AppendLine($"  Nombre: {(Nombre ?? "N/A")}");
            sb.AppendLine($"  No. Empleado: {NoEmpleado}");
            sb.AppendLine($"  Puesto: {(Puesto ?? "N/A")}");
            sb.AppendLine($"  Area: {(Area ?? "N/A")}");
            sb.AppendLine($"  Activo: {Activo}");
            sb.AppendLine($"  Fecha de Ingreso: {(FechaIngreso == DateTime.MinValue ? "N/A" : FechaIngreso.ToString("yyyy-MM-dd"))}");
            sb.AppendLine($"  Fecha de Egreso: {(FechaEgreso == DateTime.MinValue ? "N/A" : FechaEgreso.ToString("yyyy-MM-dd"))}");
            sb.AppendLine($"  Contacto: {(Contacto ?? "N/A")}");
            sb.AppendLine($"  Comentarios: {(Comentarios ?? "N/A")}");
            
      
            return sb.ToString();
        }
        private static int GenerateEmployeeNumber()
        {
            string timestamp = DateTime.Now.ToString("yyMMddHHmmssfff"); // Generates a unique timestamp
            int uniqueNumber = int.Parse(timestamp.Substring(timestamp.Length - 8)); // Extracts the last 8 digits
            return uniqueNumber;
        }

    }
}
