using WarehouseManagement.Interfaces;

namespace WarehouseManagement.Models
{
    /// <summary>
    /// Represents an electronic item in the warehouse inventory
    /// </summary>
    public class ElectronicItem : IInventoryItem
    {
        public int Id { get; }
        public string Name { get; }
        public int Quantity { get; set; }
        public string Brand { get; }
        public int WarrantyMonths { get; }

        /// <summary>
        /// Initializes a new instance of the ElectronicItem class
        /// </summary>
        /// <param name="id">Unique item identifier</param>
        /// <param name="name">Item name</param>
        /// <param name="quantity">Current stock quantity</param>
        /// <param name="brand">Brand name</param>
        /// <param name="warrantyMonths">Warranty period in months</param>
        public ElectronicItem(int id, string name, int quantity, string brand, int warrantyMonths)
        {
            Id = id;
            Name = name;
            Quantity = quantity;
            Brand = brand;
            WarrantyMonths = warrantyMonths;
        }

        public override string ToString()
        {
            return $"Electronic [ID: {Id}, Name: {Name}, Quantity: {Quantity}, Brand: {Brand}, Warranty: {WarrantyMonths} months]";
        }
    }
}