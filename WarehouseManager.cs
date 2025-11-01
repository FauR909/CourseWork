using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Windows.Forms;
using System.Xml.Schema;
using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Unicode;

namespace WarehouseApp
{
    internal class WarehouseManager
    {
        //Змінна що зберігає список товарів
        public List<Product> AllProducts { get; set; }

        //Змінна що зберігає шлях до папки з даними товарів
        private readonly string _dataDirectory;

        //Конструтор за замовчуванням
        public WarehouseManager()
        {
            //Задає шлях папки з даними товарів
            _dataDirectory = Path.Combine(Application.StartupPath, "Data");
            try
            {
                //Cтворення папки якщо такої існує
                if (!Directory.Exists(_dataDirectory))
                {
                    Directory.CreateDirectory(_dataDirectory);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new InvalidOperationException("Немає прав для створення папки 'Data'. Створіть папку самостійно, або надайте програмі відповідні права.", ex);
            }
        }

        //Додає товар
        public void AddProduct(Product product)
        {
            //Перевірка на NULL
            ArgumentNullException.ThrowIfNull(product);
            
            //Ініціалізація списку товарів якщо він ще не ініціалізований
            if (AllProducts == null)
            {
                AllProducts = new List<Product>();
            }

            //Додає товар в список
            AllProducts.Add(product);
        }

        //Зберігає товари
        public void SaveProducts()
        {
            //Перевіка на NULL
            if (AllProducts == null || !AllProducts.Any())
            {
                throw new InvalidOperationException("Список товарів порожній або пошкоджений");
            }

            //Очищення папки перед новим записом
            try
            {
                var files = Directory.GetFiles(_dataDirectory, "*.json");
                foreach (var file in files)
                {
                    File.Delete(file);
                }
            }
            catch (IOException ex)
            {
                throw new IOException($"Не вдалося очистити папку 'Data' перед збереженням. {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Невідома помилка при очищенні папки 'Data': {ex.Message}", ex);
            }

            //Параметри серіалізації
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            };

            //Згруповані за типом товари
            var productsByType = AllProducts.GroupBy(p => p.Type);

            //Серіалізація товарів у файли
            foreach (var group in productsByType)
            {
                if (!group.Any()) continue;

                string filePath = Path.Combine(_dataDirectory, $"{group.Key}.json");
                try
                {
                    string jsonString = JsonSerializer.Serialize(group.ToList(), options);
                    File.WriteAllText(filePath, jsonString);
                }
                catch (Exception ex)
                {
                    throw new Exception($"Виникла помилка при збереженні файлу для типу '{group.Key}': {ex.Message}", ex);
                }
            }
        }

        //Імпортує товари
        public void LoadAllProducts()
        {
            //Ініціалізація списку товарів
            AllProducts = new List<Product>();
            if (!Directory.Exists(_dataDirectory)) return;
            var files = Directory.GetFiles(_dataDirectory, "*.json");
            
            //Десеріалізація товарів
            foreach (var file in files)
            {
                try
                {
                    string jsonString = File.ReadAllText(file);
                    if (string.IsNullOrWhiteSpace(jsonString)) continue;
                    var productsFromFile = JsonSerializer.Deserialize<List<Product>>(jsonString);
                    if (productsFromFile != null)
                    {
                        AllProducts.AddRange(productsFromFile);
                    }
                }
                catch (JsonException)
                {
                    throw new FileLoadException($"Файл '{Path.GetFileName(file)}' пошкоджений або має невірний формат.");
                }
                catch (IOException ex)
                {
                    throw new IOException($"Не вдалося прочитати файл '{Path.GetFileName(file)}'.", ex);
                }

            }

        }

        //Отримує тип товару з мінімальним середнім терміном придатності
        public string GetTypeWithMinAverageShelfLife()
        {
            //Перевірка на NULL
            if (AllProducts == null || !AllProducts.Any())
            {
                throw new InvalidOperationException("Список товарів порожній або пошкоджений");
            }

            return AllProducts
                .GroupBy(p => p.Type)
                .Select(g => new { Type = g.Key, AvgShelfLife = g.Average(p => p.ShelfLifeInDays) })
                .OrderBy(x => x.AvgShelfLife)
                .First().Type;
        }

