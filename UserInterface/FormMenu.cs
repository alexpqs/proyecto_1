namespace UserInterface
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();

            // --- CÓDIGO PARA ALINEAR EL TEXTO Y AÑADIR SEPARACIÓN (Padding) ---

            // Ejemplo aplicado a btnIngreso (Alineación a la izquierda con 15px de padding)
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
            // Lógica aquí...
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
            // Lógica aquí...
        }

        // ---------------------------------------------------------------------
        // --- CONTROLADORES DE EVENTOS FALTANTES (Solucionan todos los errores) ---
        // ---------------------------------------------------------------------

        // Errores anteriores:
        private void btnIngreso_Click(object sender, EventArgs e)
        {
            // Lógica para el botón de Ingreso
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // Lógica para el button5
        }

        private void btnEstado_Click(object sender, EventArgs e)
        {
            // Lógica para el botón de Estado
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Lógica para el button2
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Lógica para el button3
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Lógica para el button4
        }

        private void btnCabecera_Click(object sender, EventArgs e)
        {
            // Lógica para el botón de Cabecera
        }

        private void btnLibro_Click(object sender, EventArgs e)
        {
            // Lógica para el botón de Libro
        }

        // ¡NUEVOS MÉTODOS AÑADIDOS!

        // Error actual: "El nombre 'btnReporte_Click' no existe..."
        private void btnReporte_Click(object sender, EventArgs e)
        {
            // Lógica para el botón de Reporte
        }

        // Error actual: "El nombre 'btnAutor_Click' no existe..."
        private void btnAutor_Click(object sender, EventArgs e)
        {
            // ----------------------------------------------------
            // LÓGICA PARA ABRIR EL FORMULARIO DE AUTOR
            // ----------------------------------------------------
            try
            {
                // El formulario FormAutor debe existir en tu proyecto
                FormAutor frmAutor = new FormAutor();

                // Mostrar el formulario modalmente (bloquea Form1 hasta que se cierre FormAutor)
                frmAutor.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de Autor: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void btnNomina_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}