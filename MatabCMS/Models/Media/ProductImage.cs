using EPiServer.Framework.DataAnnotations;
using System.ComponentModel.DataAnnotations;

namespace MatabCMS.Models.Media
{
    [ContentType(
        DisplayName = "Site Image",
        GUID = "a2e91d50-6d6f-4f5e-9457-4c0d812baf11",
        Description = "Used for uploading and storing images",
        GroupName = SystemTabNames.Content)]
    [MediaDescriptor(ExtensionString = "jpg,jpeg,jpe,ico,gif,bmp,png,svg,webp")]
    public class ProductImage : ImageData
    {
        [CultureSpecific]
        [Display(
            Name = "Alt text",
            Description = "Used for accessibility and SEO",
            GroupName = SystemTabNames.Content,
            Order = 10)]
        public virtual string AltText { get; set; }
    }
}
