namespace UserInterface
{
    partial class FormMenu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelContenedor = new Panel();
            panelMenu = new Panel();
            panelNomina = new Panel();
            button7 = new Button();
            btnValor = new Button();
            button6 = new Button();
            btnEmpleado = new Button();
            btnIngreso = new Button();
            btnNomina = new Button();
            panelContabilidad = new Panel();
            button5 = new Button();
            btnEstado = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            btnContabilidad = new Button();
            panelBiblioteca = new Panel();
            btnReporte = new Button();
            btnPrestamo = new Button();
            btnCabecera = new Button();
            btnLibro = new Button();
            btnAutor = new Button();
            btnBibliotica = new Button();
            panelLogo = new Panel();
            panelBarraTitulo = new Panel();
            panelContenedor.SuspendLayout();
            panelMenu.SuspendLayout();
            panelNomina.SuspendLayout();
            panelContabilidad.SuspendLayout();
            panelBiblioteca.SuspendLayout();
            SuspendLayout();
            // 
            // panelContenedor
            // 
            panelContenedor.BackColor = SystemColors.ActiveCaption;
            panelContenedor.Controls.Add(panelMenu);
            panelContenedor.Controls.Add(panelBarraTitulo);
            panelContenedor.Dock = DockStyle.Fill;
            panelContenedor.Location = new Point(0, 0);
            panelContenedor.Name = "panelContenedor";
            panelContenedor.Size = new Size(840, 677);
            panelContenedor.TabIndex = 0;
            panelContenedor.Paint += panelContenedor_Paint;
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(37, 54, 75);
            panelMenu.Controls.Add(panelNomina);
            panelMenu.Controls.Add(btnNomina);
            panelMenu.Controls.Add(panelContabilidad);
            panelMenu.Controls.Add(btnContabilidad);
            panelMenu.Controls.Add(panelBiblioteca);
            panelMenu.Controls.Add(btnBibliotica);
            panelMenu.Controls.Add(panelLogo);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 40);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(240, 637);
            panelMenu.TabIndex = 1;
            panelMenu.Paint += panel1_Paint;
            // 
            // panelNomina
            // 
            panelNomina.Controls.Add(button7);
            panelNomina.Controls.Add(btnValor);
            panelNomina.Controls.Add(button6);
            panelNomina.Controls.Add(btnEmpleado);
            panelNomina.Controls.Add(btnIngreso);
            panelNomina.Dock = DockStyle.Top;
            panelNomina.Location = new Point(0, 470);
            panelNomina.Name = "panelNomina";
            panelNomina.Size = new Size(240, 155);
            panelNomina.TabIndex = 7;
            // 
            // button7
            // 
            button7.Dock = DockStyle.Top;
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Segoe UI Symbol", 11.25F);
            button7.ForeColor = SystemColors.AppWorkspace;
            button7.Location = new Point(0, 109);
            button7.Name = "button7";
            button7.Padding = new Padding(40, 0, 0, 0);
            button7.RightToLeft = RightToLeft.No;
            button7.Size = new Size(240, 26);
            button7.TabIndex = 6;
            button7.Text = "Reporte";
            button7.TextAlign = ContentAlignment.MiddleLeft;
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // btnValor
            // 
            btnValor.Dock = DockStyle.Top;
            btnValor.FlatAppearance.BorderSize = 0;
            btnValor.FlatStyle = FlatStyle.Flat;
            btnValor.Font = new Font("Segoe UI Symbol", 11.25F);
            btnValor.ForeColor = SystemColors.AppWorkspace;
            btnValor.Location = new Point(0, 83);
            btnValor.Name = "btnValor";
            btnValor.Padding = new Padding(40, 0, 0, 0);
            btnValor.RightToLeft = RightToLeft.No;
            btnValor.Size = new Size(240, 26);
            btnValor.TabIndex = 5;
            btnValor.Text = "Valor";
            btnValor.TextAlign = ContentAlignment.MiddleLeft;
            btnValor.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.Dock = DockStyle.Top;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI Symbol", 11.25F);
            button6.ForeColor = SystemColors.AppWorkspace;
            button6.Location = new Point(0, 57);
            button6.Name = "button6";
            button6.Padding = new Padding(40, 0, 0, 0);
            button6.RightToLeft = RightToLeft.No;
            button6.Size = new Size(240, 26);
            button6.TabIndex = 4;
            button6.Text = "Cabecera";
            button6.TextAlign = ContentAlignment.MiddleLeft;
            button6.UseVisualStyleBackColor = true;
            // 
            // btnEmpleado
            // 
            btnEmpleado.Dock = DockStyle.Top;
            btnEmpleado.FlatAppearance.BorderSize = 0;
            btnEmpleado.FlatStyle = FlatStyle.Flat;
            btnEmpleado.Font = new Font("Segoe UI Symbol", 11.25F);
            btnEmpleado.ForeColor = SystemColors.AppWorkspace;
            btnEmpleado.Location = new Point(0, 31);
            btnEmpleado.Name = "btnEmpleado";
            btnEmpleado.Padding = new Padding(40, 0, 0, 0);
            btnEmpleado.RightToLeft = RightToLeft.No;
            btnEmpleado.Size = new Size(240, 26);
            btnEmpleado.TabIndex = 3;
            btnEmpleado.Text = "Empleado";
            btnEmpleado.TextAlign = ContentAlignment.MiddleLeft;
            btnEmpleado.UseVisualStyleBackColor = true;
            btnEmpleado.Click += btnEmpleado_Click;
            // 
            // btnIngreso
            // 
            btnIngreso.Dock = DockStyle.Top;
            btnIngreso.FlatAppearance.BorderSize = 0;
            btnIngreso.FlatStyle = FlatStyle.Flat;
            btnIngreso.Font = new Font("Segoe UI Symbol", 11.25F);
            btnIngreso.ForeColor = SystemColors.AppWorkspace;
            btnIngreso.Location = new Point(0, 0);
            btnIngreso.Name = "btnIngreso";
            btnIngreso.Padding = new Padding(40, 0, 0, 0);
            btnIngreso.RightToLeft = RightToLeft.No;
            btnIngreso.Size = new Size(240, 31);
            btnIngreso.TabIndex = 2;
            btnIngreso.Text = "Ingreso";
            btnIngreso.TextAlign = ContentAlignment.MiddleLeft;
            btnIngreso.UseVisualStyleBackColor = true;
            btnIngreso.Click += btnIngreso_Click;
            // 
            // btnNomina
            // 
            btnNomina.Dock = DockStyle.Top;
            btnNomina.FlatAppearance.BorderSize = 0;
            btnNomina.FlatStyle = FlatStyle.Flat;
            btnNomina.Font = new Font("Segoe UI Symbol", 11.25F, FontStyle.Bold);
            btnNomina.ForeColor = SystemColors.AppWorkspace;
            btnNomina.Location = new Point(0, 425);
            btnNomina.Name = "btnNomina";
            btnNomina.Padding = new Padding(15, 0, 0, 0);
            btnNomina.Size = new Size(240, 45);
            btnNomina.TabIndex = 6;
            btnNomina.Text = "Nomina";
            btnNomina.TextAlign = ContentAlignment.MiddleLeft;
            btnNomina.UseVisualStyleBackColor = true;
            btnNomina.Click += btnNomina_Click;
            // 
            // panelContabilidad
            // 
            panelContabilidad.Controls.Add(button5);
            panelContabilidad.Controls.Add(btnEstado);
            panelContabilidad.Controls.Add(button2);
            panelContabilidad.Controls.Add(button3);
            panelContabilidad.Controls.Add(button4);
            panelContabilidad.Dock = DockStyle.Top;
            panelContabilidad.Location = new Point(0, 290);
            panelContabilidad.Name = "panelContabilidad";
            panelContabilidad.Size = new Size(240, 135);
            panelContabilidad.TabIndex = 5;
            // 
            // button5
            // 
            button5.Dock = DockStyle.Top;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI Symbol", 11.25F);
            button5.ForeColor = SystemColors.AppWorkspace;
            button5.Location = new Point(0, 104);
            button5.Name = "button5";
            button5.Padding = new Padding(40, 0, 0, 0);
            button5.RightToLeft = RightToLeft.No;
            button5.Size = new Size(240, 26);
            button5.TabIndex = 6;
            button5.Text = "Reporte";
            button5.TextAlign = ContentAlignment.MiddleLeft;
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // btnEstado
            // 
            btnEstado.Dock = DockStyle.Top;
            btnEstado.FlatAppearance.BorderSize = 0;
            btnEstado.FlatStyle = FlatStyle.Flat;
            btnEstado.Font = new Font("Segoe UI Symbol", 11.25F);
            btnEstado.ForeColor = SystemColors.AppWorkspace;
            btnEstado.Location = new Point(0, 78);
            btnEstado.Name = "btnEstado";
            btnEstado.Padding = new Padding(40, 0, 0, 0);
            btnEstado.RightToLeft = RightToLeft.No;
            btnEstado.Size = new Size(240, 26);
            btnEstado.TabIndex = 5;
            btnEstado.Text = "Estado";
            btnEstado.TextAlign = ContentAlignment.MiddleLeft;
            btnEstado.UseVisualStyleBackColor = true;
            btnEstado.Click += btnEstado_Click;
            // 
            // button2
            // 
            button2.Dock = DockStyle.Top;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Symbol", 11.25F);
            button2.ForeColor = SystemColors.AppWorkspace;
            button2.Location = new Point(0, 52);
            button2.Name = "button2";
            button2.Padding = new Padding(40, 0, 0, 0);
            button2.RightToLeft = RightToLeft.No;
            button2.Size = new Size(240, 26);
            button2.TabIndex = 4;
            button2.Text = "Balance";
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Dock = DockStyle.Top;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI Symbol", 11.25F);
            button3.ForeColor = SystemColors.AppWorkspace;
            button3.Location = new Point(0, 26);
            button3.Name = "button3";
            button3.Padding = new Padding(40, 0, 0, 0);
            button3.RightToLeft = RightToLeft.No;
            button3.Size = new Size(240, 26);
            button3.TabIndex = 3;
            button3.Text = "Cuenta";
            button3.TextAlign = ContentAlignment.MiddleLeft;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Dock = DockStyle.Top;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI Symbol", 11.25F);
            button4.ForeColor = SystemColors.AppWorkspace;
            button4.Location = new Point(0, 0);
            button4.Name = "button4";
            button4.Padding = new Padding(40, 0, 0, 0);
            button4.RightToLeft = RightToLeft.No;
            button4.Size = new Size(240, 26);
            button4.TabIndex = 2;
            button4.Text = "Tipo Cuenta";
            button4.TextAlign = ContentAlignment.MiddleLeft;
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // btnContabilidad
            // 
            btnContabilidad.Dock = DockStyle.Top;
            btnContabilidad.FlatAppearance.BorderSize = 0;
            btnContabilidad.FlatStyle = FlatStyle.Flat;
            btnContabilidad.Font = new Font("Segoe UI Symbol", 11.25F, FontStyle.Bold);
            btnContabilidad.ForeColor = SystemColors.AppWorkspace;
            btnContabilidad.Location = new Point(0, 245);
            btnContabilidad.Name = "btnContabilidad";
            btnContabilidad.Padding = new Padding(15, 0, 0, 0);
            btnContabilidad.Size = new Size(240, 45);
            btnContabilidad.TabIndex = 4;
            btnContabilidad.Text = "Contabilidad";
            btnContabilidad.TextAlign = ContentAlignment.MiddleLeft;
            btnContabilidad.UseVisualStyleBackColor = true;
            // 
            // panelBiblioteca
            // 
            panelBiblioteca.Controls.Add(btnReporte);
            panelBiblioteca.Controls.Add(btnPrestamo);
            panelBiblioteca.Controls.Add(btnCabecera);
            panelBiblioteca.Controls.Add(btnLibro);
            panelBiblioteca.Controls.Add(btnAutor);
            panelBiblioteca.Dock = DockStyle.Top;
            panelBiblioteca.Location = new Point(0, 115);
            panelBiblioteca.Name = "panelBiblioteca";
            panelBiblioteca.Size = new Size(240, 130);
            panelBiblioteca.TabIndex = 2;
            panelBiblioteca.Paint += panel2_Paint_1;
            // 
            // btnReporte
            // 
            btnReporte.Dock = DockStyle.Top;
            btnReporte.FlatAppearance.BorderSize = 0;
            btnReporte.FlatStyle = FlatStyle.Flat;
            btnReporte.Font = new Font("Segoe UI Symbol", 11.25F);
            btnReporte.ForeColor = SystemColors.AppWorkspace;
            btnReporte.Location = new Point(0, 104);
            btnReporte.Name = "btnReporte";
            btnReporte.Padding = new Padding(40, 0, 0, 0);
            btnReporte.RightToLeft = RightToLeft.No;
            btnReporte.Size = new Size(240, 26);
            btnReporte.TabIndex = 6;
            btnReporte.Text = "Reporte";
            btnReporte.TextAlign = ContentAlignment.MiddleLeft;
            btnReporte.UseVisualStyleBackColor = true;
            btnReporte.Click += btnReporte_Click;
            // 
            // btnPrestamo
            // 
            btnPrestamo.Dock = DockStyle.Top;
            btnPrestamo.FlatAppearance.BorderSize = 0;
            btnPrestamo.FlatStyle = FlatStyle.Flat;
            btnPrestamo.Font = new Font("Segoe UI Symbol", 11.25F);
            btnPrestamo.ForeColor = SystemColors.AppWorkspace;
            btnPrestamo.Location = new Point(0, 78);
            btnPrestamo.Name = "btnPrestamo";
            btnPrestamo.Padding = new Padding(40, 0, 0, 0);
            btnPrestamo.RightToLeft = RightToLeft.No;
            btnPrestamo.Size = new Size(240, 26);
            btnPrestamo.TabIndex = 5;
            btnPrestamo.Text = "Prestamo";
            btnPrestamo.TextAlign = ContentAlignment.MiddleLeft;
            btnPrestamo.UseVisualStyleBackColor = true;
            btnPrestamo.Click += btnPrestamo_Click;
            // 
            // btnCabecera
            // 
            btnCabecera.Dock = DockStyle.Top;
            btnCabecera.FlatAppearance.BorderSize = 0;
            btnCabecera.FlatStyle = FlatStyle.Flat;
            btnCabecera.Font = new Font("Segoe UI Symbol", 11.25F);
            btnCabecera.ForeColor = SystemColors.AppWorkspace;
            btnCabecera.Location = new Point(0, 52);
            btnCabecera.Name = "btnCabecera";
            btnCabecera.Padding = new Padding(40, 0, 0, 0);
            btnCabecera.RightToLeft = RightToLeft.No;
            btnCabecera.Size = new Size(240, 26);
            btnCabecera.TabIndex = 4;
            btnCabecera.Text = "Cabecera";
            btnCabecera.TextAlign = ContentAlignment.MiddleLeft;
            btnCabecera.UseVisualStyleBackColor = true;
            btnCabecera.Click += btnCabecera_Click;
            // 
            // btnLibro
            // 
            btnLibro.Dock = DockStyle.Top;
            btnLibro.FlatAppearance.BorderSize = 0;
            btnLibro.FlatStyle = FlatStyle.Flat;
            btnLibro.Font = new Font("Segoe UI Symbol", 11.25F);
            btnLibro.ForeColor = SystemColors.AppWorkspace;
            btnLibro.Location = new Point(0, 26);
            btnLibro.Name = "btnLibro";
            btnLibro.Padding = new Padding(40, 0, 0, 0);
            btnLibro.RightToLeft = RightToLeft.No;
            btnLibro.Size = new Size(240, 26);
            btnLibro.TabIndex = 3;
            btnLibro.Text = "Libro";
            btnLibro.TextAlign = ContentAlignment.MiddleLeft;
            btnLibro.UseVisualStyleBackColor = true;
            btnLibro.Click += btnLibro_Click;
            // 
            // btnAutor
            // 
            btnAutor.Dock = DockStyle.Top;
            btnAutor.FlatAppearance.BorderSize = 0;
            btnAutor.FlatStyle = FlatStyle.Flat;
            btnAutor.Font = new Font("Segoe UI Symbol", 11.25F);
            btnAutor.ForeColor = SystemColors.AppWorkspace;
            btnAutor.Location = new Point(0, 0);
            btnAutor.Name = "btnAutor";
            btnAutor.Padding = new Padding(40, 0, 0, 0);
            btnAutor.RightToLeft = RightToLeft.No;
            btnAutor.Size = new Size(240, 26);
            btnAutor.TabIndex = 2;
            btnAutor.Text = "Autor";
            btnAutor.TextAlign = ContentAlignment.MiddleLeft;
            btnAutor.UseVisualStyleBackColor = true;
            btnAutor.Click += btnAutor_Click;
            // 
            // btnBibliotica
            // 
            btnBibliotica.Dock = DockStyle.Top;
            btnBibliotica.FlatAppearance.BorderSize = 0;
            btnBibliotica.FlatStyle = FlatStyle.Flat;
            btnBibliotica.Font = new Font("Segoe UI Symbol", 11.25F, FontStyle.Bold);
            btnBibliotica.ForeColor = SystemColors.AppWorkspace;
            btnBibliotica.Location = new Point(0, 70);
            btnBibliotica.Name = "btnBibliotica";
            btnBibliotica.Padding = new Padding(15, 0, 0, 0);
            btnBibliotica.Size = new Size(240, 45);
            btnBibliotica.TabIndex = 3;
            btnBibliotica.Text = "Biblioteca";
            btnBibliotica.TextAlign = ContentAlignment.MiddleLeft;
            btnBibliotica.UseVisualStyleBackColor = true;
            // 
            // panelLogo
            // 
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Location = new Point(0, 0);
            panelLogo.Name = "panelLogo";
            panelLogo.Size = new Size(240, 70);
            panelLogo.TabIndex = 2;
            // 
            // panelBarraTitulo
            // 
            panelBarraTitulo.BackColor = Color.FromArgb(0, 100, 182);
            panelBarraTitulo.Dock = DockStyle.Top;
            panelBarraTitulo.Location = new Point(0, 0);
            panelBarraTitulo.Name = "panelBarraTitulo";
            panelBarraTitulo.Size = new Size(840, 40);
            panelBarraTitulo.TabIndex = 0;
            // 
            // FormMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(840, 677);
            Controls.Add(panelContenedor);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panelContenedor.ResumeLayout(false);
            panelMenu.ResumeLayout(false);
            panelNomina.ResumeLayout(false);
            panelContabilidad.ResumeLayout(false);
            panelBiblioteca.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelContenedor;
        private Panel panelMenu;
        private Panel panelBarraTitulo;
        private Panel panelLogo;
        private Panel panelBiblioteca;
        private Button btnLibro;
        private Button btnAutor;
        private Button btnBibliotica;
        private Button btnPrestamo;
        private Button btnCabecera;
        private Panel panelContabilidad;
        private Button btnEstado;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button btnContabilidad;
        private Button btnReporte;
        private Panel panelNomina;
        private Button btnValor;
        private Button button6;
        private Button btnEmpleado;
        private Button btnIngreso;
        private Button btnNomina;
        private Button button7;
        private Button button5;
    }
}
