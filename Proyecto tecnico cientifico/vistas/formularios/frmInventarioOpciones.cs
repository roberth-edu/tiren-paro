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
    public partial class frmInventarioOpciones: Form
    {
        public frmInventarioOpciones()
        {
            this.FormClosing += (sender, e) => Application.Exit();
            InitializeComponent();
        }



        private void btnPaginaPrincipal_Click_1(object sender, EventArgs e)
        {
            frmPaginaPrincipal paginaPrincipal = new frmPaginaPrincipal();
            paginaPrincipal.Show();
            this.Hide();
        }

        private void btnPaginaGastos_Click(object sender, EventArgs e)
        {
            frmGastos frmGastos = new frmGastos();
            frmGastos.Show();
            this.Hide();
        }

        private void btnPaginaInventario_Click(object sender, EventArgs e)
        {
            frmInventarioOpciones frmInventarioOpciones = new frmInventarioOpciones();
            frmInventarioOpciones.Show();
            this.Hide();
        }

        private void btnPaginaMenu_Click(object sender, EventArgs e)
        {
            frmMenu frmMenu = new frmMenu();
            frmMenu.Show();
            this.Hide();

        }

        private void btnPaginaEmpleado_Click(object sender, EventArgs e)
        {
            frmEmpleados frmEmpleados = new frmEmpleados();
            frmEmpleados.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            frmmostrarInventarioCafe frmmostrarInventarioCafe = new frmmostrarInventarioCafe();
            frmmostrarInventarioCafe.Show();
            this.Hide();
        }

        private void iconButton2_Click(object sender, EventArgs e)
        {
            frmMostrarInventarioComplemento frmMostrarInventarioComplemento = new frmMostrarInventarioComplemento();
            frmMostrarInventarioComplemento.Show();
            this.Hide();

        }

        private void frmInventarioOpciones_Load(object sender, EventArgs e)
        {
            this.MaximumSize = SystemInformation.PrimaryMonitorMaximizedWindowSize;
            this.WindowState = FormWindowState.Maximized;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            frmInventarioAgregar frmInventarioAgregar = new frmInventarioAgregar();
            frmInventarioAgregar.Show();
            this.Hide();
        }
    }
}
