namespace WarehouseApp
{
    partial class Warehouse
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Warehouse));
            dataGridView1 = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            видалитиToolStripMenuItem = new ToolStripMenuItem();
            змінитиToolStripMenuItem = new ToolStripMenuItem();
            addBT = new Button();
            typeAVGShelfLifeBT = new Button();
            button1 = new Button();
            productsExpInMonthBT = new Button();
            yearUD = new NumericUpDown();
            monthUD = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            sortTypesByPriceBT = new Button();
            productsInRangePriceBT = new Button();
            minPriceUD = new NumericUpDown();
            maxPriceUD = new NumericUpDown();
            label3 = new Label();
            label4 = new Label();
            groupByDateAndTypeBT = new Button();
            groupBySamePriceBT = new Button();
            importBT = new Button();
            exportBT = new Button();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)yearUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)monthUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)minPriceUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)maxPriceUD).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.ButtonFace;
            dataGridView1.ColumnHeadersHeight = 29;
            dataGridView1.ContextMenuStrip = contextMenuStrip1;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1019, 391);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.CellMouseDown += dataGridView1_CellMouseDown;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { видалитиToolStripMenuItem, змінитиToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(215, 84);
            // 
            // видалитиToolStripMenuItem
            // 
            видалитиToolStripMenuItem.Image = (Image)resources.GetObject("видалитиToolStripMenuItem.Image");
            видалитиToolStripMenuItem.Name = "видалитиToolStripMenuItem";
            видалитиToolStripMenuItem.Size = new Size(214, 26);
            видалитиToolStripMenuItem.Text = "Видалити";
            видалитиToolStripMenuItem.Click += видалитиToolStripMenuItem_Click;
            // 
            // змінитиToolStripMenuItem
            // 
            змінитиToolStripMenuItem.Image = Properties.Resources.pencil_edit_button;
            змінитиToolStripMenuItem.Name = "змінитиToolStripMenuItem";
            змінитиToolStripMenuItem.Size = new Size(214, 26);
            змінитиToolStripMenuItem.Text = "Змінити";
            змінитиToolStripMenuItem.Click += змінитиToolStripMenuItem_Click;
            // 
            // addBT
            // 
            addBT.BackColor = Color.LightCyan;
            addBT.Location = new Point(12, 407);
            addBT.Name = "addBT";
            addBT.Size = new Size(102, 96);
            addBT.TabIndex = 1;
            addBT.Text = "Додати";
            addBT.UseVisualStyleBackColor = false;
            addBT.Click += addBT_Click;
            // 
            // typeAVGShelfLifeBT
            // 
            typeAVGShelfLifeBT.BackColor = Color.LightCyan;
            typeAVGShelfLifeBT.Location = new Point(1220, 11);
            typeAVGShelfLifeBT.Name = "typeAVGShelfLifeBT";
            typeAVGShelfLifeBT.Size = new Size(212, 132);
            typeAVGShelfLifeBT.TabIndex = 2;
            typeAVGShelfLifeBT.Text = "Відобразити тип товару з найменшим середнім терміном зберігання";
            typeAVGShelfLifeBT.UseVisualStyleBackColor = false;
            typeAVGShelfLifeBT.Click += typeAVGShelfLifeBT_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.LightCyan;
            button1.Location = new Point(120, 407);
            button1.Name = "button1";
            button1.Size = new Size(102, 95);
            button1.TabIndex = 3;
            button1.Text = "Скинути";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // productsExpInMonthBT
            // 
            productsExpInMonthBT.BackColor = Color.LightCyan;
            productsExpInMonthBT.Location = new Point(1037, 155);
            productsExpInMonthBT.Name = "productsExpInMonthBT";
            productsExpInMonthBT.Size = new Size(166, 132);
            productsExpInMonthBT.TabIndex = 4;
            productsExpInMonthBT.Text = "Показати товари, термін придатності яких виходить у заданому місяці";
            productsExpInMonthBT.UseVisualStyleBackColor = false;
            productsExpInMonthBT.Click += productsExpInMonthBT_Click;
            // 
            // yearUD
            // 
            yearUD.Location = new Point(1045, 313);
            yearUD.Maximum = new decimal(new int[] { 2030, 0, 0, 0 });
            yearUD.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            yearUD.Name = "yearUD";
            yearUD.Size = new Size(60, 27);
            yearUD.TabIndex = 5;
            yearUD.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            // 
            // monthUD
            // 
            monthUD.Location = new Point(1142, 313);
            monthUD.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            monthUD.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            monthUD.Name = "monthUD";
            monthUD.Size = new Size(60, 27);
            monthUD.TabIndex = 6;
            monthUD.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1045, 290);
            label1.Name = "label1";
            label1.Size = new Size(31, 20);
            label1.TabIndex = 7;
            label1.Text = "Рік:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(1142, 290);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 7;
            label2.Text = "Місяць:";
            // 
            // sortTypesByPriceBT
            // 
            sortTypesByPriceBT.BackColor = Color.LightCyan;
            sortTypesByPriceBT.Location = new Point(1220, 156);
            sortTypesByPriceBT.Name = "sortTypesByPriceBT";
            sortTypesByPriceBT.Size = new Size(212, 131);
            sortTypesByPriceBT.TabIndex = 8;
            sortTypesByPriceBT.Text = "Розрахувати та відобразити сумарну вартість товарів по типам, відсортувати типи товарів по сумарній вартості, використовуючи швидкий алгоритм ";
            sortTypesByPriceBT.UseVisualStyleBackColor = false;
            sortTypesByPriceBT.Click += sortTypesByPriceBT_Click;
            // 
            // productsInRangePriceBT
            // 
            productsInRangePriceBT.BackColor = Color.LightCyan;
            productsInRangePriceBT.Location = new Point(1457, 155);
            productsInRangePriceBT.Name = "productsInRangePriceBT";
            productsInRangePriceBT.Size = new Size(166, 131);
            productsInRangePriceBT.TabIndex = 9;
            productsInRangePriceBT.Text = "Вивести список товарів у визначеному діапазоні ціни за одиницю. ";
            productsInRangePriceBT.UseVisualStyleBackColor = false;
            productsInRangePriceBT.Click += productsInRangePriceBT_Click;
            // 
            // minPriceUD
            // 
            minPriceUD.DecimalPlaces = 2;
            minPriceUD.Increment = new decimal(new int[] { 50, 0, 0, 131072 });
            minPriceUD.Location = new Point(1457, 312);
            minPriceUD.Name = "minPriceUD";
            minPriceUD.Size = new Size(76, 27);
            minPriceUD.TabIndex = 10;
            // 
            // maxPriceUD
            // 
            maxPriceUD.DecimalPlaces = 2;
            maxPriceUD.Increment = new decimal(new int[] { 50, 0, 0, 131072 });
            maxPriceUD.Location = new Point(1547, 312);
            maxPriceUD.Name = "maxPriceUD";
            maxPriceUD.Size = new Size(76, 27);
            maxPriceUD.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(1457, 289);
            label3.Name = "label3";
            label3.Size = new Size(71, 20);
            label3.TabIndex = 7;
            label3.Text = "Мінімум:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(1538, 289);
            label4.Name = "label4";
            label4.Size = new Size(85, 20);
            label4.TabIndex = 7;
            label4.Text = "Максимум:";
            // 
            // groupByDateAndTypeBT
            // 
            groupByDateAndTypeBT.BackColor = Color.LightCyan;
            groupByDateAndTypeBT.Location = new Point(1457, 11);
            groupByDateAndTypeBT.Name = "groupByDateAndTypeBT";
            groupByDateAndTypeBT.Size = new Size(166, 130);
            groupByDateAndTypeBT.TabIndex = 12;
            groupByDateAndTypeBT.Text = "Відобразити товари з однаковою датою виготовлення окремо для кожного типу.";
            groupByDateAndTypeBT.UseVisualStyleBackColor = false;
            groupByDateAndTypeBT.Click += groupByDateAndTypeBT_Click;
            // 
            // groupBySamePriceBT
            // 
            groupBySamePriceBT.BackColor = Color.LightCyan;
            groupBySamePriceBT.Location = new Point(1037, 12);
            groupBySamePriceBT.Name = "groupBySamePriceBT";
            groupBySamePriceBT.Size = new Size(166, 131);
            groupBySamePriceBT.TabIndex = 13;
            groupBySamePriceBT.Text = "Згрупувати товари з однаковими цінами";
            groupBySamePriceBT.UseVisualStyleBackColor = false;
            groupBySamePriceBT.Click += groupBySamePriceBT_Click;
            // 
            // importBT
            // 
            importBT.BackColor = Color.LightCyan;
            importBT.Location = new Point(228, 407);
            importBT.Name = "importBT";
            importBT.Size = new Size(102, 92);
            importBT.TabIndex = 14;
            importBT.Text = "Імпортувати";
            importBT.UseVisualStyleBackColor = false;
            importBT.Click += importBT_Click;
            // 
            // exportBT
            // 
            exportBT.BackColor = Color.LightCyan;
            exportBT.Location = new Point(336, 408);
            exportBT.Name = "exportBT";
            exportBT.Size = new Size(102, 90);
            exportBT.TabIndex = 15;
            exportBT.Text = "Експортувати";
            exportBT.UseVisualStyleBackColor = false;
            exportBT.Click += exportBT_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Freestyle Script", 60F);
            label5.Location = new Point(1097, 373);
            label5.Name = "label5";
            label5.Size = new Size(420, 119);
            label5.TabIndex = 16;
            label5.Text = "WarehouseApp";
            // 
            // Warehouse
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(1669, 507);
            Controls.Add(label5);
            Controls.Add(exportBT);
            Controls.Add(importBT);
            Controls.Add(groupBySamePriceBT);
            Controls.Add(groupByDateAndTypeBT);
            Controls.Add(maxPriceUD);
            Controls.Add(minPriceUD);
            Controls.Add(productsInRangePriceBT);
            Controls.Add(sortTypesByPriceBT);
            Controls.Add(label2);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(monthUD);
            Controls.Add(yearUD);
            Controls.Add(productsExpInMonthBT);
            Controls.Add(button1);
            Controls.Add(typeAVGShelfLifeBT);
            Controls.Add(addBT);
            Controls.Add(dataGridView1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Warehouse";
            Text = "Warehouse";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)yearUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)monthUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)minPriceUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)maxPriceUD).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button addBT;
        private Button typeAVGShelfLifeBT;
        private Button button1;
        private Button productsExpInMonthBT;
        private NumericUpDown yearUD;
        private NumericUpDown monthUD;
        private Label label1;
        private Label label2;
        private Button sortTypesByPriceBT;
        private Button productsInRangePriceBT;
        private NumericUpDown minPriceUD;
        private NumericUpDown maxPriceUD;
        private Label label3;
        private Label label4;
        private Button groupByDateAndTypeBT;
        private Button groupBySamePriceBT;
        private Button importBT;
        private Button exportBT;
        private Label label5;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem видалитиToolStripMenuItem;
        private ToolStripMenuItem змінитиToolStripMenuItem;
    }
}
