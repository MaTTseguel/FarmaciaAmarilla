using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoFarmaciaAmarilla.Model;

namespace ProyectoFarmaciaAmarilla.Controller
{
    //cambiamos la clase por publica
    public class FarmaciaController
    {
        //traemos la conexion de base de datos
        public ApplicationDbContext dbContext;

        //creamos un contructor
        public FarmaciaController()
        {
            //inicializamos el contexto de la base de datos
            dbContext = new ApplicationDbContext();
        }


        //metodo agregar
        public void AgregarFarmacia(Farmacia nuevaFarmacia)
        {
            //agregar la nueva pelicula al contexto de la base de datos
            dbContext.Farmacia.Add(nuevaFarmacia);
            //guardar los cambios en la base de datos
            dbContext.SaveChanges();
        }

        //metodo modificar 
        public void ModificarFarmacia(Farmacia farmaciaModificada)
        {
            //actualizar la pelicula en el contexto de la base de datos
            dbContext.Entry(farmaciaModificada).State = System.Data.Entity.EntityState.Modified;
            //guardar los cambios en la base de datos
            dbContext.SaveChanges();
        }
       
        //metodo eliminar
        public void EliminarFarmacia(int id)
        {
            //buscar la pelicula por su ID en la base de datos
            var farmaciaAEliminar = dbContext.Farmacia.Find(id); ;
            if (farmaciaAEliminar != null)
            {
                //eliminar la pelicula del contexto de la base de datos
                dbContext.Farmacia.Remove(farmaciaAEliminar);
                //guardar los cambios en la base de datos
                dbContext.SaveChanges();
            }
        }
    }
}
