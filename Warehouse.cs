using System.Media;
using System.Reflection;
using System.Security.AccessControl;
using WarehouseApp.HelpForms;

namespace WarehouseApp
{
    public partial class Warehouse : Form
    {
        private WarehouseManager _warehouseManager;

        private Guid _selectedItemID;
        public Warehouse()
        {
            InitializeComponent();
            if (!this.DesignMode)
            {
                _warehouseManager = new WarehouseManager();
            }
        }

        private void addBT_Click(object sender, EventArgs e)
        {
            using (AddProductForm addForm = new AddProductForm())
            {
                DialogResult result = addForm.ShowDialog();

                if (result == DialogResult.OK)
                {
                    Product newProduct = addForm.ProductData;

                    _warehouseManager.AddProduct(newProduct);
                    RefreshDataGridView();
                }
            }
        }
        private void RefreshDataGridView()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = _warehouseManager.AllProducts;

            RenameColumns();
        }
        private void RenameColumns()
        {
            try
            {
                dataGridView1.Columns["Name"].HeaderText = "Назва";
                dataGridView1.Columns["Type"].HeaderText = "Тип";
                dataGridView1.Columns["Quantity"].HeaderText = "Кількість";
                dataGridView1.Columns["ProductionDate"].HeaderText = "Дата виготовлення";
                dataGridView1.Columns["ShelfLifeInDays"].HeaderText = "Термін (Днів)";
                dataGridView1.Columns["Price"].HeaderText = "Ціна";
                dataGridView1.Columns["ExpirationDate"].HeaderText = "Придатний до";
                if (dataGridView1.Columns.Contains("Id"))
                {
                    dataGridView1.Columns["Id"].Visible = false;
                }
            }
            catch { }
        }