        //Отримує список товарів, термін придатності яких виходить в заданому місяці
        public List<Product> GetProductsExpiringInMonth(int year, int month)
        {
            //Перевірка на NULL
            if (AllProducts == null || !AllProducts.Any())
            {
                throw new InvalidOperationException("Список товарів порожній або пошкоджений");
            }
            
            //Валідація вхідних параметрів
            ArgumentOutOfRangeException.ThrowIfLessThan(year, 1, nameof(year));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(year, 9999, nameof(year));
            ArgumentOutOfRangeException.ThrowIfLessThan(month, 1, nameof(month));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(month, 12, nameof(month));

            return AllProducts
                .Where(p => p.ExpirationDate.Year == year && p.ExpirationDate.Month == month)
                .ToList();
        }

        //Групує товари за сумарною вартістю для кожного типу, та сортує за допомою швидкого сортування
        public List<Tuple<string, decimal>> GetTotalCostByTypeAndSort()
        {
            //Перевірка на NULL
            if (AllProducts == null || !AllProducts.Any())
            {
                throw new InvalidOperationException("Список товарів порожній або пошкоджений");
            }

            //Групування товарів за сумарною вартістю для кожного типу
            var costsByType = AllProducts
                .GroupBy(p => p.Type)
                .Select(g => new Tuple<string, decimal>(g.Key, g.Sum(p => p.Quantity * p.Price)))
                .ToList();

            //Перевірка чи є сенс сортування
            if (costsByType.Count > 1)
            {
                //Швидке сортування
                QuickSortProducts(costsByType, 0, costsByType.Count - 1);
            }
            return costsByType;
        }


        //Отримує список товарів в діапазоні цін
        public List<Product> GetProductsInPriceRange(decimal minPrice, decimal maxPrice)
        {
            //Перевірка на NULL
            if (AllProducts == null || !AllProducts.Any())
            {
                throw new InvalidOperationException("Список товарів порожній або пошкоджений");
            }

            //Валідація вхідних параметрів
            ArgumentOutOfRangeException.ThrowIfNegative(minPrice);
            ArgumentOutOfRangeException.ThrowIfNegative(maxPrice);
            if (minPrice > maxPrice) 
            {
                throw new ArgumentException("Мінімальна ціна не може бути більшою за максимальну.", nameof(minPrice));
            }

            return AllProducts
                .Where(p => p.Price >= minPrice && p.Price <= maxPrice)
                .ToList();
        }

        //Отримує товари згруповані за датою виготовлення для кожного типу
        public Dictionary<string, Dictionary<DateTime, List<Product>>> GetProductsGroupedByProductionDateAndType()
        {
            if (AllProducts == null || !AllProducts.Any())
            {
                throw new InvalidOperationException("Список товарів порожній або пошкоджений");
            }
            return AllProducts
                .GroupBy(p => p.Type)
                .ToDictionary(
                    typeGroup => typeGroup.Key,
                    typeGroup => typeGroup
                        .GroupBy(p => p.ProductionDate.Date)
                        .Where(dateGroup => dateGroup.Count() > 1)
                        .ToDictionary(dateGroup => dateGroup.Key, dateGroup => dateGroup.ToList())
                );
        }

        //Швидке сортування
        public void QuickSortProducts(List<Tuple<string, decimal>> list, int low, int high)
        {
            //Задання межів сортування
            int i = low;
            int j = high;

            //Вибір опорного елементу
            decimal pivot = list[(low + high) / 2].Item2;

            do
            {
                //Пошук елемента більшого за опорний
                while (list[i].Item2 < pivot)
                {
                    i++;
                }

                //Пошук елемента меншого за опорний
                while (list[j].Item2 > pivot)
                {
                    j--;
                }

                //Зміна елементів між собою
                if (i <= j)
                {
                    (list[i], list[j]) = (list[j], list[i]);
                    i++;
                    j--;
                }
            } while (i <= j);

            //Рекурсивні виклики
            if (low < j)
            {
                QuickSortProducts(list, low, j);
            }

            if (i < high)
            {
                QuickSortProducts(list, i, high);
            }
        }

        //Групує товари за ціною
        public Dictionary<decimal, List<Product>> GroupProductsByPrice()
        {
            //Перевірка на NULL
            if (AllProducts == null || !AllProducts.Any())
            {
                throw new InvalidOperationException("Список товарів порожній або пошкоджений");
            }
            return AllProducts
                .GroupBy(p => p.Price)
                .Where(g => g.Count() > 1)
                .ToDictionary(g => g.Key, g => g.ToList());
        }
    }
}
