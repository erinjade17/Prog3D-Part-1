using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServicesApp.Models
{
    public class Issue
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Location { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public List<string> AttachmentPaths { get; set; } = new List<string>();
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Submitted"; // placeholder for future status tracking


        public override string ToString()
        {
            return $"[{CreatedAt:g}] {Category} at {Location} — {Description?.Substring(0, Math.Min(40, Description.Length))}...";
        }
    }
}
