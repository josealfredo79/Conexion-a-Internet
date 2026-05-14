using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;
using MySql.Data.MySqlClient;

namespace Conexion_MySQL_PRACTICA1
{
    public partial class Conexion_BaseDatos : Form
    {
        public Conexion_BaseDatos()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Puedes cargar los usuarios automáticamente cuando se carga el formulario
            // CargarUsuarios();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 8;
            button1.FlatAppearance.BorderColor = Color.Black;

            try
            {
                // Datos de conexión proporcionados por el usuario
                string server = "sql5.freesqldatabase.com";
                string port = "3306";
                string database = "sql5826873";
                string user = "sql5826873";
                string password = "2wYY4eRGqf";

                // Se construye la cadena de conexión con todos los datos necesarios
                string cadenaConexion = $"server={server};port={port};database={database};user={user};password={password};";

                // Se crea una instancia de la conexión utilizando la cadena generada
                MySqlConnection myConection = new MySqlConnection(cadenaConexion);

                // Se intenta abrir la conexión con la base de datos
                myConection.Open();

                MessageBox.Show("¡Conexión exitosa a la base de datos!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                myConection.Close();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Error de MySQL: {ex.Message}", "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error general: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarEstudiantes()
        {
            try
            {
                // Datos de conexión proporcionados por el usuario
                string server = "sql5.freesqldatabase.com";
                string port = "3306";
                string database = "sql5826873";
                string user = "sql5826873";
                string password = "2wYY4eRGqf";

                // Cadena de conexión
                string cadenaConexion = $"server={server};port={port};database={database};user={user};password={password};";

                using (MySqlConnection myConection = new MySqlConnection(cadenaConexion))
                {
                    // Abrimos la conexión
                    myConection.Open();




                    // Consulta SQL para obtener los estudiantes
                    string consulta = "SELECT * FROM students;";

                    MySqlCommand comando = new MySqlCommand(consulta, myConection);
                    MySqlDataAdapter adaptador = new MySqlDataAdapter(comando);
                    DataTable tabla = new DataTable();

                    // Llenamos la tabla con los datos
                    adaptador.Fill(tabla);

                    // Asignamos los datos al DataGridView
                    if (dataGridView1 != null)
                    {
                        dataGridView1.DataSource = tabla;
                        MessageBox.Show($"Se cargaron {tabla.Rows.Count} estudiantes correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("DataGridView1 no está inicializado en el formulario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Error de MySQL: {ex.Message}", "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 2;
            button2.FlatAppearance.BorderColor = Color.Black;

            CargarEstudiantes();
        }
    }
}