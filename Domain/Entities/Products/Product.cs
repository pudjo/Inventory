
using System.ComponentModel.DataAnnotations;


namespace Domain.Entities.Products
{
    public  class Product:ProductBase
    {
        public Category Category { get; set; } = null;
        public Guid CategoryID { get; set; }
        public Location Location { get; set; } = null;
        public Guid LocationId { get; set; }
        [DataType (DataType.Currency)]
        public decimal Price { get; set; }  
        public int Quantity { get; set; }   
        public string SerialNumber {  get; set; }   = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Base64Image { get; set; } = string.Empty;
        public DateTime DateAdded { get; set; } = DateTime.Now;


    }
}
