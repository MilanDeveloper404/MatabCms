using EPiServer.Web.Routing;
using MatabCMS.Models;
using MatabCMS.Models.Blocks;
using MatabCMS.Models.Pages;
using Microsoft.AspNetCore.Mvc;

namespace MatabCMS.Controllers
{
    [ApiController]
    [Route("api")]
    public class ProductApiController : ControllerBase
    {
        private readonly IContentLoader _contentLoader;
        private readonly UrlResolver _urlResolver;

        public ProductApiController(IContentLoader contentLoader, UrlResolver urlResolver)
        {
            _contentLoader = contentLoader;
            _urlResolver = urlResolver;
        }

        [HttpGet("products")]
        public IActionResult GetAllProducts()
        {
            var containerPage = _contentLoader.GetChildren<ProductContainerPage>(ContentReference.RootPage).OfType<ProductContainerPage>().Single();

            if (containerPage?.ProductBlocks == null || containerPage.ProductBlocks.IsEmpty)
                return NotFound("No products found.");

            var products = containerPage.ProductBlocks
                .Items
                .Select(item => _contentLoader.Get<ProductBlock>(item.ContentLink))
                .Select(p => new ProductDto
                {
                    Title = p.Title,
                    Description = p.Description,
                    Price = p.Price,
                    ImageUrl = p.Image != null ? _urlResolver.GetUrl(p.Image) : null
                })
                .ToList();

            return Ok(products);
        }
    }
}
