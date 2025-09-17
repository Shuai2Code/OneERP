using System;
using System.Text.Json.Serialization;
namespace OneERP.Models
{
  public class Product
  {
    public string? Name { get; set; }
    public string? Model { get; set; }
    public double Price { get; set; }
    public string? Supplier { get; set; }
  }
}
