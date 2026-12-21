
using System.Collections.Generic;
using System.IO.Packaging;

namespace TypeLearn.Models
{
    public class PracticeCategory
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public string? Description { get; set; }

        // A category can contain multiple passages.
        public ICollection<Passage> Passages { get; set; }
            = new List<Passage>();
    }
}
