namespace ProyectoDefinitvo___Northwind.FormulariosDeProyecto.Dialogos
{
    partial class ActualizarSuplidorDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ActualizarSuplidorDialog));
            txtRegion = new TextBox();
            txtFax = new TextBox();
            txtTelefono = new MaskedTextBox();
            txtCodigoPostal = new MaskedTextBox();
            cbxCiudad = new ComboBox();
            cbxPais = new ComboBox();
            cbxPuestoRepresentante = new ComboBox();
            label11 = new Label();
            txtHomepage = new TextBox();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            txtDireccion = new TextBox();
            label3 = new Label();
            label2 = new Label();
            txtRepresentante = new TextBox();
            label1 = new Label();
            txtNombre = new TextBox();
            btnAceptar = new Button();
            btnCancelar = new Button();
            label12 = new Label();
            textBox1 = new TextBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtRegion
            // 
            txtRegion.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            txtRegion.Location = new Point(399, 289);
            txtRegion.Name = "txtRegion";
            txtRegion.Size = new Size(187, 25);
            txtRegion.TabIndex = 53;
            // 
            // txtFax
            // 
            txtFax.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            txtFax.Location = new Point(398, 455);
            txtFax.Name = "txtFax";
            txtFax.Size = new Size(187, 25);
            txtFax.TabIndex = 52;
            // 
            // txtTelefono
            // 
            txtTelefono.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            txtTelefono.Location = new Point(399, 400);
            txtTelefono.Mask = "000-000-0000";
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(83, 25);
            txtTelefono.TabIndex = 51;
            // 
            // txtCodigoPostal
            // 
            txtCodigoPostal.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            txtCodigoPostal.Location = new Point(399, 346);
            txtCodigoPostal.Mask = "00-0000";
            txtCodigoPostal.Name = "txtCodigoPostal";
            txtCodigoPostal.Size = new Size(47, 25);
            txtCodigoPostal.TabIndex = 50;
            // 
            // cbxCiudad
            // 
            cbxCiudad.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            cbxCiudad.FormattingEnabled = true;
            cbxCiudad.Location = new Point(398, 235);
            cbxCiudad.Name = "cbxCiudad";
            cbxCiudad.Size = new Size(187, 25);
            cbxCiudad.TabIndex = 49;
            // 
            // cbxPais
            // 
            cbxPais.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            cbxPais.FormattingEnabled = true;
            cbxPais.Location = new Point(81, 517);
            cbxPais.Name = "cbxPais";
            cbxPais.Size = new Size(187, 25);
            cbxPais.TabIndex = 48;
            // 
            // cbxPuestoRepresentante
            // 
            cbxPuestoRepresentante.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            cbxPuestoRepresentante.FormattingEnabled = true;
            cbxPuestoRepresentante.Items.AddRange(new object[] { "Purchasing Manager", "Order Administrator", "Marketing Manager", "Sales Representative", "Export Administrator", "Sales Agent", "International Marketing Mgr.", "Coordinator Foreign Markets", "Regional Account Rep.", "Wholesale Account Agent", "Owner", "Accounting Manager", "Product Manager", "Order Administrator", "Sales Manager" });
            cbxPuestoRepresentante.Location = new Point(80, 400);
            cbxPuestoRepresentante.Name = "cbxPuestoRepresentante";
            cbxPuestoRepresentante.Size = new Size(187, 25);
            cbxPuestoRepresentante.TabIndex = 47;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label11.Location = new Point(398, 497);
            label11.Name = "label11";
            label11.Size = new Size(145, 17);
            label11.TabIndex = 46;
            label11.Text = "Home Page: (opcional)";
            // 
            // txtHomepage
            // 
            txtHomepage.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            txtHomepage.Location = new Point(398, 517);
            txtHomepage.Name = "txtHomepage";
            txtHomepage.Size = new Size(187, 25);
            txtHomepage.TabIndex = 45;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label10.Location = new Point(399, 433);
            label10.Name = "label10";
            label10.Size = new Size(95, 17);
            label10.TabIndex = 44;
            label10.Text = "Fax: (opcional)";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label9.Location = new Point(399, 325);
            label9.Name = "label9";
            label9.Size = new Size(95, 17);
            label9.TabIndex = 43;
            label9.Text = "Codigo Postal:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label8.Location = new Point(399, 380);
            label8.Name = "label8";
            label8.Size = new Size(62, 17);
            label8.TabIndex = 42;
            label8.Text = "Telefono:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label7.Location = new Point(82, 497);
            label7.Name = "label7";
            label7.Size = new Size(35, 17);
            label7.TabIndex = 41;
            label7.Text = "Pais:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label6.Location = new Point(399, 271);
            label6.Name = "label6";
            label6.Size = new Size(116, 17);
            label6.TabIndex = 40;
            label6.Text = "Region: (opcional)";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label5.Location = new Point(82, 435);
            label5.Name = "label5";
            label5.Size = new Size(66, 17);
            label5.TabIndex = 39;
            label5.Text = "Direccion:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label4.Location = new Point(398, 217);
            label4.Name = "label4";
            label4.Size = new Size(53, 17);
            label4.TabIndex = 38;
            label4.Text = "Ciudad:";
            // 
            // txtDireccion
            // 
            txtDireccion.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            txtDireccion.Location = new Point(81, 455);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(187, 25);
            txtDireccion.TabIndex = 37;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label3.Location = new Point(82, 380);
            label3.Name = "label3";
            label3.Size = new Size(161, 17);
            label3.TabIndex = 36;
            label3.Text = "Puesto de representante:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label2.Location = new Point(80, 325);
            label2.Name = "label2";
            label2.Size = new Size(169, 17);
            label2.TabIndex = 35;
            label2.Text = "Nombre de representante:";
            // 
            // txtRepresentante
            // 
            txtRepresentante.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            txtRepresentante.Location = new Point(80, 345);
            txtRepresentante.Name = "txtRepresentante";
            txtRepresentante.Size = new Size(187, 25);
            txtRepresentante.TabIndex = 34;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label1.Location = new Point(81, 269);
            label1.Name = "label1";
            label1.Size = new Size(61, 17);
            label1.TabIndex = 33;
            label1.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            txtNombre.Location = new Point(80, 289);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(187, 25);
            txtNombre.TabIndex = 32;
            // 
            // btnAceptar
            // 
            btnAceptar.BackColor = Color.CadetBlue;
            btnAceptar.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnAceptar.Location = new Point(326, 586);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(156, 41);
            btnAceptar.TabIndex = 31;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.SteelBlue;
            btnCancelar.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnCancelar.Location = new Point(164, 586);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(156, 41);
            btnCancelar.TabIndex = 30;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label12.Location = new Point(82, 218);
            label12.Name = "label12";
            label12.Size = new Size(23, 17);
            label12.TabIndex = 55;
            label12.Text = "Id:";
            // 
            // textBox1
            // 
            textBox1.Enabled = false;
            textBox1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            textBox1.Location = new Point(80, 236);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(32, 25);
            textBox1.TabIndex = 54;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(672, 184);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 56;
            pictureBox1.TabStop = false;
            // 
            // ActualizarSuplidorDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(678, 686);
            ControlBox = false;
            Controls.Add(pictureBox1);
            Controls.Add(label12);
            Controls.Add(textBox1);
            Controls.Add(txtRegion);
            Controls.Add(txtFax);
            Controls.Add(txtTelefono);
            Controls.Add(txtCodigoPostal);
            Controls.Add(cbxCiudad);
            Controls.Add(cbxPais);
            Controls.Add(cbxPuestoRepresentante);
            Controls.Add(label11);
            Controls.Add(txtHomepage);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtDireccion);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtRepresentante);
            Controls.Add(label1);
            Controls.Add(txtNombre);
            Controls.Add(btnAceptar);
            Controls.Add(btnCancelar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ActualizarSuplidorDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Actualizar suplidor";
            Load += ActualizarSuplidorDialog_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtRegion;
        private TextBox txtFax;
        private MaskedTextBox txtTelefono;
        private MaskedTextBox txtCodigoPostal;
        private ComboBox cbxCiudad;
        private ComboBox cbxPais;
        private ComboBox cbxPuestoRepresentante;
        private Label label11;
        private TextBox txtHomepage;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox txtDireccion;
        private Label label3;
        private Label label2;
        private TextBox txtRepresentante;
        private Label label1;
        private TextBox txtNombre;
        private Button btnAceptar;
        private Button btnCancelar;
        private Label label12;
        private TextBox textBox1;
        private PictureBox pictureBox1;
    }
}