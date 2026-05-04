using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Models
{
    public class Project
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string ImageUrl { get; set; }

        public string Category { get; set; }

        public string GitHubUrl { get; set; }

        public string LiveDemoUrl { get; set; }
        [NotMapped]
        public IFormFile ImageFile { get; set; }

        public ICollection<ProjectImage> Images { get; set; }
    }
}
