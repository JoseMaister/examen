namespace examen
{
    partial class Form1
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
            tabcontrol = new TabControl();
            tabPage1 = new TabPage();
            label1 = new Label();
            label2 = new Label();
            btnEditarPersona = new Button();
            btnAgregarPersona = new Button();
            txtApellido = new TextBox();
            txtNombre = new TextBox();
            dgvPersonas = new DataGridView();
            tabPage2 = new TabPage();
            label4 = new Label();
            Modelo = new Label();
            Marca = new Label();
            VIN = new Label();
            txtMarca = new TextBox();
            cmbPropietario = new ComboBox();
            btnEditarCoche = new Button();
            btnAgregarCoche = new Button();
            txtModelo = new TextBox();
            txtVIN = new TextBox();
            dgvCoches = new DataGridView();
            tabcontrol.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersonas).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCoches).BeginInit();
            SuspendLayout();
            // 
            // tabcontrol
            // 
            tabcontrol.Controls.Add(tabPage1);
            tabcontrol.Controls.Add(tabPage2);
            tabcontrol.Location = new Point(27, 2);
            tabcontrol.Name = "tabcontrol";
            tabcontrol.SelectedIndex = 0;
            tabcontrol.Size = new Size(741, 386);
            tabcontrol.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(btnEditarPersona);
            tabPage1.Controls.Add(btnAgregarPersona);
            tabPage1.Controls.Add(txtApellido);
            tabPage1.Controls.Add(txtNombre);
            tabPage1.Controls.Add(dgvPersonas);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(733, 358);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Personas";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(75, 87);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 15;
            label1.Text = "Apellido";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(75, 32);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 14;
            label2.Text = "Nombre";
            // 
            // btnEditarPersona
            // 
            btnEditarPersona.Location = new Point(280, 79);
            btnEditarPersona.Name = "btnEditarPersona";
            btnEditarPersona.Size = new Size(75, 23);
            btnEditarPersona.TabIndex = 4;
            btnEditarPersona.Text = "Editar";
            btnEditarPersona.UseVisualStyleBackColor = true;
            btnEditarPersona.Click += btnEditarPersona_Click_1;
            // 
            // btnAgregarPersona
            // 
            btnAgregarPersona.Location = new Point(280, 32);
            btnAgregarPersona.Name = "btnAgregarPersona";
            btnAgregarPersona.Size = new Size(75, 23);
            btnAgregarPersona.TabIndex = 3;
            btnAgregarPersona.Text = "Crear";
            btnAgregarPersona.UseVisualStyleBackColor = true;
            btnAgregarPersona.Click += btnAgregarPersona_Click_1;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(138, 79);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(100, 23);
            txtApellido.TabIndex = 2;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(138, 33);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 1;
            // 
            // dgvPersonas
            // 
            dgvPersonas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersonas.Location = new Point(17, 203);
            dgvPersonas.Name = "dgvPersonas";
            dgvPersonas.Size = new Size(695, 150);
            dgvPersonas.TabIndex = 0;
            dgvPersonas.CellClick += dgvPersonas_CellClick;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(label4);
            tabPage2.Controls.Add(Modelo);
            tabPage2.Controls.Add(Marca);
            tabPage2.Controls.Add(VIN);
            tabPage2.Controls.Add(txtMarca);
            tabPage2.Controls.Add(cmbPropietario);
            tabPage2.Controls.Add(btnEditarCoche);
            tabPage2.Controls.Add(btnAgregarCoche);
            tabPage2.Controls.Add(txtModelo);
            tabPage2.Controls.Add(txtVIN);
            tabPage2.Controls.Add(dgvCoches);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(733, 358);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Coches";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(123, 111);
            label4.Name = "label4";
            label4.Size = new Size(65, 15);
            label4.TabIndex = 15;
            label4.Text = "Propietario";
            // 
            // Modelo
            // 
            Modelo.AutoSize = true;
            Modelo.Location = new Point(140, 82);
            Modelo.Name = "Modelo";
            Modelo.Size = new Size(48, 15);
            Modelo.TabIndex = 14;
            Modelo.Text = "Modelo";
            // 
            // Marca
            // 
            Marca.AutoSize = true;
            Marca.Location = new Point(140, 50);
            Marca.Name = "Marca";
            Marca.Size = new Size(40, 15);
            Marca.TabIndex = 13;
            Marca.Text = "Marca";
            // 
            // VIN
            // 
            VIN.AutoSize = true;
            VIN.Location = new Point(140, 24);
            VIN.Name = "VIN";
            VIN.Size = new Size(26, 15);
            VIN.TabIndex = 12;
            VIN.Text = "VIN";
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(201, 50);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(100, 23);
            txtMarca.TabIndex = 11;
            // 
            // cmbPropietario
            // 
            cmbPropietario.FormattingEnabled = true;
            cmbPropietario.Location = new Point(201, 108);
            cmbPropietario.Name = "cmbPropietario";
            cmbPropietario.Size = new Size(121, 23);
            cmbPropietario.TabIndex = 10;
            // 
            // btnEditarCoche
            // 
            btnEditarCoche.Location = new Point(343, 67);
            btnEditarCoche.Name = "btnEditarCoche";
            btnEditarCoche.Size = new Size(75, 23);
            btnEditarCoche.TabIndex = 9;
            btnEditarCoche.Text = "Editar";
            btnEditarCoche.UseVisualStyleBackColor = true;
            btnEditarCoche.Click += btnEditarCoche_Click_1;
            // 
            // btnAgregarCoche
            // 
            btnAgregarCoche.Location = new Point(343, 20);
            btnAgregarCoche.Name = "btnAgregarCoche";
            btnAgregarCoche.Size = new Size(75, 23);
            btnAgregarCoche.TabIndex = 8;
            btnAgregarCoche.Text = "Crear Coche";
            btnAgregarCoche.UseVisualStyleBackColor = true;
            btnAgregarCoche.Click += btnAgregarCoche_Click_1;
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(201, 79);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(100, 23);
            txtModelo.TabIndex = 7;
            // 
            // txtVIN
            // 
            txtVIN.Location = new Point(201, 21);
            txtVIN.Name = "txtVIN";
            txtVIN.Size = new Size(100, 23);
            txtVIN.TabIndex = 6;
            // 
            // dgvCoches
            // 
            dgvCoches.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCoches.Location = new Point(6, 137);
            dgvCoches.Name = "dgvCoches";
            dgvCoches.Size = new Size(695, 150);
            dgvCoches.TabIndex = 5;
            dgvCoches.CellClick += dgvCoches_CellClick;
            dgvCoches.CellContentClick += dgvCoches_CellContentClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabcontrol);
            Name = "Form1";
            Text = "MENU";
            tabcontrol.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersonas).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCoches).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabcontrol;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Button btnEditarPersona;
        private Button btnAgregarPersona;
        private TextBox txtApellido;
        private TextBox txtNombre;
        private DataGridView dgvPersonas;
        private ComboBox cmbPropietario;
        private Button btnEditarCoche;
        private Button btnAgregarCoche;
        private TextBox txtModelo;
        private TextBox txtVIN;
        private DataGridView dgvCoches;
        private TextBox txtMarca;
        private Label label1;
        private Label label2;
        private Label label4;
        private Label Modelo;
        private Label Marca;
        private Label VIN;
    }
}
