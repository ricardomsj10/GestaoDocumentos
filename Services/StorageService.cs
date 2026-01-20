using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PdfTemplateManager.Models;

namespace PdfTemplateManager.Services
{
    public class StorageService
    {
        private readonly string _filePath;
        private const string Separator = "---";

        public StorageService(string filePath = "templates.txt")
        {
            _filePath = filePath;
        }

        public void SaveTemplate(TemplateModel template)
        {
            var templates = LoadTemplates();
            
            // Avoid duplicates
            if (templates.Any(t => t.FullPath.Equals(template.FullPath, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Template já existe no registro.");
                return;
            }

            using (var writer = new StreamWriter(_filePath, true))
            {
                writer.WriteLine(template.ToString());
                writer.WriteLine(Separator);
            }
        }

        public void DeleteTemplate(TemplateModel templateToDelete)
        {
            var templates = LoadTemplates();
            var countBefore = templates.Count;
            
            templates.RemoveAll(t => t.FullPath.Equals(templateToDelete.FullPath, StringComparison.OrdinalIgnoreCase));
            
            if (templates.Count == countBefore)
            {
                Console.WriteLine("Template não encontrado para exclusão.");
                return;
            }

            // Rewrite file
            using (var writer = new StreamWriter(_filePath, false))
            {
                foreach (var t in templates)
                {
                    writer.WriteLine(t.ToString());
                    writer.WriteLine(Separator);
                }
            }
            Console.WriteLine("Template excluído com sucesso.");
        }

        public List<TemplateModel> LoadTemplates()
        {
            var templates = new List<TemplateModel>();
            if (!File.Exists(_filePath)) return templates;

            var lines = File.ReadAllLines(_filePath);
            var currentTemplate = new TemplateModel();
            
            foreach (var line in lines)
            {
                if (line.Trim() == Separator)
                {
                    if (!string.IsNullOrEmpty(currentTemplate.Name))
                    {
                        templates.Add(currentTemplate);
                        currentTemplate = new TemplateModel();
                    }
                    continue;
                }

                var parts = line.Split('=', 2);
                if (parts.Length < 2) continue;

                var key = parts[0].Trim();
                var value = parts[1].Trim();

                switch (key)
                {
                    case "arquivo":
                        currentTemplate.Name = value;
                        break;
                    case "path":
                        currentTemplate.FullPath = value;
                        break;
                    case "variaveis":
                        currentTemplate.Variables = value.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                                         .Select(v => v.Trim())
                                                         .ToList();
                        break;
                }
            }

            // Add last one if file didn't end with separator
            if (!string.IsNullOrEmpty(currentTemplate.Name) && !templates.Contains(currentTemplate))
            {
                templates.Add(currentTemplate);
            }

            return templates;
        }
    }
}
