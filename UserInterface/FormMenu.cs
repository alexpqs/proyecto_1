

namespace UserInterface
{
    public partial class FormMenu : Form
    {

        private bool dragging = false;
        private Point startPoint = new Point(0, 0);

        // --- CONSTANTES Y LÓGICA PARA EL REDIMENSIONAMIENTO ---

        private const int HTCLIENT = 0x1;
        private const int HTCAPTION = 0x2;
        private const int BORDER_SIZE = 10; // El tamaño de la zona del borde para redimensionar

        // Códigos de redimensionamiento de Windows
        private const int HTLEFT = 10;
        private const int HTRIGHT = 11;
        private const int HTTOP = 12;
        private const int HTTOPLEFT = 13;
        private const int HTTOPRIGHT = 14;
        private const int HTBOTTOM = 15;
        private const int HTBOTTOMLEFT = 16;
        private const int HTBOTTOMRIGHT = 17;


        // Sobrescribe el método WndProc para interceptar los mensajes de Windows
        protected override void WndProc(ref Message m)
        {
            const int WM_NCHITTEST = 0x84;

            if (m.Msg == WM_NCHITTEST)
            {
                // Convierte las coordenadas del mensaje al punto del formulario
                Point clientPoint = this.PointToClient(new Point(m.LParam.ToInt32()));

                // 1. Redimensionamiento en las esquinas (mayor prioridad)
                if (clientPoint.Y <= BORDER_SIZE)
                {
                    if (clientPoint.X <= BORDER_SIZE) m.Result = (IntPtr)HTTOPLEFT;
                    else if (clientPoint.X >= this.Width - BORDER_SIZE) m.Result = (IntPtr)HTTOPRIGHT;
                    else m.Result = (IntPtr)HTTOP;
                    return;
                }
                else if (clientPoint.Y >= this.Height - BORDER_SIZE)
                {
                    if (clientPoint.X <= BORDER_SIZE) m.Result = (IntPtr)HTBOTTOMLEFT;
                    else if (clientPoint.X >= this.Width - BORDER_SIZE) m.Result = (IntPtr)HTBOTTOMRIGHT;
                    else m.Result = (IntPtr)HTBOTTOM;
                    return;
                }
                // 2. Redimensionamiento en los lados
                else if (clientPoint.X <= BORDER_SIZE)
                {
                    m.Result = (IntPtr)HTLEFT;
                    return;
                }
                else if (clientPoint.X >= this.Width - BORDER_SIZE)
                {
                    m.Result = (IntPtr)HTRIGHT;
                    return;
                }
                // Si deseas que el panel superior (panelBarraTitulo) también arrastre el formulario
                // puedes añadir aquí la lógica de verificación del área.
            }
            base.WndProc(ref m);
        }

        // --- Lógica de Movimiento (Panel Superior - Arrastre Manual) ---

        private void panelSuperior_MouseDown(object sender, MouseEventArgs e)
        {
            // Nota: Si has llamado a tu panel de barra de título 'panelBarraTitulo' en Designer.cs, 
            // asegúrate de que este manejador esté asociado a ese panel.
            dragging = true;
            startPoint = new Point(e.X, e.Y);
        }

