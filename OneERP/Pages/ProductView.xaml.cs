using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;

namespace OneERP.Pages
{
  public sealed partial class ProductView : Page
  {
    public ObservableCollection<Product> Products { get; } = new();

    public ProductView()
    {
      this.InitializeComponent();
      LoadProducts();
    }

    private void LoadProducts()
    {
      var path = Path.Combine(Directory.GetCurrentDirectory(), "Data", "products.json");
      if (File.Exists(path))
      {
        var json = File.ReadAllText(path);
        var products = JsonSerializer.Deserialize<Product[]>(json);
        Products.Clear();
        foreach (var p in products)
        {
          Products.Add(p);
        }
      }
    }
    // 实现对产品的增删改查
    private async void AddProduct_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
      ProductNameBox.Text = "";
      ProductModelBox.Text = "";
      ProductPriceBox.Text = "";
      ProductSupplierBox.Text = "";
      ProductDialog.Tag = null; // 新增
      await ProductDialog.ShowAsync();
    }

    private async void EditProduct_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
      if ((sender as Button)?.DataContext is Product product)
      {
        //   ProductNameBox.Text = product.Name;
        //   ProductModelBox.Text = product.Model;
        //   ProductPriceBox.Text = product.Price.ToString();
        //   ProductSupplierBox.Text = product.Supplier;
        //   ProductDialog.Tag = product; // 编辑
        //   await ProductDialog.ShowAsync();
        // }
      }

    private void DeleteProduct_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
      if ((sender as Button)?.DataContext is Product product)
      {
        Products.Remove(product);
        SaveProducts();
      }
    }

    private void ProductDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
      var name = ProductNameBox.Text.Trim();
      var model = ProductModelBox.Text.Trim();
      var price = double.TryParse(ProductPriceBox.Text, out var p) ? p : 0;
      var supplier = ProductSupplierBox.Text.Trim();
      if (string.IsNullOrEmpty(name)) return;
      if (ProductDialog.Tag is Product editProduct)
      {
        // 编辑
        //editProduct.Name = name;
        //editProduct.Model = model;
        //editProduct.Price = price;
        //editProduct.Supplier = supplier;
      }
      else
      {
        // 新增
        var newProduct = new Product { Name = name, Model = model, Price = price, Supplier = supplier };
        Products.Add(newProduct);
      }
      SaveProducts();
    }

    private void ProductDialog_SecondaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
      // 取消，无需处理
    }

    private void SaveProducts()
    {
      var path = Path.Combine(Directory.GetCurrentDirectory(), "Data", "products.json");
      var json = JsonSerializer.Serialize(Products);
      File.WriteAllText(path, json);
    }
  }
}


