using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;

namespace TablasHash
{
    public partial class Form1 : Form
    {

        //Array para almacenar los estudiantes en posiciones de memoria 
        Estudiante[] estudiantesArray;

        //Diccionario que asocia una Llave entera (ID) con un Objeto tipo Estudiante
        Dictionary<int, Estudiante> estudiantesDictionary;

        /// Clase que representa el modelo de datos de un Estudiante.
        public class Estudiante
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
        }

        public Form1()
        {
            InitializeComponent();
        }

        //Evento que genera masivamente 100,000 registros y los almacena en ambas estructuras y en la interfaz.
        private void btnGenerar_Click(object sender, EventArgs e)
        {
            int cantidad = 100000;

            //Inicialización de las estructuras con el tamaño/tipo correspondiente
            estudiantesArray = new Estudiante[cantidad];
            estudiantesDictionary = new Dictionary<int, Estudiante>();

            //Limpia las filas previas del DataGridView para evitar duplicados visuales
            dgvEstudiantes.Rows.Clear();

            //Bucle para crear y registrar los 100,000 estudiantes
            for (int i = 0; i < cantidad; i++)
            {
                //Instancia de un nuevo estudiante con ID correlativo
                Estudiante est = new Estudiante()
                {
                    Id = i + 1,
                    Nombre = "Estudiante " + (i + 1),
                };

                //Guardar en Array usando el índice del bucle [i]
                estudiantesArray[i] = est;

                //Guardar en Dictionary usando el ID del estudiante como LLAVE única
                estudiantesDictionary.Add(est.Id, est);

                //Mostrar el estudiante en la tabla visual
                dgvEstudiantes.Rows.Add(
                    est.Id,
                    est.Nombre
                );
            }

            MessageBox.Show("100,000 estudiantes fueron generados correctamente");
        }

        //Evento para buscar un estudiante por ID y comparar el tiempo de respuesta entre Array y Dictionary
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            //Verificar que el usuario haya escrito algo en el campo de texto
            if (txtId.Text == "")
            {
                MessageBox.Show("Ingrese un ID");
                return;
            }

            //Convierte el texto ingresado a un número entero
            int idBuscar = Convert.ToInt32(txtId.Text);

            //MÉTODOS DE BÚSQUEDA Y MEDICIÓN DE RENDIMIENTO
       
            //BÚSQUEDA EN EL ARRAY 
            Stopwatch tiempoArray = new Stopwatch();
            tiempoArray.Start(); // Inicia el cronómetro

            Estudiante encontradoArray = null;

            // El Array no sabe dónde está el ID, así que recorre elemento por elemento
            foreach (Estudiante est in estudiantesArray)
            {
                if (est.Id == idBuscar)
                {
                    encontradoArray = est;
                    break; // Se detiene el bucle en cuanto lo encuentra
                }
            }
            tiempoArray.Stop();//Detiene el cronómetro

            // Muestra los milisegundos que tardó el Array
            TArray.Text = tiempoArray.ElapsedTicks + " ms";


            //BÚSQUEDA EN EL DICTIONARY
            Stopwatch tiempoDictionary = new Stopwatch();
            tiempoDictionary.Start(); // Inicia el cronómetro

            Estudiante encontradoDictionary;

            //Busca directamente por la llave (ID)
            // Este método es instantáneo sin importar si el registro está al inicio o al final
            estudiantesDictionary.TryGetValue(idBuscar, out encontradoDictionary);

            tiempoDictionary.Stop(); // Detiene el cronómetro

            //Muestra los milisegundos que tardó el Dictionary
            TDictionary.Text = tiempoDictionary.ElapsedTicks + " ms";

            //SELECCIÓN VISUAL DEL ESTUDIANTE EN EL DATAGRIDVIEW

            //Si el estudiante fue encontrado (usando la referencia del Dictionary)
            if (encontradoDictionary != null)
            {
                //Recorre las filas de la tabla visual para buscar y sombrear la coincidencia
                foreach (DataGridViewRow fila in dgvEstudiantes.Rows)
                {
                    if (Convert.ToInt32(fila.Cells[0].Value) == idBuscar)
                    {
                        fila.Selected = true; //Selecciona la fila encontrada

                        dgvEstudiantes.CurrentCell = fila.Cells[0]; //Enfoca la celda

                        //Hace scroll automático en la pantalla para mover la vista hacia la fila seleccionada
                        dgvEstudiantes.FirstDisplayedScrollingRowIndex = fila.Index;

                        break; //Sale del bucle de la interfaz gráfica
                    }
                }
            }
            else
            {
                //Mensaje si no se encuentra datos a 100,000
                MessageBox.Show("Estudiante no encontrado");
            }
        }
    }
}