using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using modelos;




namespace vistas.formularios
{
    public partial class frmPaginaPrincipalEmpleado: Form
    {
        public frmPaginaPrincipalEmpleado()
        {
            this.FormClosing += (sender, e) => Application.Exit();
            InitializeComponent();
        }

        private void paginaPrincipal_Load(object sender, EventArgs e)
        {
            string conexion = "Server=ROBERTH;Database=Maisoon_du_cafe;Integrated Security=True;";

            string consulta = "SELECT productoVenta, cantidadVenta FROM detalleVentas";

            // Mostrar gráfico
            modelos.entidades.Pagina_Principal.GraficoSimple.MostrarPie(ctGrafico, conexion, consulta);

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void ctGrafico_Click(object sender, EventArgs e)
        {

        }

        private void btnPaginaPrincipal_Click(object sender, EventArgs e)
        {
            frmPaginaPrincipal paginaPrincipal = new frmPaginaPrincipal();
            paginaPrincipal.Show();
            this.Hide();
        }

        private void btnGasto_Click(object sender, EventArgs e)
        {
            frmGastos frmGastos = new frmGastos();
            frmGastos.Show();
            this.Hide();
        }

        private void btnInventario_Click_1(object sender, EventArgs e)
        {
            frmInventarioOpciones frmInventario = new frmInventarioOpciones();
            frmInventario.Show();
            this.Hide();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            frmMenu frmMenu = new frmMenu();
            frmMenu.Show();
            this.Hide();

        }

        private void btnActualizar_Click_1(object sender, EventArgs e)
        {
            string conexion = "Server=ROBERTH;Database=Maisoon_du_cafe;Integrated Security=True;";
            string consulta = "SELECT productoVenta, cantidadVenta FROM detalleVentas";

            // Mostrar gráfico
            modelos.entidades.Pagina_Principal.GraficoSimple.MostrarPie(ctGrafico,conexion,consulta);

            ctGrafico.Titles.Add("Grafico de productos");
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            frmEmpleados frmEmpleados = new frmEmpleados();
            frmEmpleados.Show();
            this.Hide();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            pnlCerrarSesion.Visible = !pnlCerrarSesion.Visible;
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            frmIngresar frmIngresar = new frmIngresar();
            frmIngresar.Show();
            this.Hide();
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            pnlCerrarSesion.Visible = !pnlCerrarSesion.Visible;

        }
    }
}
