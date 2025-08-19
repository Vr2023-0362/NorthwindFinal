namespace ProyectoDefinitvo___Northwind.FormulariosDeProyecto.Dialogos
{
    partial class DobleClickDetalle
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
            dataGridView2 = new DataGridView();
            ProductName = new DataGridViewTextBoxColumn();
            UnitPrice = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            Discount = new DataGridViewTextBoxColumn();
            ProductCategoryName = new DataGridViewTextBoxColumn();
            ProductSupplierCompanyName = new DataGridViewTextBoxColumn();
            ExtendedPrice = new DataGridViewTextBoxColumn();
            label1 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView2
            // 
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllHeaders;
            dataGridView2.BackgroundColor = Color.WhiteSmoke;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { ProductName, UnitPrice, Quantity, Discount, ProductCategoryName, ProductSupplierCompanyName, ExtendedPrice });
            dataGridView2.GridColor = Color.FromArgb(0, 0, 192);
            dataGridView2.Location = new Point(12, 138);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.ReadOnly = true;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.Size = new Size(745, 421);
            dataGridView2.TabIndex = 34;
            dataGridView2.CellContentClick += dataGridView2_CellContentClick;
            // 
            // ProductName
            // 
            ProductName.HeaderText = "Nombre de producto:";
            ProductName.Name = "ProductName";
            ProductName.ReadOnly = true;
            // 
            // UnitPrice
            // 
            UnitPrice.HeaderText = "Precio por unidad:";
            UnitPrice.Name = "UnitPrice";
            UnitPrice.ReadOnly = true;
            // 
            // Quantity
            // 
            Quantity.HeaderText = "Cantidad del producto:";
            Quantity.Name = "Quantity";
            Quantity.ReadOnly = true;
            // 
            // Discount
            // 
            Discount.HeaderText = "Descuento";
            Discount.Name = "Discount";
            Discount.ReadOnly = true;
            // 
            // ProductCategoryName
            // 
            ProductCategoryName.HeaderText = "Categoria del producto:";
            ProductCategoryName.Name = "ProductCategoryName";
            ProductCategoryName.ReadOnly = true;
            // 
            // ProductSupplierCompanyName
            // 
            ProductSupplierCompanyName.HeaderText = "Suplidor del produto:";
            ProductSupplierCompanyName.Name = "ProductSupplierCompanyName";
            ProductSupplierCompanyName.ReadOnly = true;
            // 
            // ExtendedPrice
            // 
            ExtendedPrice.HeaderText = "Extended Price:";
            ExtendedPrice.Name = "ExtendedPrice";
            ExtendedPrice.ReadOnly = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(264, 50);
            label1.Name = "label1";
            label1.Size = new Size(242, 32);
            label1.TabIndex = 35;
            label1.Text = "Detalles de la orden";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.WhiteSmoke;
            textBox1.Location = new Point(51, 101);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(76, 23);
            textBox1.TabIndex = 36;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 101);
            label2.Name = "label2";
            label2.Size = new Size(24, 17);
            label2.TabIndex = 37;
            label2.Text = "ID:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.LogoNorthwind;
            pictureBox1.Location = new Point(574, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(140, 106);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 38;
            pictureBox1.TabStop = false;
            // 
            // DobleClickDetalle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(769, 571);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(dataGridView2);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DobleClickDetalle";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Detalles de la orden";
            Load += DobleClickDetalle_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView2;
        private DataGridViewTextBoxColumn ProductName;
        private DataGridViewTextBoxColumn UnitPrice;
        private DataGridViewTextBoxColumn Quantity;
        private DataGridViewTextBoxColumn Discount;
        private DataGridViewTextBoxColumn ProductCategoryName;
        private DataGridViewTextBoxColumn ProductSupplierCompanyName;
        private DataGridViewTextBoxColumn ExtendedPrice;
        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private PictureBox pictureBox1;
    }
}