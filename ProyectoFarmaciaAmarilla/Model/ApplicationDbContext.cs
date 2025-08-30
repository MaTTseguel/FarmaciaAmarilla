using System;
using System.Collections.Generic;
using System.Data.Entity;//treaemos la libreria de entity framework

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFarmaciaAmarilla.Model
{
    //cambiamos la clase por publica
    //heredamos el elemento dbcontext para poder interactuar con la base de datos
    public class ApplicationDbContext : DbContext
    {
        //utilizamos dbset para representar una tabla con la clase pelicula
        public DbSet<Farmacia> Farmacia { get; set; }

        //creamos la cadena de conexion para al base de datos
        //data source : nombre del servidor
        //initial catalog : nombre de la base de datos
        //integrated securitu : tipo de autenticacion por defecto en windows autentication
        public ApplicationDbContext() : base("Data Source=10.0.6.39; Initial Catalog=FarmaciaMathiasSeguel; User ID=estudiante; Password=Info-2024;")
        {
        }
    }
}
