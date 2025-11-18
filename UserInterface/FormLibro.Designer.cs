namespace UserInterface
{
    partial class FormLibro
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
            dataGridView1 = new DataGridView();
            txtApellido = new TextBox();
            txtNombre = new TextBox();
            txtCodigo = new TextBox();
            btnEliminar = new Button();
            btnModificar = new Button();
            btnBuscar = new Button();
            btnInsertar = new Button();
            labelISBN = new Label();
            labelValor = new Label();
            labelTitulo = new Label();
            panel1 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            textBox1 = new TextBox();
            labelDescripcion = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(313, 436);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(573, 188);
            dataGridView1.TabIndex = 23;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(463, 252);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(254, 27);
            txtApellido.TabIndex = 22;
            txtApellido.TextChanged += txtApellido_TextChanged;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(403, 185);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(314, 27);
            txtNombre.TabIndex = 21;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(403, 121);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(146, 27);
            txtCodigo.TabIndex = 20;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(800, 379);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(120, 39);
            btnEliminar.TabIndex = 19;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(635, 379);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(120, 39);
            btnModificar.TabIndex = 18;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(468, 379);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(120, 39);
            btnBuscar.TabIndex = 17;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // btnInsertar
            // 
            btnInsertar.Location = new Point(287, 379);
            btnInsertar.Name = "btnInsertar";
            btnInsertar.Size = new Size(120, 39);
            btnInsertar.TabIndex = 16;
            btnInsertar.Text = "Insertar";
            btnInsertar.UseVisualStyleBackColor = true;
            // 
            // labelISBN
            // 
            labelISBN.AutoSize = true;
            labelISBN.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelISBN.Location = new Point(282, 117);
            labelISBN.Name = "labelISBN";
            labelISBN.Size = new Size(54, 28);
            labelISBN.TabIndex = 15;
            labelISBN.Text = "ISBN";
            // 
            // labelValor
            // 
            labelValor.AutoSize = true;
            labelValor.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelValor.Location = new Point(281, 248);
            labelValor.Name = "labelValor";
            labelValor.Size = new Size(145, 28);
            labelValor.TabIndex = 14;
            labelValor.Text = "Valor Prestamo";
            labelValor.Click += labelValor_Click;
            // 
            // labelTitulo
            // 
            labelTitulo.AutoSize = true;
            labelTitulo.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelTitulo.Location = new Point(282, 179);
            labelTitulo.Name = "labelTitulo";
            labelTitulo.Size = new Size(62, 28);
            labelTitulo.TabIndex = 13;
            labelTitulo.Text = "Titulo";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(124, 134, 255);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 57);
            panel1.Name = "panel1";
            panel1.Size = new Size(134, 614);
            panel1.TabIndex = 25;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.FromArgb(124, 134, 255);
            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1059, 57);
            flowLayoutPanel1.TabIndex = 24;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(464, 325);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(253, 27);
            textBox1.TabIndex = 27;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // labelDescripcion
            // 
            labelDescripcion.AutoSize = true;
            labelDescripcion.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDescripcion.Location = new Point(281, 321);
            labelDescripcion.Name = "labelDescripcion";
            labelDescripcion.Size = new Size(114, 28);
            labelDescripcion.TabIndex = 28;
            labelDescripcion.Text = "Descripción";
            labelDescripcion.Click += label1_Click_1;
            // 
            // FormLibro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(218, 178, 255);
            ClientSize = new Size(1059, 671);
            Controls.Add(labelDescripcion);
            Controls.Add(textBox1);
            Controls.Add(panel1);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(dataGridView1);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(txtCodigo);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnBuscar);
            Controls.Add(btnInsertar);
            Controls.Add(labelISBN);
            Controls.Add(labelValor);
            Controls.Add(labelTitulo);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormLibro";
            Text = "FormLibro";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox txtApellido;
        private TextBox txtNombre;
        private TextBox txtCodigo;
        private Button btnEliminar;
        private Button btnModificar;
        private Button btnBuscar;
        private Button btnInsertar;
        private Label labelISBN;
        private Label labelValor;
        private Label labelTitulo;
        private Panel panel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private TextBox textBox1;
        private Label labelDescripcion;
    }
}