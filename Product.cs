using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Windows.Forms;
using System.Text.Json.Serialization;
using System.ComponentModel;

namespace WarehouseApp
{
    public class Product
    {
        //ID товару
        public Guid Id { get; set; }

        //Назва товару
        [DisplayName("Назва")]
        public string Name { get; set; }

        //Типу товару
        [DisplayName("Тип")]
        public string Type { get; set; }

        //Кілкість одиницб товару
        [DisplayName("Кількість")]
        public int Quantity { get; set; }

        //Дата виготовлення товару
        [DisplayName("Дата виготовлення")]
        public DateTime ProductionDate { get; set; }

        //Термін придатності товару
        [DisplayName("Термін (Днів)")]
        public int ShelfLifeInDays { get; set; }

        //Ціна за одиницю товару
        [DisplayName("Ціна")]
        public decimal Price { get; set; }

        //Розрахункова властивість для знаходження дати коли закінчується термін придатності товару. Не серіалізується
        [DisplayName("Придатний до")]
        [JsonIgnore]
        public DateTime ExpirationDate => ProductionDate.AddDays(ShelfLifeInDays);

        //Конструктор за замовчуванням
        public Product() 
        {
            Name = "Невідомо";
            Type = "Невідомо";

            if (Id == Guid.Empty)
            {
                Id = Guid.NewGuid();
            }
        }

        //Конструктор з параметрами
        public Product(string name, string type, int quantity, DateTime productionDate, int shelfLifeInDays, decimal price) 
        {
            this.Name = name;
            this.Type = type;
            this.Quantity = quantity;
            this.ProductionDate = productionDate;
            this.ShelfLifeInDays = shelfLifeInDays;
            this.Price = price;
            Id = Guid.NewGuid();
        }

        //Конструктор копій
        public Product(Product other) 
        {
            this.Name = other.Name;
            this.Type = other.Type;
            this.Quantity = other.Quantity;
            this.ProductionDate = other.ProductionDate;
            this.ShelfLifeInDays = other.ShelfLifeInDays;
            this.Price = other.Price;
        }
    }
}