        private void typeAVGShelfLifeBT_Click(object sender, EventArgs e)
        {
            try
            {
                string type = _warehouseManager.GetTypeWithMinAverageShelfLife();

                var filteredProdcuts = _warehouseManager.AllProducts.Where(k => k.Type == type).ToList();

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = filteredProdcuts;

                RenameColumns();

                MessageBox.Show($"Показано товари типу: '{type}'");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RefreshDataGridView();
        }

        private void productsExpInMonthBT_Click(object sender, EventArgs e)
        {
            try
            {
                int year = (int)yearUD.Value;
                int month = (int)monthUD.Value;
                var filteredProducts = _warehouseManager.GetProductsExpiringInMonth(year, month);
                if (!filteredProducts.Any())
                {
                    MessageBox.Show($"Товарів, термін придатності яких виходить у {month}/{year}, не знайдено.", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataGridView1.DataSource = null;
                    return;
                }

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = filteredProducts;

                RenameColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void sortTypesByPriceBT_Click(object sender, EventArgs e)
        {
            try
            {
                var sortedCosts = _warehouseManager.GetTotalCostByTypeAndSort();
                if (!sortedCosts.Any())
                {
                    MessageBox.Show("Немає товарів для розрахунку вартості.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataGridView1.DataSource = null;
                    return;
                }

                var displayList = sortedCosts.Select(tuple => new
                {
                    Тип = tuple.Item1,
                    СумарнаВартість = tuple.Item2
                }).ToList();

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = displayList;

                dataGridView1.Columns["Тип"].HeaderText = "Тип Товару";
                dataGridView1.Columns["СумарнаВартість"].HeaderText = "Загальна Вартість (грн)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void productsInRangePriceBT_Click(object sender, EventArgs e)
        {
            try
            {
                decimal minPrice = minPriceUD.Value;
                decimal maxPrice = maxPriceUD.Value;

                var filteredProducts = _warehouseManager.GetProductsInPriceRange(minPrice, maxPrice);
                if (!filteredProducts.Any())
                {
                    MessageBox.Show($"Товарів, ціна яких виходить у проміжок {minPrice} - {maxPrice}, не знайдено.", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataGridView1.DataSource = null;
                    return;
                }

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = filteredProducts;
                RenameColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void groupByDateAndTypeBT_Click(object sender, EventArgs e)
        {
            try
            {
                var groupedResults = _warehouseManager.GetProductsGroupedByProductionDateAndType();

                var tempList = new List<Product>();

                foreach (var typeGroup in groupedResults.Values)
                {
                    foreach (var dateGroup in typeGroup.Values)
                    {
                        tempList.AddRange(dateGroup);
                    }
                }

                if (!tempList.Any())
                {
                    MessageBox.Show("Товарів з однаковою датою виготовлення в межах одного типу не знайдено.", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataGridView1.DataSource = null;
                    return;
                }

                var finalList = tempList
                    .OrderBy(x => x.Type)
                    .ThenBy(k => k.ProductionDate)
                    .ToList();

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = finalList;
                RenameColumns();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void groupBySamePriceBT_Click(object sender, EventArgs e)
        {
            try
            {
                var priceGroups = _warehouseManager.GroupProductsByPrice();
                if (!priceGroups.Any())
                {
                    MessageBox.Show("Товарів з однаковою датою виготовлення в межах одного типу не знайдено.", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataGridView1.DataSource = null;
                    return;
                }

                var displayList = priceGroups
                    .SelectMany(group => group.Value.Select(product => new
                    {
                        Id = product.Id,
                        PriceGroup = group.Key,
                        Name = product.Name,
                        Type = product.Type,
                        Quantity = product.Quantity,
                        ProductionDate = product.ProductionDate,
                        ShelfLifeInDays = product.ShelfLifeInDays,
                        Price = product.Price,
                        ExpirationDate = product.ExpirationDate,
                    }))
                    .OrderBy(item => item.PriceGroup)
                    .ToList();

                if (!priceGroups.Any())
                {
                    MessageBox.Show("Товарів з однаковою датою виготовлення в межах одного типу не знайдено.", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataGridView1.DataSource = null;
                    return;
                }

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = displayList;

                try
                {
                    dataGridView1.Columns["PriceGroup"].HeaderText = "Цінова група (грн)";
                }
                catch { }
                RenameColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void importBT_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            _warehouseManager.LoadAllProducts();
            dataGridView1.DataSource = _warehouseManager.AllProducts;
            RefreshDataGridView();
        }

        private void exportBT_Click(object sender, EventArgs e)
        {
            
            try
            {
                _warehouseManager.SaveProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                try
                {
                    dataGridView1.CurrentCell = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];

                    _selectedItemID = (Guid)dataGridView1.Rows[e.RowIndex].Cells["Id"].Value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка при виборі елемента.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    _selectedItemID = Guid.Empty;
                }
            }
        }

        private void видалитиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_selectedItemID == Guid.Empty)
            {
                MessageBox.Show("Цей елемент неможливо видалити.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var dialogResult = MessageBox.Show("Ви впевнені, що хочете видалити цей товар?", "Підтвердження видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dialogResult == DialogResult.Yes)
            {
                var productToRemove = _warehouseManager.AllProducts.FirstOrDefault(p => p.Id == _selectedItemID);

                if (productToRemove != null)
                {
                    _warehouseManager.AllProducts.Remove(productToRemove);

                    RefreshDataGridView();

                    _warehouseManager.SaveProducts();
                }

                _selectedItemID = Guid.Empty;
            }
        }

        private void змінитиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_selectedItemID == Guid.Empty)
            {
                MessageBox.Show("Не вдалося визначити товар для редагування.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var originalProduct = _warehouseManager.AllProducts.FirstOrDefault(p => p.Id == _selectedItemID);

            if (originalProduct == null) 
            {
                MessageBox.Show("Цей товар вже не існує.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _selectedItemID = Guid.Empty;
                return;
            }

            var productToEdit = new Product(originalProduct);

            using (AddProductForm editForm = new AddProductForm(productToEdit)) 
            {
                DialogResult result = editForm.ShowDialog();

                if (result == DialogResult.OK) 
                {
                    originalProduct.Name = productToEdit.Name;
                    originalProduct.Type = productToEdit.Type;
                    originalProduct.Quantity = productToEdit.Quantity;
                    originalProduct.ProductionDate = productToEdit.ProductionDate;
                    originalProduct.ShelfLifeInDays = productToEdit.ShelfLifeInDays;
                    originalProduct.Price = productToEdit.Price;

                    RefreshDataGridView();
                    _warehouseManager.SaveProducts();
                }
            }
            _selectedItemID = Guid.Empty;
        }
    }
}
