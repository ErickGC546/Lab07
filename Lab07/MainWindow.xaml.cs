using Business;
using Entity;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Lab07
{
    public partial class MainWindow : Window
    {
        // PRODUCT
        private BProduct bProduct = new BProduct();
        private Product selectedProduct;

        // CUSTOMER
        private BCustomers bCustomers = new BCustomers();
        private Customers selectedCustomer;

        public MainWindow()
        {
            InitializeComponent();
            ShowProductsView(); // vista inicial
            LoadProducts();
        }

        // -------------------- Vistas --------------------
        private void ShowProductsView()
        {
            ProductPanel.Visibility = Visibility.Visible;
            ItemsDataGrid.Visibility = Visibility.Visible;

            CustomerPanel.Visibility = Visibility.Collapsed;
            CustomersDataGrid.Visibility = Visibility.Collapsed;
            ClearCustomerForm();
        }

        private void ShowCustomersView()
        {
            ProductPanel.Visibility = Visibility.Collapsed;
            ItemsDataGrid.Visibility = Visibility.Collapsed;

            CustomerPanel.Visibility = Visibility.Visible;
            CustomersDataGrid.Visibility = Visibility.Visible;
            LoadCustomers();
            ClearProductForm();
        }

        private void BtnShowProducts_Click(object sender, RoutedEventArgs e) => ShowProductsView();
        private void BtnShowCustomers_Click(object sender, RoutedEventArgs e) => ShowCustomersView();

        // -------------------- PRODUCTS --------------------
        private void LoadProducts()
        {
            var list = bProduct.Read();
            ItemsDataGrid.ItemsSource = list.FindAll(p => p.Active);
        }

        private void Read_Click(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name es requerido."); return;
            }

            if (!decimal.TryParse(txtPrice.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
            {
                MessageBox.Show("Price inválido."); return;
            }

            if (!int.TryParse(txtStock.Text, out var stock))
            {
                MessageBox.Show("Stock inválido."); return;
            }

            var product = new Product
            {
                Name = txtName.Text.Trim(),
                Price = price,
                Stock = stock
            };

            try
            {
                bProduct.Create(product);
                MessageBox.Show("Product Created.");
                LoadProducts();
                ClearProductForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Selecciona un producto para actualizar."); return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name es requerido."); return;
            }

            if (!decimal.TryParse(txtPrice.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
            {
                MessageBox.Show("Price inválido."); return;
            }

            if (!int.TryParse(txtStock.Text, out var stock))
            {
                MessageBox.Show("Stock inválido."); return;
            }

            selectedProduct.Name = txtName.Text.Trim();
            selectedProduct.Price = price;
            selectedProduct.Stock = stock;

            try
            {
                bProduct.Update(selectedProduct);
                MessageBox.Show("Product Updated.");
                LoadProducts();
                ClearProductForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Selecciona un producto para eliminar."); return;
            }

            var res = MessageBox.Show($"¿Eliminar (lógicamente) el producto {selectedProduct.Name}?",
                                      "Confirmar eliminación",
                                      MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res == MessageBoxResult.Yes)
            {
                try
                {
                    bProduct.Delete(selectedProduct); // eliminación lógica según tu DProduct
                    MessageBox.Show("Product eliminado (lógico).");
                    LoadProducts();
                    ClearProductForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void ItemsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ItemsDataGrid.SelectedItem is Product p)
            {
                selectedProduct = p;
                txtName.Text = p.Name ?? string.Empty;
                txtPrice.Text = p.Price.ToString(CultureInfo.InvariantCulture);
                txtStock.Text = p.Stock.ToString();
            }
        }

        private void ClearProductForm()
        {
            txtName.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            selectedProduct = null;
            ItemsDataGrid.SelectedItem = null;
        }

        // -------------------- CUSTOMERS --------------------
        private void LoadCustomers()
        {
            var list = bCustomers.Read();
            CustomersDataGrid.ItemsSource = list.FindAll(c => c.Active);
        }

        private void ReadCust_Click(object sender, RoutedEventArgs e)
        {
            LoadCustomers();
        }

        private void CreateCust_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustName.Text))
            {
                MessageBox.Show("Name es requerido."); return;
            }

            if (!int.TryParse(txtCustPhone.Text, out int phone))
            {
                MessageBox.Show("Phone inválido. Ingresa un número entero."); return;
            }

            var customer = new Customers
            {
                Name = txtCustName.Text.Trim(),
                Address = string.IsNullOrWhiteSpace(txtCustAddress.Text) ? null : txtCustAddress.Text.Trim(),
                Phone = phone,
                Active = true
            };

            try
            {
                bCustomers.Create(customer);
                MessageBox.Show("Customer creado.");
                LoadCustomers();
                ClearCustomerForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear: {ex.Message}");
            }
        }

        private void UpdateCust_Click(object sender, RoutedEventArgs e)
        {
            if (selectedCustomer == null)
            {
                MessageBox.Show("Selecciona un cliente para actualizar."); return;
            }

            if (string.IsNullOrWhiteSpace(txtCustName.Text))
            {
                MessageBox.Show("Name es requerido."); return;
            }

            if (!int.TryParse(txtCustPhone.Text, out int phone))
            {
                MessageBox.Show("Phone inválido. Ingresa un número entero."); return;
            }

            selectedCustomer.Name = txtCustName.Text.Trim();
            selectedCustomer.Address = string.IsNullOrWhiteSpace(txtCustAddress.Text) ? null : txtCustAddress.Text.Trim();
            selectedCustomer.Phone = phone;

            try
            {
                bCustomers.Update(selectedCustomer);
                MessageBox.Show("Customer actualizado.");
                LoadCustomers();
                ClearCustomerForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar: {ex.Message}");
            }
        }

        private void DeleteCust_Click(object sender, RoutedEventArgs e)
        {
            if (selectedCustomer == null)
            {
                MessageBox.Show("Selecciona un cliente para eliminar."); return;
            }

            var res = MessageBox.Show($"¿Eliminar (lógicamente) el cliente {selectedCustomer.Name}?",
                                      "Confirmar eliminación",
                                      MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res == MessageBoxResult.Yes)
            {
                try
                {
                    bCustomers.Delete(selectedCustomer); // según tu BCustomers / DCustomers
                    MessageBox.Show("Customer eliminado (lógico).");
                    LoadCustomers();
                    ClearCustomerForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar: {ex.Message}");
                }
            }
        }

        private void CustomersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CustomersDataGrid.SelectedItem is Customers c)
            {
                selectedCustomer = c;
                txtCustName.Text = c.Name ?? string.Empty;
                txtCustAddress.Text = c.Address ?? string.Empty;
                txtCustPhone.Text = c.Phone.ToString(CultureInfo.InvariantCulture);
            }
        }

        private void ClearCustomerForm()
        {
            txtCustName.Clear();
            txtCustAddress.Clear();
            txtCustPhone.Clear();
            selectedCustomer = null;
            CustomersDataGrid.SelectedItem = null;
        }
    }
}