        private void panelSuperior_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragging)
            {
                // Calcula la nueva posición del formulario
                Point p = PointToScreen(e.Location);
                this.Location = new Point(p.X - startPoint.X, p.Y - startPoint.Y);
            }
        }

        private void panelSuperior_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;
        }


        // --- Constructor ---

        public FormMenu()


        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.ResizeRedraw, true);




            if (btnIngreso != null)
            {
                btnIngreso.TextAlign = ContentAlignment.MiddleLeft;
                btnIngreso.Padding = new Padding(15, 0, 0, 0);
            }


        }

        // ---------------------------------------------------------------------
        // --- CONTROLADORES DE EVENTOS DE PANELES/PRESTAMOS/EMPLEADO ---
        // ---------------------------------------------------------------------

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            // Lógica aquí...
        }

        private void panel2_Paint_1(object sender, PaintEventArgs e)
        {
            // Lógica aquí...
        }

        private void btnPrestamo_Click(object sender, EventArgs e)
        {

            try
            {

                this.panelHijo.Controls.Clear();


                FormPrestamo frmPrestamo = new FormPrestamo();

                // 3. Configurar el formulario hijo
                frmPrestamo.TopLevel = false;
                frmPrestamo.FormBorderStyle = FormBorderStyle.None;
                frmPrestamo.Dock = DockStyle.Fill;

                this.panelHijo.Controls.Add(frmPrestamo);

                frmPrestamo.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de Préstamo: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // Lógica aquí...
        }

        private void panelContenedor_Paint(object sender, PaintEventArgs e)
        {
            // Lógica aquí...
        }

        private void btnEmpleado_Click(object sender, EventArgs e)
        {
            try
            {

                this.panelHijo.Controls.Clear();


                FormEmpleado frmEmpleado = new FormEmpleado();

                // 3. Configurar el formulario hijo
                frmEmpleado.TopLevel = false;
                frmEmpleado.FormBorderStyle = FormBorderStyle.None;
                frmEmpleado.Dock = DockStyle.Fill;

                this.panelHijo.Controls.Add(frmEmpleado);

                frmEmpleado.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de Empleado: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnIngreso_Click(object sender, EventArgs e)
        {
            try
            {

                this.panelHijo.Controls.Clear();


                FormIngreso frmIngreso = new FormIngreso();

                // 3. Configurar el formulario hijo
                frmIngreso.TopLevel = false;
                frmIngreso.FormBorderStyle = FormBorderStyle.None;
                frmIngreso.Dock = DockStyle.Fill;

                this.panelHijo.Controls.Add(frmIngreso);

                frmIngreso.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de Ingreso: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Botón de Reporte Contabilidad (Anteriormente button5_Click) ---
        private void btnReporteContabilidad_Click(object sender, EventArgs e)
        {
            try
            {

                this.panelHijo.Controls.Clear();


                FormReporteConta frmReporteConta = new FormReporteConta();

                // 3. Configurar el formulario hijo
                frmReporteConta.TopLevel = false;
                frmReporteConta.FormBorderStyle = FormBorderStyle.None;
                frmReporteConta.Dock = DockStyle.Fill;

                this.panelHijo.Controls.Add(frmReporteConta);

                frmReporteConta.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de Reporte Contabilidad: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEstado_Click(object sender, EventArgs e)
        {
            try
            {

                this.panelHijo.Controls.Clear();


                FormEstado frmEstado = new FormEstado();

                // 3. Configurar el formulario hijo
                frmEstado.TopLevel = false;
                frmEstado.FormBorderStyle = FormBorderStyle.None;
                frmEstado.Dock = DockStyle.Fill;

                this.panelHijo.Controls.Add(frmEstado);

                frmEstado.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de Estado: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Botón de Balance (Anteriormente button2_Click) ---
        private void btnBalance_Click(object sender, EventArgs e)
        {
            try
            {

                this.panelHijo.Controls.Clear();


                FormBalance frmBalance = new FormBalance();

                // 3. Configurar el formulario hijo
                frmBalance.TopLevel = false;
                frmBalance.FormBorderStyle = FormBorderStyle.None;
                frmBalance.Dock = DockStyle.Fill;

                this.panelHijo.Controls.Add(frmBalance);

                frmBalance.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de Balance: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Botón de Cuenta (Anteriormente button3_Click) ---
        private void btnCuenta_Click(object sender, EventArgs e)
        {
            try
            {

                this.panelHijo.Controls.Clear();


                FormCuenta frmCuenta = new FormCuenta();

                // 3. Configurar el formulario hijo
                frmCuenta.TopLevel = false;
                frmCuenta.FormBorderStyle = FormBorderStyle.None;
                frmCuenta.Dock = DockStyle.Fill;

                this.panelHijo.Controls.Add(frmCuenta);

                frmCuenta.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de Cuenta: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Botón de Tipo Cuenta (Anteriormente button4_Click) ---
        private void btnTipoCuenta_Click(object sender, EventArgs e)
        {
            try
            {

                this.panelHijo.Controls.Clear();


                FormTipoCuenta frmTipoCuenta = new FormTipoCuenta();

                // 3. Configurar el formulario hijo
                frmTipoCuenta.TopLevel = false;
                frmTipoCuenta.FormBorderStyle = FormBorderStyle.None;
                frmTipoCuenta.Dock = DockStyle.Fill;

                this.panelHijo.Controls.Add(frmTipoCuenta);

                frmTipoCuenta.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de Tipo Cuenta: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnCabecera_Click(object sender, EventArgs e)
        {
            try
            {

                this.panelHijo.Controls.Clear();


                FormCabecera frmCabecera = new FormCabecera();

                // 3. Configurar el formulario hijo
                frmCabecera.TopLevel = false;
                frmCabecera.FormBorderStyle = FormBorderStyle.None;
                frmCabecera.Dock = DockStyle.Fill;

                this.panelHijo.Controls.Add(frmCabecera);

                frmCabecera.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de Cabecera: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLibro_Click(object sender, EventArgs e)
        {
            try
            {
                this.panelHijo.Controls.Clear();

                FormLibro frmLibro = new FormLibro();

                // 3. Configurar el formulario hijo
                frmLibro.TopLevel = false;
                frmLibro.FormBorderStyle = FormBorderStyle.None;
                frmLibro.Dock = DockStyle.Fill;

                // 4. Añadir el formulario como control al panelHijo
                this.panelHijo.Controls.Add(frmLibro);

                // 5. Mostrar el formulario
                frmLibro.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de Libro: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnReporte_Click(object sender, EventArgs e)
        {

            try
            {
                this.panelHijo.Controls.Clear();

                FormReporte frmReporte = new FormReporte();

                // 3. Configurar el formulario hijo
                frmReporte.TopLevel = false;
                frmReporte.FormBorderStyle = FormBorderStyle.None;
                frmReporte.Dock = DockStyle.Fill;

                // 4. Añadir el formulario como control al panelHijo
                this.panelHijo.Controls.Add(frmReporte);

                // 5. Mostrar el formulario
                frmReporte.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de Reporte: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }


        private void btnAutor_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Limpiar el panelhijo de cualquier control/formulario anterior
                this.panelHijo.Controls.Clear();

                // 2. Crear una nueva instancia del formulario a abrir
                FormAutor frmAutor = new FormAutor();

                // 3. Configurar el formulario para ser un control dentro del panel
                frmAutor.TopLevel = false;
                frmAutor.FormBorderStyle = FormBorderStyle.None;
                frmAutor.Dock = DockStyle.Fill;

                // 4. Añadir el formulario como control al panelhijo
                this.panelHijo.Controls.Add(frmAutor);

                // 5. Mostrar el formulario
                frmAutor.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de Autor: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Botón de Reporte Nómina (Anteriormente button7_Click) ---
        private void btnReporteNomina_Click(object sender, EventArgs e)
        {
            try
            {

                this.panelHijo.Controls.Clear();


                FormReporteNomina frmReporteNomina = new FormReporteNomina();

                // 3. Configurar el formulario hijo
                frmReporteNomina.TopLevel = false;
                frmReporteNomina.FormBorderStyle = FormBorderStyle.None;
                frmReporteNomina.Dock = DockStyle.Fill;

                this.panelHijo.Controls.Add(frmReporteNomina);

                frmReporteNomina.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de Reporte Nómina: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNomina_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        // --- Botón de Cabecera Nómina (Anteriormente button6_Click) ---
        private void btnCabeceraNomina_Click(object sender, EventArgs e)
        {
            try
            {

                this.panelHijo.Controls.Clear();


                FormCabeceraNomina frmCabeceraNomina = new FormCabeceraNomina();

                // 3. Configurar el formulario hijo
                frmCabeceraNomina.TopLevel = false;
                frmCabeceraNomina.FormBorderStyle = FormBorderStyle.None;
                frmCabeceraNomina.Dock = DockStyle.Fill;

                this.panelHijo.Controls.Add(frmCabeceraNomina);

                frmCabeceraNomina.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de Cabecera Nómina: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnValor_Click(object sender, EventArgs e)
        {
            try
            {

                this.panelHijo.Controls.Clear();


                FormValor frmValor = new FormValor();

                // 3. Configurar el formulario hijo
                frmValor.TopLevel = false;
                frmValor.FormBorderStyle = FormBorderStyle.None;
                frmValor.Dock = DockStyle.Fill;

                this.panelHijo.Controls.Add(frmValor);

                frmValor.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de Valor: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();

        }
        // Dentro de la clase partial class FormMenu
        private void button7_Click(object sender, EventArgs e)
        {
            // Lógica para Reporte de Nómina
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // Lógica para Reporte de Contabilidad
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Lógica para Balance
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Lógica para Cuenta
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Lógica para Tipo Cuenta
        }


    }
}