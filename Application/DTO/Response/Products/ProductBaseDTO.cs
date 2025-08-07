
using NetcodeHub.Packages.Extensions.Attributes.RequiredGuid;
using System.ComponentModel.DataAnnotations;

namespace Application.DTO.Response.Products
{
    public class ProductBaseDTO
    {
        [Required]
        public string Name { get; set; }
        [Required]
        [Display(Name ="Serial Number")]
        public string SerialNumber { set; get; }
        [NetcodeHubRequiredGuid(ErrorMessage ="Product Location is required")]
        //[RegularExpression(@"^[{(]?[0-9a-fA-F]{8}-([0-9a-fA-F]{4}-){3}[0-9a-fA-F]{12}[")]
         [RegularExpression(@"\b[A-F0-9]{8}(?:-[A-F0-9]{4}){3}-[A-F0-9]{12}\b")]
//        [RegularExpression(@"^[a-f0-9]{8}-([a-f0-9]{4}-){3}[a-f0-9]{12}$"")]

        public Guid LocationId { get; set; }
        [NetcodeHubRequiredGuid(ErrorMessage = "Product Category is required")]
//        [RegularExpression(@"^[{(]?[0-9a-fA-F]{8}-([0-9a-fA-F]{4}-){3}[0-9a-fA-F]{12}[")]
        [RegularExpression(@"\b[A-F0-9]{8}(?:-[A-F0-9]{4}){3}-[A-F0-9]{12}\b")]

        public Guid CategoryId { get; set; }
        [Required]
        [DataType(DataType.Currency)]
        [RegularExpression(@"^\d+(\.\d{1.2})?$")]
        public decimal Price { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { set; get; }
        [Required]
        [MinLength(10)]
        [MaxLength(5000)]
        public string Description { set; get; }
        [Required]
        [Display (Name ="Product Image")]
        public string Base64Image { set; get; }


    }
}
