using EPiServer.Web;
using System.ComponentModel.DataAnnotations;

namespace MatabCMS.Models.Blocks
{
    [ContentType(
        DisplayName = "Product Block",
        GUID = "b3a9dd2e-d6f1-46d7-a48a-9b21b2c7b030",
        Description = "A block that displays an image, title, description, and price.",
        GroupName = SystemTabNames.Content)]
    [ImageUrl("/static/gfx/product-block-icon.png")]
    public class ProductBlock : BlockData
    {
        [Display(
            Name = "Image",
            Description = "Product image",
            GroupName = SystemTabNames.Content,
            Order = 10)]
        [UIHint(UIHint.Image)]
        public virtual ContentReference Image { get; set; }

        [Display(
            Name = "Title",
            Description = "Product title",
            GroupName = SystemTabNames.Content,
            Order = 20)]
        public virtual string Title { get; set; }

        [Display(
            Name = "Description",
            Description = "Product description",
            GroupName = SystemTabNames.Content,
            Order = 30)]
        [UIHint(UIHint.Textarea)]
        public virtual string Description { get; set; }

        [Display(
            Name = "Price",
            Description = "Product price in SEK",
            GroupName = SystemTabNames.Content,
            Order = 40)]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive number")]
        public virtual double Price { get; set; }
    }
}
