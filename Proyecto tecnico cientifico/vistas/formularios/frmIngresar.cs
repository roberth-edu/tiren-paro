using modelos.entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace vistas.formularios
{
    public partial class frmIngresar: Form
    {
        public frmIngresar()
        {
            InitializeComponent();
            this.FormClosing += (sender, e) => Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                Empleados p = new Empleados();
                p.NombreEmpleado = txtIngresarEmail.Text;
                p.Contraseña1 = txtIngresarContraseña.Text;

                if (p.inicioDeSesion())
                {
                    frmPaginaPrincipal ingresar = new frmPaginaPrincipal();
                    ingresar.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ingresar: " + ex.Message);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmIngresar_Load(object sender, EventArgs e)
        {
            this.MaximumSize = SystemInformation.PrimaryMonitorMaximizedWindowSize;
            this.WindowState = FormWindowState.Maximized;
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtIngresarUsuario_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
