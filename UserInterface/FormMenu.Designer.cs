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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMenu));
            panelContenedor = new Panel();
            panelHijo = new Panel();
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
            label1 = new Label();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            panelContenedor.SuspendLayout();
            panelMenu.SuspendLayout();
            panelNomina.SuspendLayout();
            panelContabilidad.SuspendLayout();
            panelBiblioteca.SuspendLayout();
            panelBarraTitulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panelContenedor
            // 
            panelContenedor.BackColor = SystemColors.ActiveCaption;
            panelContenedor.Controls.Add(panelHijo);
            panelContenedor.Controls.Add(panelMenu);
            panelContenedor.Controls.Add(panelBarraTitulo);
            panelContenedor.Dock = DockStyle.Fill;
            panelContenedor.Location = new Point(0, 0);
            panelContenedor.Margin = new Padding(3, 4, 3, 4);
            panelContenedor.Name = "panelContenedor";
            panelContenedor.Size = new Size(1250, 903);
            panelContenedor.TabIndex = 0;
            panelContenedor.Paint += panelContenedor_Paint;
            // 
            // panelHijo
            // 
            panelHijo.BackColor = Color.FromArgb(235, 236, 236);
            panelHijo.Dock = DockStyle.Fill;
            panelHijo.Location = new Point(274, 53);
            panelHijo.Name = "panelHijo";
            panelHijo.Size = new Size(976, 850);
            panelHijo.TabIndex = 2;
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
            panelMenu.Location = new Point(0, 53);
            panelMenu.Margin = new Padding(3, 4, 3, 4);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(274, 850);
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
            panelNomina.Location = new Point(0, 626);
            panelNomina.Margin = new Padding(3, 4, 3, 4);
            panelNomina.Name = "panelNomina";
            panelNomina.Size = new Size(274, 207);
            panelNomina.TabIndex = 7;
            // 
            // button7
            // 
            button7.Dock = DockStyle.Top;
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Segoe UI Symbol", 11.25F);
            button7.ForeColor = SystemColors.AppWorkspace;
            button7.Location = new Point(0, 146);
            button7.Margin = new Padding(3, 4, 3, 4);
            button7.Name = "button7";
            button7.Padding = new Padding(46, 0, 0, 0);
            button7.RightToLeft = RightToLeft.No;
            button7.Size = new Size(274, 35);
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
            btnValor.Location = new Point(0, 111);
            btnValor.Margin = new Padding(3, 4, 3, 4);
            btnValor.Name = "btnValor";
            btnValor.Padding = new Padding(46, 0, 0, 0);
            btnValor.RightToLeft = RightToLeft.No;
            btnValor.Size = new Size(274, 35);
            btnValor.TabIndex = 5;
            btnValor.Text = "Valor";
            btnValor.TextAlign = ContentAlignment.MiddleLeft;
            btnValor.UseVisualStyleBackColor = true;
            btnValor.Click += btnValor_Click;
            // 
            // button6
            // 
            button6.Dock = DockStyle.Top;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI Symbol", 11.25F);
            button6.ForeColor = SystemColors.AppWorkspace;
            button6.Location = new Point(0, 76);
            button6.Margin = new Padding(3, 4, 3, 4);
            button6.Name = "button6";
            button6.Padding = new Padding(46, 0, 0, 0);
            button6.RightToLeft = RightToLeft.No;
            button6.Size = new Size(274, 35);
            button6.TabIndex = 4;
            button6.Text = "Cabecera";
            button6.TextAlign = ContentAlignment.MiddleLeft;
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // btnEmpleado
            // 
            btnEmpleado.Dock = DockStyle.Top;
            btnEmpleado.FlatAppearance.BorderSize = 0;
            btnEmpleado.FlatStyle = FlatStyle.Flat;
            btnEmpleado.Font = new Font("Segoe UI Symbol", 11.25F);
            btnEmpleado.ForeColor = SystemColors.AppWorkspace;
            btnEmpleado.Location = new Point(0, 41);
            btnEmpleado.Margin = new Padding(3, 4, 3, 4);
            btnEmpleado.Name = "btnEmpleado";
            btnEmpleado.Padding = new Padding(46, 0, 0, 0);
            btnEmpleado.RightToLeft = RightToLeft.No;
            btnEmpleado.Size = new Size(274, 35);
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
            btnIngreso.Margin = new Padding(3, 4, 3, 4);
            btnIngreso.Name = "btnIngreso";
            btnIngreso.Padding = new Padding(46, 0, 0, 0);
            btnIngreso.RightToLeft = RightToLeft.No;
            btnIngreso.Size = new Size(274, 41);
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
            btnNomina.Location = new Point(0, 566);
            btnNomina.Margin = new Padding(3, 4, 3, 4);
            btnNomina.Name = "btnNomina";
            btnNomina.Padding = new Padding(17, 0, 0, 0);
            btnNomina.Size = new Size(274, 60);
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
            panelContabilidad.Location = new Point(0, 386);
            panelContabilidad.Margin = new Padding(3, 4, 3, 4);
            panelContabilidad.Name = "panelContabilidad";
            panelContabilidad.Size = new Size(274, 180);
            panelContabilidad.TabIndex = 5;
            // 
            // button5
            // 
            button5.Dock = DockStyle.Top;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI Symbol", 11.25F);
            button5.ForeColor = SystemColors.AppWorkspace;
            button5.Location = new Point(0, 140);
            button5.Margin = new Padding(3, 4, 3, 4);
            button5.Name = "button5";
            button5.Padding = new Padding(46, 0, 0, 0);
            button5.RightToLeft = RightToLeft.No;
            button5.Size = new Size(274, 35);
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
            btnEstado.Location = new Point(0, 105);
            btnEstado.Margin = new Padding(3, 4, 3, 4);
            btnEstado.Name = "btnEstado";
            btnEstado.Padding = new Padding(46, 0, 0, 0);
            btnEstado.RightToLeft = RightToLeft.No;
            btnEstado.Size = new Size(274, 35);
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
            button2.Location = new Point(0, 70);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Padding = new Padding(46, 0, 0, 0);
            button2.RightToLeft = RightToLeft.No;
            button2.Size = new Size(274, 35);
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
            button3.Location = new Point(0, 35);
            button3.Margin = new Padding(3, 4, 3, 4);
            button3.Name = "button3";
            button3.Padding = new Padding(46, 0, 0, 0);
            button3.RightToLeft = RightToLeft.No;
            button3.Size = new Size(274, 35);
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
            button4.Margin = new Padding(3, 4, 3, 4);
            button4.Name = "button4";
            button4.Padding = new Padding(46, 0, 0, 0);
            button4.RightToLeft = RightToLeft.No;
            button4.Size = new Size(274, 35);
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
            btnContabilidad.Location = new Point(0, 326);
            btnContabilidad.Margin = new Padding(3, 4, 3, 4);
            btnContabilidad.Name = "btnContabilidad";
            btnContabilidad.Padding = new Padding(17, 0, 0, 0);
            btnContabilidad.Size = new Size(274, 60);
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
            panelBiblioteca.Location = new Point(0, 153);
            panelBiblioteca.Margin = new Padding(3, 4, 3, 4);
            panelBiblioteca.Name = "panelBiblioteca";
            panelBiblioteca.Size = new Size(274, 173);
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
            btnReporte.Location = new Point(0, 140);
            btnReporte.Margin = new Padding(3, 4, 3, 4);
            btnReporte.Name = "btnReporte";
            btnReporte.Padding = new Padding(46, 0, 0, 0);
            btnReporte.RightToLeft = RightToLeft.No;
            btnReporte.Size = new Size(274, 35);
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
            btnPrestamo.Location = new Point(0, 105);
            btnPrestamo.Margin = new Padding(3, 4, 3, 4);
            btnPrestamo.Name = "btnPrestamo";
            btnPrestamo.Padding = new Padding(46, 0, 0, 0);
            btnPrestamo.RightToLeft = RightToLeft.No;
            btnPrestamo.Size = new Size(274, 35);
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
            btnCabecera.Location = new Point(0, 70);
            btnCabecera.Margin = new Padding(3, 4, 3, 4);
            btnCabecera.Name = "btnCabecera";
            btnCabecera.Padding = new Padding(46, 0, 0, 0);
            btnCabecera.RightToLeft = RightToLeft.No;
            btnCabecera.Size = new Size(274, 35);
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
            btnLibro.Location = new Point(0, 35);
            btnLibro.Margin = new Padding(3, 4, 3, 4);
            btnLibro.Name = "btnLibro";
            btnLibro.Padding = new Padding(46, 0, 0, 0);
            btnLibro.RightToLeft = RightToLeft.No;
            btnLibro.Size = new Size(274, 35);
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
            btnAutor.Margin = new Padding(3, 4, 3, 4);
            btnAutor.Name = "btnAutor";
            btnAutor.Padding = new Padding(46, 0, 0, 0);
            btnAutor.RightToLeft = RightToLeft.No;
            btnAutor.Size = new Size(274, 35);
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
            btnBibliotica.Location = new Point(0, 93);
            btnBibliotica.Margin = new Padding(3, 4, 3, 4);
            btnBibliotica.Name = "btnBibliotica";
            btnBibliotica.Padding = new Padding(17, 0, 0, 0);
            btnBibliotica.Size = new Size(274, 60);
            btnBibliotica.TabIndex = 3;
            btnBibliotica.Text = "Biblioteca";
            btnBibliotica.TextAlign = ContentAlignment.MiddleLeft;
            btnBibliotica.UseVisualStyleBackColor = true;
            // 
            // panelLogo
            // 
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Location = new Point(0, 0);
            panelLogo.Margin = new Padding(3, 4, 3, 4);
            panelLogo.Name = "panelLogo";
            panelLogo.Size = new Size(274, 93);
            panelLogo.TabIndex = 2;
            // 
            // panelBarraTitulo
            // 
            panelBarraTitulo.BackColor = Color.FromArgb(46, 64, 87);
            panelBarraTitulo.Controls.Add(label1);
            panelBarraTitulo.Controls.Add(pictureBox2);
            panelBarraTitulo.Controls.Add(pictureBox1);
            panelBarraTitulo.Dock = DockStyle.Top;
            panelBarraTitulo.Location = new Point(0, 0);
            panelBarraTitulo.Margin = new Padding(3, 4, 3, 4);
            panelBarraTitulo.Name = "panelBarraTitulo";
            panelBarraTitulo.Size = new Size(1250, 53);
            panelBarraTitulo.TabIndex = 0;
            panelBarraTitulo.MouseDown += panelSuperior_MouseDown;
            panelBarraTitulo.MouseMove += panelSuperior_MouseMove;
            panelBarraTitulo.MouseUp += panelSuperior_MouseUp;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Symbol", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.AppWorkspace;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(61, 25);
            label1.TabIndex = 2;
            label1.Text = "Menu";
            label1.Click += label1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(1152, 9);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(44, 38);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.cancel_24dp_E3E3E3_FILL0_wght400_GRAD0_opsz24;
            pictureBox1.Location = new Point(1202, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(36, 38);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // FormMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1250, 903);
            Controls.Add(panelContenedor);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormMenu";
            Opacity = 0.9D;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panelContenedor.ResumeLayout(false);
            panelMenu.ResumeLayout(false);
            panelNomina.ResumeLayout(false);
            panelContabilidad.ResumeLayout(false);
            panelBiblioteca.ResumeLayout(false);
            panelBarraTitulo.ResumeLayout(false);
            panelBarraTitulo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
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
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Label label1;
        private Panel panelHijo;
    }
}
