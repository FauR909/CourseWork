namespace WarehouseApp.HelpForms
{
    partial class AddProductForm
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
            nameTB = new TextBox();
            typeTB = new TextBox();
            quantityUD = new NumericUpDown();
            productionDateDTP = new DateTimePicker();
            shelfLifeUD = new NumericUpDown();
            priceUD = new NumericUpDown();
            addBT = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            cancelBT = new Button();
            ((System.ComponentModel.ISupportInitialize)quantityUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)shelfLifeUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)priceUD).BeginInit();
            SuspendLayout();
            // 
            // nameTB
            // 
            nameTB.Location = new Point(12, 40);
            nameTB.Name = "nameTB";
            nameTB.Size = new Size(192, 27);
            nameTB.TabIndex = 0;
            // 
            // typeTB
            // 
            typeTB.Location = new Point(232, 43);
            typeTB.Name = "typeTB";
            typeTB.Size = new Size(192, 27);
            typeTB.TabIndex = 1;
            // 
            // quantityUD
            // 
            quantityUD.Location = new Point(12, 117);
            quantityUD.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            quantityUD.Name = "quantityUD";
            quantityUD.Size = new Size(192, 27);
            quantityUD.TabIndex = 4;
            // 
            // productionDateDTP
            // 
            productionDateDTP.Location = new Point(237, 114);
            productionDateDTP.Name = "productionDateDTP";
            productionDateDTP.Size = new Size(192, 27);
            productionDateDTP.TabIndex = 5;
            // 
            // shelfLifeUD
            // 
            shelfLifeUD.Location = new Point(12, 178);
            shelfLifeUD.Maximum = new decimal(new int[] { 730, 0, 0, 0 });
            shelfLifeUD.Name = "shelfLifeUD";
            shelfLifeUD.Size = new Size(192, 27);
            shelfLifeUD.TabIndex = 6;
            // 
            // priceUD
            // 
            priceUD.DecimalPlaces = 2;
            priceUD.Increment = new decimal(new int[] { 50, 0, 0, 131072 });
            priceUD.Location = new Point(237, 178);
            priceUD.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            priceUD.Name = "priceUD";
            priceUD.Size = new Size(192, 27);
            priceUD.TabIndex = 7;
            // 
            // addBT
            // 
            addBT.Location = new Point(84, 248);
            addBT.Name = "addBT";
            addBT.Size = new Size(94, 29);
            addBT.TabIndex = 8;
            addBT.Text = "Додати";
            addBT.UseVisualStyleBackColor = true;
            addBT.Click += addBT_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 17);
            label1.Name = "label1";
            label1.Size = new Size(105, 20);
            label1.TabIndex = 9;
            label1.Text = "Назва товару:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(237, 17);
            label2.Name = "label2";
            label2.Size = new Size(89, 20);
            label2.TabIndex = 9;
            label2.Text = "Тип товару:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 91);
            label3.Name = "label3";
            label3.Size = new Size(138, 20);
            label3.TabIndex = 9;
            label3.Text = "Кількість одиниць:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(237, 91);
            label4.Name = "label4";
            label4.Size = new Size(145, 20);
            label4.TabIndex = 9;
            label4.Text = "Дата виготовлення:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 155);
            label5.Name = "label5";
            label5.Size = new Size(188, 20);
            label5.TabIndex = 9;
            label5.Text = "Термін придатності(днів):";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(237, 155);
            label6.Name = "label6";
            label6.Size = new Size(132, 20);
            label6.TabIndex = 9;
            label6.Text = "Ціна за одиницю:";
            // 
            // cancelBT
            // 
            cancelBT.Location = new Point(232, 248);
            cancelBT.Name = "cancelBT";
            cancelBT.Size = new Size(94, 29);
            cancelBT.TabIndex = 10;
            cancelBT.Text = "Скасувати";
            cancelBT.UseVisualStyleBackColor = true;
            cancelBT.Click += cancelBT_Click;
            // 
            // AddProductForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(456, 316);
            Controls.Add(cancelBT);
            Controls.Add(label2);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(addBT);
            Controls.Add(priceUD);
            Controls.Add(shelfLifeUD);
            Controls.Add(productionDateDTP);
            Controls.Add(quantityUD);
            Controls.Add(typeTB);
            Controls.Add(nameTB);
            Name = "AddProductForm";
            Text = "AddProductForm";
            ((System.ComponentModel.ISupportInitialize)quantityUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)shelfLifeUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)priceUD).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox nameTB;
        private TextBox typeTB;
        private NumericUpDown quantityUD;
        private DateTimePicker productionDateDTP;
        private NumericUpDown shelfLifeUD;
        private NumericUpDown priceUD;
        private Button addBT;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button cancelBT;
    }
}