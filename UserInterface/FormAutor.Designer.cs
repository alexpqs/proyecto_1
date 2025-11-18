namespace UserInterface
{
    partial class FormAutor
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
            labelNombre = new Label();
            labelApellido = new Label();
            labelCodigo = new Label();
            btnInsertar = new Button();
            btnBuscar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            txtCodigo = new TextBox();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel1 = new Panel();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // labelNombre
            // 
            labelNombre.AutoSize = true;
            labelNombre.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelNombre.Location = new Point(257, 184);
            labelNombre.Name = "labelNombre";
            labelNombre.Size = new Size(85, 28);
            labelNombre.TabIndex = 0;
            labelNombre.Text = "Nombre";
            // 
            // labelApellido
            // 
            labelApellido.AutoSize = true;
            labelApellido.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelApellido.Location = new Point(256, 253);
            labelApellido.Name = "labelApellido";
            labelApellido.Size = new Size(86, 28);
            labelApellido.TabIndex = 1;
            labelApellido.Text = "Apellido";
            labelApellido.Click += label1_Click;
            // 
            // labelCodigo
            // 
            labelCodigo.AutoSize = true;
            labelCodigo.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelCodigo.Location = new Point(257, 122);
            labelCodigo.Name = "labelCodigo";
            labelCodigo.Size = new Size(77, 28);
            labelCodigo.TabIndex = 2;
            labelCodigo.Text = "Codigo";
            // 
            // btnInsertar
            // 
            btnInsertar.Location = new Point(257, 336);
            btnInsertar.Name = "btnInsertar";
            btnInsertar.Size = new Size(120, 39);
            btnInsertar.TabIndex = 3;
            btnInsertar.Text = "Insertar";
            btnInsertar.UseVisualStyleBackColor = true;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(430, 336);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(120, 39);
            btnBuscar.TabIndex = 4;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(605, 336);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(120, 39);
            btnModificar.TabIndex = 5;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(770, 336);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(120, 39);
            btnEliminar.TabIndex = 6;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(378, 126);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(146, 27);
            txtCodigo.TabIndex = 7;
            txtCodigo.TextChanged += txtCodigo_TextChanged;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(378, 190);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(310, 27);
            txtNombre.TabIndex = 8;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(378, 259);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(310, 27);
            txtApellido.TabIndex = 9;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = SystemColors.Highlight;
            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(966, 57);
            flowLayoutPanel1.TabIndex = 10;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Highlight;
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 57);
            panel1.Name = "panel1";
            panel1.Size = new Size(134, 575);
            panel1.TabIndex = 11;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(283, 393);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(573, 188);
            dataGridView1.TabIndex = 12;
            // 
            // FormAutor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(966, 632);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(txtCodigo);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnBuscar);
            Controls.Add(btnInsertar);
            Controls.Add(labelCodigo);
            Controls.Add(labelApellido);
            Controls.Add(labelNombre);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormAutor";
            Text = "Autor";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelNombre;
        private Label labelApellido;
        private Label labelCodigo;
        private Button btnInsertar;
        private Button btnBuscar;
        private Button btnModificar;
        private Button btnEliminar;
        private TextBox txtCodigo;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel1;
        private DataGridView dataGridView1;
    }
}