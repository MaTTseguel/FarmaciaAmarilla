using System;
using ProyectoFarmaciaAmarilla.Controller; // traemos
using ProyectoFarmaciaAmarilla.Model; // traemos
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoFarmaciaAmarilla.View
{
    public partial class FormularioCRUD : Form
    {
        //instancia de AplicationDBcontext para la conexion a la base de datos
        public ApplicationDbContext dbContext;
        //instancia de pelicula controller para controlar las operaciones CRUD de pelicula
        public FarmaciaController controlador;

        public FormularioCRUD()
        {
            InitializeComponent();
            // inicializamos el contexto de la base de datos
            dbContext = new ApplicationDbContext();
            //inicilizamos el controlador para traer las operaciones
            controlador = new FarmaciaController();
            //invocamos el metodo mostrar
            MostrarFarmacia();
        }
        
        //boton agregar
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            //crear una nueva pelicula con los datos del formulario instanciando la clase
            Farmacia nuevaFarmacia = new Farmacia
            {
                Nombre = txtNombre.Text,
                Laboratorio = txtLaboratorio.Text,
                Tipofarmaco = ComboBoxTipoFarmaco.Text,
                Cantidad = int.Parse(txtCantidad.Text),

                Precio = int.Parse(txtPrecio.Text)

            };
            //llamamos al metodo AgregarFarmacia del controlador
            controlador.AgregarFarmacia(nuevaFarmacia);
            //actualizamos la tabla
            MostrarFarmacia();
            //mostrar mensaje de exito
            MessageBox.Show("Su Producto se a ingresado exitosamente");
        }



        //metodo mostrar
        public void MostrarFarmacia()
        {
            //traemos los datos de la tabla pelicula
            var farmacia = dbContext.Farmacia.ToList();
            //mostramos los datos en el GridView
            dataGridView1.DataSource = farmacia;
        }
       


        //boton modificar
        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            // verificamos sise ha seleccionado una fila en el dataGridView
            if (dataGridView1.SelectedRows.Count > 0)
            {
                //obtiene la pelicula seleccionada de la fila seleccionada 
                var farmacia = dataGridView1.SelectedRows[0].DataBoundItem as Farmacia;
                //verifica si se pudo obtener una pelicula valida
                if (farmacia != null)
                {

                    //actualizamos los datos de la pelicula con los valores ingresados en los controles del formulario
                    farmacia.Nombre = txtNombre.Text;
                    farmacia.Laboratorio = txtLaboratorio.Text;

                    farmacia.Tipofarmaco = ComboBoxTipoFarmaco.Text;

                    farmacia.Cantidad = int.Parse(txtCantidad.Text);

                    farmacia.Precio = int.Parse(txtPrecio.Text);

                    // mensaje que se modifico 
                    MessageBox.Show("Producto Modificado");
                    //llamamos al metodo ModificarPelicula del controlador para aplicar los cambios en al base de datos
                    controlador.ModificarFarmacia(farmacia);
                    //actualizamos la vista mostrando nuevamente las peliculas en el dataGridView
                    MostrarFarmacia();

                }
            }
        }



        //boton salir
        private void BtnSalir_Click_1(object sender, EventArgs e)
        {
            //cierra el formulario actual
            this.Close();
        }


        
        //boton eliminar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            //verificamos si hay al menos una fila seleccionada en el dataGridView
            if (dataGridView1.SelectedRows.Count > 0)
            {
                //obtiene la pelicula asociada a la primera fila seleccionada del datagridview
                var farmacia = dataGridView1.SelectedRows[0].DataBoundItem as Farmacia;
                // verificamos si se pudo obtener una referencia valida a la pelicula
                if (farmacia != null)
                {
                    //muestra el mensaje
                    MessageBox.Show("Producto Eliminado"); 

                    //llamamos al metodo EliminarPelicula del controlador para eliminar la pelicula de la base de datos
                    controlador.EliminarFarmacia(farmacia.FarmaciaID);
                    //actulizamos la vista mostrando nuevamente las peliculas en e dataGridView
                    MostrarFarmacia();
                }
            }
        }



        //boton limpiar
        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtLaboratorio.Clear();
            ComboBoxTipoFarmaco.Text = ""; //ComboBoxTipoFarmaco.Items.Clear(); no funciona
            txtCantidad.Clear();
            txtPrecio.Clear();

            //mensaje que se a limpiado
            MessageBox.Show("Limpieza hecha");
        }
    }
}
 