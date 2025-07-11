using System;

namespace BIC_be.Dtos
{
    public class SectionDto
    {
        public string? Title { get; set; }
        public string? Content { get; set; }
    }
    public class StaticPageDto
    {
        public string? PageName { get; set; }
        public string? MainImage { get; set; }
        public string? HeaderTitle { get; set; }
        public string? PageTitle { get; set; }
        public List<SectionDto> Sections { get; set; } = new List<SectionDto>();
    }
}
