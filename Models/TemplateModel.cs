using System.Collections.Generic;

namespace PdfTemplateManager.Models
{
    public class TemplateModel
    {
        public string Name { get; set; } = string.Empty;
        public string FullPath { get; set; } = string.Empty;
        public List<string> Variables { get; set; } = new List<string>();

        public override string ToString()
        {
            return $"arquivo={Name}\npath={FullPath}\nvariaveis={string.Join(",", Variables)}";
        }
    }
}
