namespace ProyectoDefinitvo___Northwind.FormulariosDeProyecto.Dialogos
{
    partial class AgregarProductoDialog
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
            btnCancelar = new Button();
            btnAceptar = new Button();
            txtProductName = new TextBox();
            txtSupplierID = new TextBox();
            txtCategoryID = new TextBox();
            txtQuantityPerUnit = new TextBox();
            txtUnitPrice = new TextBox();
            txtUnitsInStock = new TextBox();
            txtUnitsOnOrder = new TextBox();
            txtReorderLevel = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            dataGridView1 = new DataGridView();
            label10 = new Label();
            dataGridView2 = new DataGridView();
            chkDiscontinued = new CheckBox();
            label11 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.SteelBlue;
            btnCancelar.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnCancelar.Location = new Point(44, 700);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(136, 41);
            btnCancelar.TabIndex = 0;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnAceptar
            // 
            btnAceptar.BackColor = Color.CadetBlue;
            btnAceptar.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnAceptar.Location = new Point(186, 700);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(136, 41);
            btnAceptar.TabIndex = 1;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // txtProductName
            // 
            txtProductName.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            txtProductName.Location = new Point(107, 300);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(215, 25);
            txtProductName.TabIndex = 2;
            // 
            // txtSupplierID
            // 
            txtSupplierID.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            txtSupplierID.Location = new Point(133, 345);
            txtSupplierID.Name = "txtSupplierID";
            txtSupplierID.ReadOnly = true;
            txtSupplierID.Size = new Size(34, 25);
            txtSupplierID.TabIndex = 3;
            txtSupplierID.Click += txtSupplierID_Click;
            // 
            // txtCategoryID
            // 
            txtCategoryID.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            txtCategoryID.Location = new Point(277, 347);
            txtCategoryID.Name = "txtCategoryID";
            txtCategoryID.ReadOnly = true;
            txtCategoryID.Size = new Size(34, 25);
            txtCategoryID.TabIndex = 4;
            txtCategoryID.Click += txtCategoryID_Click;
            // 
            // txtQuantityPerUnit
            // 
            txtQuantityPerUnit.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            txtQuantityPerUnit.Location = new Point(183, 414);
            txtQuantityPerUnit.Name = "txtQuantityPerUnit";
            txtQuantityPerUnit.Size = new Size(132, 25);
            txtQuantityPerUnit.TabIndex = 5;
            // 
            // txtUnitPrice
            // 
            txtUnitPrice.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            txtUnitPrice.Location = new Point(183, 449);
            txtUnitPrice.Name = "txtUnitPrice";
            txtUnitPrice.Size = new Size(132, 25);
            txtUnitPrice.TabIndex = 6;
            // 
            // txtUnitsInStock
            // 
            txtUnitsInStock.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            txtUnitsInStock.Location = new Point(183, 487);
            txtUnitsInStock.Name = "txtUnitsInStock";
            txtUnitsInStock.Size = new Size(132, 25);
            txtUnitsInStock.TabIndex = 7;
            // 
            // txtUnitsOnOrder
            // 
            txtUnitsOnOrder.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            txtUnitsOnOrder.Location = new Point(183, 525);
            txtUnitsOnOrder.Name = "txtUnitsOnOrder";
            txtUnitsOnOrder.Size = new Size(132, 25);
            txtUnitsOnOrder.TabIndex = 8;
            // 
            // txtReorderLevel
            // 
            txtReorderLevel.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            txtReorderLevel.Location = new Point(183, 563);
            txtReorderLevel.Name = "txtReorderLevel";
            txtReorderLevel.Size = new Size(132, 25);
            txtReorderLevel.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label1.Location = new Point(40, 303);
            label1.Name = "label1";
            label1.Size = new Size(61, 17);
            label1.TabIndex = 11;
            label1.Text = "Nombre:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label2.Location = new Point(43, 348);
            label2.Name = "label2";
            label2.Size = new Size(78, 17);
            label2.TabIndex = 12;
            label2.Text = "Suplidor ID:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label3.Location = new Point(185, 348);
            label3.Name = "label3";
            label3.Size = new Size(86, 17);
            label3.TabIndex = 13;
            label3.Text = "Categoria ID:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label4.Location = new Point(33, 417);
            label4.Name = "label4";
            label4.Size = new Size(136, 17);
            label4.TabIndex = 14;
            label4.Text = "Cantidad por unidad:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label5.Location = new Point(47, 451);
            label5.Name = "label5";
            label5.Size = new Size(120, 17);
            label5.TabIndex = 15;
            label5.Text = "Precio por Unidad:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label6.Location = new Point(30, 486);
            label6.Name = "label6";
            label6.Size = new Size(139, 17);
            label6.TabIndex = 16;
            label6.Text = "Unidades disponibles:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label7.Location = new Point(43, 523);
            label7.Name = "label7";
            label7.Size = new Size(126, 17);
            label7.TabIndex = 17;
            label7.Text = "Unidades en orden:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label8.Location = new Point(55, 562);
            label8.Name = "label8";
            label8.Size = new Size(112, 17);
            label8.TabIndex = 18;
            label8.Text = "Nivel de reorden:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FloralWhite;
            panel1.Location = new Point(367, 241);
            panel1.Name = "panel1";
            panel1.Size = new Size(10, 607);
            panel1.TabIndex = 19;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FloralWhite;
            panel2.Location = new Point(377, 522);
            panel2.Name = "panel2";
            panel2.Size = new Size(582, 11);
            panel2.TabIndex = 20;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllHeaders;
            dataGridView1.BackgroundColor = Color.WhiteSmoke;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(383, 569);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(564, 203);
            dataGridView1.TabIndex = 21;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(383, 271);
            label10.Name = "label10";
            label10.Size = new Size(146, 17);
            label10.TabIndex = 24;
            label10.Text = "Suplidores disponibles:";
            // 
            // dataGridView2
            // 
            dataGridView2.BackgroundColor = Color.WhiteSmoke;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(383, 297);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.ReadOnly = true;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.Size = new Size(564, 214);
            dataGridView2.TabIndex = 23;
            dataGridView2.CellContentClick += dataGridView2_CellContentClick;
            // 
            // chkDiscontinued
            // 
            chkDiscontinued.AutoSize = true;
            chkDiscontinued.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            chkDiscontinued.Location = new Point(186, 611);
            chkDiscontinued.Name = "chkDiscontinued";
            chkDiscontinued.Size = new Size(106, 21);
            chkDiscontinued.TabIndex = 27;
            chkDiscontinued.Text = "Discontinued";
            chkDiscontinued.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(383, 540);
            label11.Name = "label11";
            label11.Size = new Size(147, 17);
            label11.TabIndex = 28;
            label11.Text = "Categorias disponibles:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.BarraNorthwind;
            pictureBox1.Location = new Point(-4, -3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(963, 248);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 29;
            pictureBox1.TabStop = false;
            // 
            // AgregarProductoDialog
            // 
            AcceptButton = btnAceptar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            CancelButton = btnCancelar;
            ClientSize = new Size(954, 782);
            ControlBox = false;
            Controls.Add(pictureBox1);
            Controls.Add(label11);
            Controls.Add(chkDiscontinued);
            Controls.Add(label10);
            Controls.Add(dataGridView2);
            Controls.Add(dataGridView1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtReorderLevel);
            Controls.Add(txtUnitsOnOrder);
            Controls.Add(txtUnitsInStock);
            Controls.Add(txtUnitPrice);
            Controls.Add(txtQuantityPerUnit);
            Controls.Add(txtCategoryID);
            Controls.Add(txtSupplierID);
            Controls.Add(txtProductName);
            Controls.Add(btnAceptar);
            Controls.Add(btnCancelar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AgregarProductoDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = " Agregar Producto";
            Load += AgregarProductoDialog_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancelar;
        private Button btnAceptar;
        private TextBox txtProductName;
        private TextBox txtSupplierID;
        private TextBox txtCategoryID;
        private TextBox txtQuantityPerUnit;
        private TextBox txtUnitPrice;
        private TextBox txtUnitsInStock;
        private TextBox txtUnitsOnOrder;
        private TextBox txtReorderLevel;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Panel panel1;
        private Panel panel2;
        private DataGridView dataGridView1;
        private Label label10;
        private DataGridView dataGridView2;
        private CheckBox chkDiscontinued;
        private Label label11;
        private PictureBox pictureBox1;
    }
}