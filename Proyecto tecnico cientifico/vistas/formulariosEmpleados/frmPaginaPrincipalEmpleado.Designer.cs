namespace vistas.formularios
{
    partial class frmPaginaPrincipalEmpleado
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.pnlBarraLateral = new System.Windows.Forms.Panel();
            this.btnMenu = new System.Windows.Forms.Button();
            this.btnGasto = new System.Windows.Forms.Button();
            this.btnPaginaPrincipal = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            this.btnSalir = new FontAwesome.Sharp.IconButton();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlGanadoHoy = new System.Windows.Forms.Panel();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblVendidoHoy = new System.Windows.Forms.Label();
            this.pnlClientes = new System.Windows.Forms.Panel();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblClientes = new System.Windows.Forms.Label();
            this.pnlProductoFavorito = new System.Windows.Forms.Panel();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.lblProductoFav = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.ctGrafico = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.pnlCerrarSesion = new System.Windows.Forms.Panel();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            this.pnlBarraLateral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            this.pnlGanadoHoy.SuspendLayout();
            this.panel1.SuspendLayout();
            this.pnlClientes.SuspendLayout();
            this.panel3.SuspendLayout();
            this.pnlProductoFavorito.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ctGrafico)).BeginInit();
            this.pnlCerrarSesion.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBarraLateral
            // 
            this.pnlBarraLateral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(161)))), ((int)(((byte)(90)))));
            this.pnlBarraLateral.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBarraLateral.Controls.Add(this.btnMenu);
            this.pnlBarraLateral.Controls.Add(this.btnGasto);
            this.pnlBarraLateral.Controls.Add(this.btnPaginaPrincipal);
            this.pnlBarraLateral.Controls.Add(this.pictureBox1);
            this.pnlBarraLateral.Location = new System.Drawing.Point(-3, 1);
            this.pnlBarraLateral.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.pnlBarraLateral.Name = "pnlBarraLateral";
            this.pnlBarraLateral.Size = new System.Drawing.Size(375, 998);
            this.pnlBarraLateral.TabIndex = 0;
            // 
            // btnMenu
            // 
            this.btnMenu.Location = new System.Drawing.Point(5, 518);
            this.btnMenu.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(363, 108);
            this.btnMenu.TabIndex = 4;
            this.btnMenu.Text = "Menu";
            this.btnMenu.UseVisualStyleBackColor = true;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnGasto
            // 
            this.btnGasto.Location = new System.Drawing.Point(5, 368);
            this.btnGasto.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnGasto.Name = "btnGasto";
            this.btnGasto.Size = new System.Drawing.Size(363, 108);
            this.btnGasto.TabIndex = 2;
            this.btnGasto.Text = "Gastos";
            this.btnGasto.UseVisualStyleBackColor = true;
            this.btnGasto.Click += new System.EventHandler(this.btnGasto_Click);
            // 
            // btnPaginaPrincipal
            // 
            this.btnPaginaPrincipal.Location = new System.Drawing.Point(5, 218);
            this.btnPaginaPrincipal.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnPaginaPrincipal.Name = "btnPaginaPrincipal";
            this.btnPaginaPrincipal.Size = new System.Drawing.Size(363, 108);
            this.btnPaginaPrincipal.TabIndex = 1;
            this.btnPaginaPrincipal.Text = "Pagina principal";
            this.btnPaginaPrincipal.UseVisualStyleBackColor = true;
            this.btnPaginaPrincipal.Click += new System.EventHandler(this.btnPaginaPrincipal_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Image = global::vistas.Properties.Resources.image_removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(0, 6);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(373, 151);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.iconButton1);
            this.panel2.Controls.Add(this.btnSalir);
            this.panel2.Controls.Add(this.lblTitulo);
            this.panel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel2.Location = new System.Drawing.Point(381, 2);
            this.panel2.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1541, 157);
            this.panel2.TabIndex = 1;
            // 
            // iconButton1
            // 
            this.iconButton1.IconChar = FontAwesome.Sharp.IconChar.Navicon;
            this.iconButton1.IconColor = System.Drawing.Color.Black;
            this.iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton1.Location = new System.Drawing.Point(1383, 30);
            this.iconButton1.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.Size = new System.Drawing.Size(99, 94);
            this.iconButton1.TabIndex = 3;
            this.iconButton1.UseVisualStyleBackColor = true;
            this.iconButton1.Click += new System.EventHandler(this.iconButton1_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.IconChar = FontAwesome.Sharp.IconChar.Navicon;
            this.btnSalir.IconColor = System.Drawing.Color.Black;
            this.btnSalir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSalir.Location = new System.Drawing.Point(1605, 48);
            this.btnSalir.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(117, 107);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(717, 48);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(248, 38);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Pagina principal";
            // 
            // pnlGanadoHoy
            // 
            this.pnlGanadoHoy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(161)))), ((int)(((byte)(90)))));
            this.pnlGanadoHoy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGanadoHoy.Controls.Add(this.textBox1);
            this.pnlGanadoHoy.Controls.Add(this.panel1);
            this.pnlGanadoHoy.Location = new System.Drawing.Point(405, 185);
            this.pnlGanadoHoy.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.pnlGanadoHoy.Name = "pnlGanadoHoy";
            this.pnlGanadoHoy.Size = new System.Drawing.Size(351, 236);
            this.pnlGanadoHoy.TabIndex = 2;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(23, 128);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(308, 38);
            this.textBox1.TabIndex = 3;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.panel1.Controls.Add(this.lblVendidoHoy);
            this.panel1.Location = new System.Drawing.Point(-3, -1);
            this.panel1.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(477, 82);
            this.panel1.TabIndex = 2;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // lblVendidoHoy
            // 
            this.lblVendidoHoy.AutoSize = true;
            this.lblVendidoHoy.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.lblVendidoHoy.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVendidoHoy.Location = new System.Drawing.Point(85, 11);
            this.lblVendidoHoy.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblVendidoHoy.Name = "lblVendidoHoy";
            this.lblVendidoHoy.Size = new System.Drawing.Size(184, 36);
            this.lblVendidoHoy.TabIndex = 0;
            this.lblVendidoHoy.Text = "Vendido hoy";
            // 
            // pnlClientes
            // 
            this.pnlClientes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(161)))), ((int)(((byte)(90)))));
            this.pnlClientes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlClientes.Controls.Add(this.textBox2);
            this.pnlClientes.Controls.Add(this.panel3);
            this.pnlClientes.Location = new System.Drawing.Point(901, 185);
            this.pnlClientes.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.pnlClientes.Name = "pnlClientes";
            this.pnlClientes.Size = new System.Drawing.Size(353, 236);
            this.pnlClientes.TabIndex = 3;
            // 
            // textBox2
            // 
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox2.Location = new System.Drawing.Point(4, 128);
            this.textBox2.Name = "textBox2";
            this.textBox2.ReadOnly = true;
            this.textBox2.Size = new System.Drawing.Size(344, 38);
            this.textBox2.TabIndex = 4;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.panel3.Controls.Add(this.lblClientes);
            this.panel3.Location = new System.Drawing.Point(-3, -1);
            this.panel3.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(477, 82);
            this.panel3.TabIndex = 3;
            // 
            // lblClientes
            // 
            this.lblClientes.AutoSize = true;
            this.lblClientes.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.lblClientes.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClientes.Location = new System.Drawing.Point(119, 19);
            this.lblClientes.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblClientes.Name = "lblClientes";
            this.lblClientes.Size = new System.Drawing.Size(135, 38);
            this.lblClientes.TabIndex = 1;
            this.lblClientes.Text = "Clientes";
            // 
            // pnlProductoFavorito
            // 
            this.pnlProductoFavorito.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(161)))), ((int)(((byte)(90)))));
            this.pnlProductoFavorito.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlProductoFavorito.Controls.Add(this.textBox3);
            this.pnlProductoFavorito.Controls.Add(this.lblProductoFav);
            this.pnlProductoFavorito.Controls.Add(this.panel4);
            this.pnlProductoFavorito.Location = new System.Drawing.Point(1388, 185);
            this.pnlProductoFavorito.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.pnlProductoFavorito.Name = "pnlProductoFavorito";
            this.pnlProductoFavorito.Size = new System.Drawing.Size(356, 236);
            this.pnlProductoFavorito.TabIndex = 3;
            // 
            // textBox3
            // 
            this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox3.Location = new System.Drawing.Point(3, 129);
            this.textBox3.Name = "textBox3";
            this.textBox3.ReadOnly = true;
            this.textBox3.Size = new System.Drawing.Size(344, 38);
            this.textBox3.TabIndex = 5;
            // 
            // lblProductoFav
            // 
            this.lblProductoFav.AutoSize = true;
            this.lblProductoFav.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.lblProductoFav.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductoFav.Location = new System.Drawing.Point(67, 6);
            this.lblProductoFav.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblProductoFav.Name = "lblProductoFav";
            this.lblProductoFav.Size = new System.Drawing.Size(212, 38);
            this.lblProductoFav.TabIndex = 2;
            this.lblProductoFav.Text = "Producto Fav";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.panel4.Location = new System.Drawing.Point(-3, -1);
            this.panel4.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(477, 82);
            this.panel4.TabIndex = 4;
            // 
            // ctGrafico
            // 
            chartArea1.Name = "ChartArea1";
            this.ctGrafico.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.ctGrafico.Legends.Add(legend1);
            this.ctGrafico.Location = new System.Drawing.Point(531, 508);
            this.ctGrafico.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.ctGrafico.Name = "ctGrafico";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.ctGrafico.Series.Add(series1);
            this.ctGrafico.Size = new System.Drawing.Size(773, 423);
            this.ctGrafico.TabIndex = 4;
            this.ctGrafico.Text = "chart1";
            this.ctGrafico.Click += new System.EventHandler(this.ctGrafico_Click);
            // 
            // btnActualizar
            // 
            this.btnActualizar.BackColor = System.Drawing.Color.Tan;
            this.btnActualizar.Location = new System.Drawing.Point(1355, 668);
            this.btnActualizar.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(476, 78);
            this.btnActualizar.TabIndex = 5;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click_1);
            // 
            // pnlCerrarSesion
            // 
            this.pnlCerrarSesion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCerrarSesion.Controls.Add(this.btnCerrarSesion);
            this.pnlCerrarSesion.Location = new System.Drawing.Point(1591, 166);
            this.pnlCerrarSesion.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.pnlCerrarSesion.Name = "pnlCerrarSesion";
            this.pnlCerrarSesion.Size = new System.Drawing.Size(319, 140);
            this.pnlCerrarSesion.TabIndex = 4;
            this.pnlCerrarSesion.Visible = false;
            // 
            // btnCerrarSesion
            // 
            this.btnCerrarSesion.Location = new System.Drawing.Point(43, 37);
            this.btnCerrarSesion.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(235, 61);
            this.btnCerrarSesion.TabIndex = 0;
            this.btnCerrarSesion.Text = "Cerrar sesion";
            this.btnCerrarSesion.UseVisualStyleBackColor = true;
            this.btnCerrarSesion.Click += new System.EventHandler(this.btnCerrarSesion_Click);
            // 
            // frmPaginaPrincipalEmpleado
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 999);
            this.Controls.Add(this.pnlCerrarSesion);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.ctGrafico);
            this.Controls.Add(this.pnlProductoFavorito);
            this.Controls.Add(this.pnlClientes);
            this.Controls.Add(this.pnlGanadoHoy);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pnlBarraLateral);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5, 7, 5, 7);
            this.Name = "frmPaginaPrincipalEmpleado";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "paginaPrincipal";
            this.Load += new System.EventHandler(this.paginaPrincipal_Load);
            this.pnlBarraLateral.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.pnlGanadoHoy.ResumeLayout(false);
            this.pnlGanadoHoy.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlClientes.ResumeLayout(false);
            this.pnlClientes.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.pnlProductoFavorito.ResumeLayout(false);
            this.pnlProductoFavorito.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ctGrafico)).EndInit();
            this.pnlCerrarSesion.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBarraLateral;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel pnlGanadoHoy;
        private System.Windows.Forms.Panel pnlClientes;
        private System.Windows.Forms.Panel pnlProductoFavorito;
        private System.Windows.Forms.DataVisualization.Charting.Chart ctGrafico;
        private System.Windows.Forms.Button btnPaginaPrincipal;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Button btnGasto;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblVendidoHoy;
        private System.Windows.Forms.Label lblClientes;
        private System.Windows.Forms.Label lblProductoFav;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private FontAwesome.Sharp.IconButton btnSalir;
        private System.Windows.Forms.Panel pnlCerrarSesion;
        private System.Windows.Forms.Button btnCerrarSesion;
        private FontAwesome.Sharp.IconButton iconButton1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
    }
}