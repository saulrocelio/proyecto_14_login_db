using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; // Necesario para la interacción con SQL

namespace proyecto_14_login_db
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnLogin.Click += btnLogin_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsuario.Text.Trim();
            string password = txtContrasena.Text;

            // 🛑 SIMULACIÓN DE LA CADENA DE CONEXIÓN SQL SERVER 🛑
            // Reemplaza esto con tu cadena de conexión real
            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\TuBaseDeDatos.mdf;Integrated Security=True;Connect Timeout=30";

            // Query SQL para verificar el usuario y contraseña
            // Usamos parámetros para prevenir inyección SQL
            string query = "SELECT COUNT(1) FROM Usuarios WHERE Username=@user AND Password=@pass";

            using (SqlConnection sqlCon = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, sqlCon))
                {
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", password);

                    try
                    {
                        sqlCon.Open();
                        int count = (int)cmd.ExecuteScalar();

                        if (count == 1)
                        {
                            // Credenciales válidas
                            MessageBox.Show("Inicio de sesión exitoso.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // 1. Ocultar Form1
                            this.Hide();

                            // 2. Crear y mostrar Form2 (la pantalla de Bienvenida)
                            Form2 principal = new Form2();
                            principal.Show();
                        }
                        else
                        {
                            // Credenciales no válidas
                            MessageBox.Show("Usuario o contraseña incorrectos.", "Error de Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show($"Error de conexión a la base de datos: {ex.Message}", "Error Fatal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}