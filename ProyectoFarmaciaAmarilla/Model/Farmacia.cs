using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFarmaciaAmarilla.Model
{
    public class Farmacia
    {
        //definimos los atributos de la clase 

        public int FarmaciaID { get; set; }

        public string Nombre { get; set; }
        public string Laboratorio { get; set; }
        public string Tipofarmaco { get; set; }

        public int Cantidad {  get; set; }  

        public int Precio { get; set; }
       

    }
}
