namespace ProyectoDefinitvo___Northwind.FormulariosDeProyecto.Dialogos
{
    partial class ActualizarProductoDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ActualizarProductoDialog));
            label11 = new Label();
            chkDiscontinued = new CheckBox();
            label10 = new Label();
            dataGridView2 = new DataGridView();
            dataGridView1 = new DataGridView();
            panel2 = new Panel();
            panel1 = new Panel();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtReorderLevel = new TextBox();
            txtUnitsOnOrder = new TextBox();
            txtUnitsInStock = new TextBox();
            txtUnitPrice = new TextBox();
            txtQuantityPerUnit = new TextBox();
            txtCategoryID = new TextBox();
            txtSupplierID = new TextBox();
            txtProductName = new TextBox();
            btnActualizar = new Button();
            btnCancelar = new Button();
            txtProductoId = new TextBox();
            label9 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(376, 474);
            label11.Name = "label11";
            label11.Size = new Size(147, 17);
            label11.TabIndex = 53;
            label11.Text = "Categorias disponibles:";
            // 
            // chkDiscontinued
            // 
            chkDiscontinued.AutoSize = true;
            chkDiscontinued.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            chkDiscontinued.Location = new Point(142, 567);
            chkDiscontinued.Name = "chkDiscontinued";
            chkDiscontinued.Size = new Size(109, 21);
            chkDiscontinued.TabIndex = 52;
            chkDiscontinued.Text = "Discontinued";
            chkDiscontinued.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(377, 264);
            label10.Name = "label10";
            label10.Size = new Size(146, 17);
            label10.TabIndex = 51;
            label10.Text = "Suplidores disponibles:";
            // 
            // dataGridView2
            // 
            dataGridView2.BackgroundColor = Color.WhiteSmoke;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(376, 293);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.ReadOnly = true;
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.Size = new Size(564, 161);
            dataGridView2.TabIndex = 50;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllHeaders;
            dataGridView1.BackgroundColor = Color.WhiteSmoke;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(376, 502);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(564, 165);
            dataGridView1.TabIndex = 49;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.OldLace;
            panel2.Location = new Point(17, 201);
            panel2.Name = "panel2";
            panel2.Size = new Size(572, 25);
            panel2.TabIndex = 48;
            // 
            // panel1
            // 
            panel1.BackColor = Color.OldLace;
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(359, 227);
            panel1.Name = "panel1";
            panel1.Size = new Size(11, 518);
            panel1.TabIndex = 47;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label8.Location = new Point(62, 527);
            label8.Name = "label8";
            label8.Size = new Size(115, 17);
            label8.TabIndex = 46;
            label8.Text = "Nivel de reorden:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label7.Location = new Point(56, 482);
            label7.Name = "label7";
            label7.Size = new Size(128, 17);
            label7.TabIndex = 45;
            label7.Text = "Unidades en orden:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label6.Location = new Point(38, 447);
            label6.Name = "label6";
            label6.Size = new Size(144, 17);
            label6.TabIndex = 44;
            label6.Text = "Unidades disponibles:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label5.Location = new Point(57, 413);
            label5.Name = "label5";
            label5.Size = new Size(123, 17);
            label5.TabIndex = 43;
            label5.Text = "Precio por Unidad:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label4.Location = new Point(44, 377);
            label4.Name = "label4";
            label4.Size = new Size(139, 17);
            label4.TabIndex = 42;
            label4.Text = "Cantidad por unidad:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label3.Location = new Point(183, 328);
            label3.Name = "label3";
            label3.Size = new Size(89, 17);
            label3.TabIndex = 41;
            label3.Text = "Categoria ID:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label2.Location = new Point(44, 328);
            label2.Name = "label2";
            label2.Size = new Size(82, 17);
            label2.TabIndex = 40;
            label2.Text = "Suplidor ID:";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label1.Location = new Point(112, 260);
            label1.Name = "label1";
            label1.Size = new Size(62, 17);
            label1.TabIndex = 39;
            label1.Text = "Nombre:";
            // 
            // txtReorderLevel
            // 
            txtReorderLevel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            txtReorderLevel.Location = new Point(190, 519);
            txtReorderLevel.Name = "txtReorderLevel";
            txtReorderLevel.Size = new Size(125, 25);
            txtReorderLevel.TabIndex = 38;
            // 
            // txtUnitsOnOrder
            // 
            txtUnitsOnOrder.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            txtUnitsOnOrder.Location = new Point(188, 480);
            txtUnitsOnOrder.Name = "txtUnitsOnOrder";
            txtUnitsOnOrder.Size = new Size(126, 25);
            txtUnitsOnOrder.TabIndex = 37;
            // 
            // txtUnitsInStock
            // 
            txtUnitsInStock.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            txtUnitsInStock.Location = new Point(189, 444);
            txtUnitsInStock.Name = "txtUnitsInStock";
            txtUnitsInStock.Size = new Size(126, 25);
            txtUnitsInStock.TabIndex = 36;
            // 
            // txtUnitPrice
            // 
            txtUnitPrice.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            txtUnitPrice.Location = new Point(189, 410);
            txtUnitPrice.Name = "txtUnitPrice";
            txtUnitPrice.Size = new Size(125, 25);
            txtUnitPrice.TabIndex = 35;
            txtUnitPrice.TextChanged += txtUnitPrice_TextChanged;
            // 
            // txtQuantityPerUnit
            // 
            txtQuantityPerUnit.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            txtQuantityPerUnit.Location = new Point(189, 374);
            txtQuantityPerUnit.Name = "txtQuantityPerUnit";
            txtQuantityPerUnit.Size = new Size(125, 25);
            txtQuantityPerUnit.TabIndex = 34;
            // 
            // txtCategoryID
            // 
            txtCategoryID.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            txtCategoryID.Location = new Point(272, 328);
            txtCategoryID.Name = "txtCategoryID";
            txtCategoryID.Size = new Size(34, 25);
            txtCategoryID.TabIndex = 33;
            // 
            // txtSupplierID
            // 
            txtSupplierID.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            txtSupplierID.Location = new Point(132, 328);
            txtSupplierID.Name = "txtSupplierID";
            txtSupplierID.Size = new Size(34, 25);
            txtSupplierID.TabIndex = 32;
            // 
            // txtProductName
            // 
            txtProductName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            txtProductName.Location = new Point(112, 278);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(215, 25);
            txtProductName.TabIndex = 31;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.CadetBlue;
            btnActualizar.Location = new Point(188, 615);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(139, 41);
            btnActualizar.TabIndex = 30;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.SteelBlue;
            btnCancelar.Location = new Point(46, 614);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(136, 41);
            btnCancelar.TabIndex = 29;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // txtProductoId
            // 
            txtProductoId.BackColor = SystemColors.ControlLightLight;
            txtProductoId.Enabled = false;
            txtProductoId.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            txtProductoId.Location = new Point(57, 278);
            txtProductoId.Name = "txtProductoId";
            txtProductoId.ReadOnly = true;
            txtProductoId.Size = new Size(34, 25);
            txtProductoId.TabIndex = 54;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label9.Location = new Point(56, 260);
            label9.Name = "label9";
            label9.Size = new Size(26, 17);
            label9.TabIndex = 55;
            label9.Text = "ID:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-3, -2);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(951, 234);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 56;
            pictureBox1.TabStop = false;
            // 
            // ActualizarProductoDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(944, 689);
            ControlBox = false;
            Controls.Add(pictureBox1);
            Controls.Add(label9);
            Controls.Add(txtProductoId);
            Controls.Add(label11);
            Controls.Add(chkDiscontinued);
            Controls.Add(label10);
            Controls.Add(dataGridView2);
            Controls.Add(dataGridView1);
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
            Controls.Add(btnActualizar);
            Controls.Add(btnCancelar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ActualizarProductoDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Actualizar Producto";
            Load += ActualizarProductoDialog_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label11;
        private CheckBox chkDiscontinued;
        private Label label10;
        private DataGridView dataGridView2;
        private DataGridView dataGridView1;
        private Panel panel2;
        private Panel panel1;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtReorderLevel;
        private TextBox txtUnitsOnOrder;
        private TextBox txtUnitsInStock;
        private TextBox txtUnitPrice;
        private TextBox txtQuantityPerUnit;
        private TextBox txtCategoryID;
        private TextBox txtSupplierID;
        private TextBox txtProductName;
        private Button btnActualizar;
        private Button btnCancelar;
        private TextBox txtProductoId;
        private Label label9;
        private PictureBox pictureBox1;
    }
}