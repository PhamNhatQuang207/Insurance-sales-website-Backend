using System;

namespace BIC_be.Dtos
{

    public class ProductSlugDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Slug { get; set; }
    }
    public class CategoryHeaderDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public List<ProductSlugDto> Products { get; set; } = new List<ProductSlugDto>();
    }
}