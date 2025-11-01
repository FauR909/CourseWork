using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using WarehouseApp;
namespace WarehouseApp.HelpForms
{
    public partial class AddProductForm : Form
    {
        //Зміна що зберігає товар
        public Product ProductData { get; private set; }

        //Конструктор за замовчуванням. Додавання товару
        public AddProductForm()
        {
            InitializeComponent();

            //Ініціалізація змінної пустим товаром
            ProductData = new Product();
            this.Text = "Додати новий продукт";
            addBT.Text = "Додати";
        }

        //Конструктор з параметром. Редагування товару
        public AddProductForm(Product productToEdit) 
        {
            InitializeComponent();

            //Ініціалізація змінної переданим параметром товаром
            ProductData = productToEdit;
            this.Text = "Редагувати продукт";
            addBT.Text = "Зберегти";

            nameTB.Text = ProductData.Name;
            typeTB.Text = ProductData.Type;
            quantityUD.Value = ProductData.Quantity;
            productionDateDTP.Value = ProductData.ProductionDate;
            shelfLifeUD.Value = ProductData.ShelfLifeInDays;
            priceUD.Value = ProductData.Price;
        }

        // Додає / Модифікує товар
        private void addBT_Click(object sender, EventArgs e)
        {
            //Валідація даних
            if (string.IsNullOrWhiteSpace(nameTB.Text) || string.IsNullOrWhiteSpace(typeTB.Text))
            {
                MessageBox.Show("Назва та Тип не можуть бути порожніми.");
                return;
            }

            ProductData.Name = nameTB.Text;
            ProductData.Type = typeTB.Text;
            ProductData.Quantity = (int)quantityUD.Value;
            ProductData.ProductionDate = productionDateDTP.Value;
            ProductData.ShelfLifeInDays = (int)shelfLifeUD.Value;
            ProductData.Price = priceUD.Value;

            //Перевірка як форму було закрито
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        //Скасовує операцію додавання / модифікації товару
        private void cancelBT_Click(object sender, EventArgs e)
        {
            //Перевірка як форму було закрито
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
