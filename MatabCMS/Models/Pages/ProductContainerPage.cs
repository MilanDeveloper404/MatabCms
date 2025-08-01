using MatabCMS.Models.Blocks;
using System.ComponentModel.DataAnnotations;

namespace MatabCMS.Models.Pages
{
    [ContentType(DisplayName = "Product Container Page", GUID = "d74aa8be-58b9-4b93-bf49-b0412f34a1aa")]

    [AvailableContentTypes(Availability.None)]
    public class ProductContainerPage : PageData
    {
        [Display(
    Name = "Product Blocks",
    Description = "List of Product Blocks for API consumption",
    GroupName = SystemTabNames.Content,
    Order = 100),
    AllowedTypes(typeof(ProductBlock))]
        public virtual ContentArea ProductBlocks { get; set; }
    }
}
