using System;
using System.Collections.Generic;
using System.IO;
using PdfTemplateManager.Models;

namespace PdfTemplateManager.Services
{
    public class TemplateService
    {
        private readonly StorageService _storage;
        private readonly PdfService _pdfService;
        private readonly TxtService _txtService;

        public TemplateService()
        {
            // Ensure directories exist
            Directory.CreateDirectory("Templates");
            Directory.CreateDirectory("Output");
            
            _storage = new StorageService();
            _pdfService = new PdfService();
            _txtService = new TxtService();
        }

        public void RegisterTemplate(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine($"Arquivo não encontrado. O sistema tentou buscar em: '{path}'");
                Console.WriteLine("Dica: Use Shift + Botão Direito no arquivo -> 'Copiar como caminho' e cole aqui.");
                return;
            }

            Console.WriteLine("Analisando variáveis...");
            List<string> vars = new List<string>();
            string extension = Path.GetExtension(path).ToLower();

            if (extension == ".pdf")
            {
                vars = _pdfService.ExtractVariables(path);
            }
            else if (extension == ".txt")
            {
                vars = _txtService.ExtractVariables(path);
            }
            else
            {
                Console.WriteLine($"Formato '{extension}' não suportado.");
                return;
            }
            
            if (vars.Count == 0)
            {
                Console.WriteLine("Nenhuma variável encontrada (formato #nome).");
            }
            else
            {
                Console.WriteLine($"Variáveis encontradas: {string.Join(", ", vars)}");
            }

            var fileName = Path.GetFileName(path);
            
            var template = new TemplateModel
            {
                Name = fileName,
                FullPath = path,
                Variables = vars
            };

            _storage.SaveTemplate(template);
            Console.WriteLine("Template registrado com sucesso.");
        }

        public void ImportFromNewTemplatesFolder()
        {
            string newTemplatesPath = Path.Combine(Directory.GetCurrentDirectory(), "novos_templates");
            if (!Directory.Exists(newTemplatesPath))
            {
                Directory.CreateDirectory(newTemplatesPath);
            }

            var files = Directory.GetFiles(newTemplatesPath, "*.*")
                                 .Where(s => s.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) || s.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                                 .ToArray();

            if (files.Length == 0)
            {
                Console.WriteLine($"Nenhum arquivo PDF ou TXT encontrado na pasta: {newTemplatesPath}");
                Console.WriteLine("Adicione arquivos nesta pasta para importá-los.");
                return;
            }

            Console.WriteLine("\nArquivos disponíveis em 'novos_templates':");
            for (int i = 0; i < files.Length; i++)
            {
                Console.WriteLine($"{i + 1} - {Path.GetFileName(files[i])}");
            }

            Console.Write("\nEscolha o número do arquivo para incluir: ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= files.Length)
            {
                var selectedFile = files[choice - 1];
                RegisterTemplate(selectedFile);
            }
            else
            {
                Console.WriteLine("Opção inválida.");
            }
        }

        public void ProcessReplacement()
        {
            var templates = _storage.LoadTemplates();
            if (templates.Count == 0)
            {
                Console.WriteLine("Nenhum template registrado.");
                return;
            }

            Console.WriteLine("\nTemplates disponíveis:");
            for (int i = 0; i < templates.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {templates[i].Name} -> {string.Join(", ", templates[i].Variables)}");
            }

            Console.Write("\nEscolha o número do template: ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > templates.Count)
            {
                Console.WriteLine("Opção inválida.");
                return;
            }

            var selectedTemplate = templates[choice - 1];
            var replacements = new Dictionary<string, string>();

            foreach (var variable in selectedTemplate.Variables)
            {
                Console.Write($"Digite o valor para {variable}: ");
                var val = Console.ReadLine();
                replacements[variable] = val ?? "";
            }

            // Determine extension for output
            string extension = Path.GetExtension(selectedTemplate.FullPath).ToLower();
            string outputName = Path.GetFileNameWithoutExtension(selectedTemplate.Name) + "_gerado" + extension;
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Output", outputName);

            Console.WriteLine($"Gerando documento em: {outputPath}");
            try
            {
                if (extension == ".pdf")
                {
                    _pdfService.ReplaceVariables(selectedTemplate.FullPath, outputPath, replacements);
                    Console.WriteLine("PDF gerado com sucesso!");
                }
                else if (extension == ".txt")
                {
                    _txtService.ReplaceVariables(selectedTemplate.FullPath, outputPath, replacements);
                    Console.WriteLine("Arquivo TXT gerado com sucesso!");
                }
                else
                {
                    Console.WriteLine($"Extensão '{extension}' desconhecida para geração.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao gerar documento: {ex.Message}");
            }
        }

        public void RemoveTemplate()
        {
            var templates = _storage.LoadTemplates();
            if (templates.Count == 0)
            {
                Console.WriteLine("Nenhum template registrado para exclusão.");
                return;
            }

            Console.WriteLine("\n--- Excluir Template ---");
            for (int i = 0; i < templates.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {templates[i].Name} ({templates[i].FullPath})");
            }

            Console.Write("\nEscolha o número do template para excluir (ou 0 para cancelar): ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= templates.Count)
            {
                var selectedTemplate = templates[choice - 1];
                Console.Write($"Tem certeza que deseja excluir '{selectedTemplate.Name}'? (S/N): ");
                var confirm = Console.ReadLine();
                if (confirm?.Trim().ToUpper() == "S")
                {
                    _storage.DeleteTemplate(selectedTemplate);
                }
                else
                {
                    Console.WriteLine("Operação cancelada.");
                }
            }
            else if (choice != 0)
            {
                Console.WriteLine("Opção inválida.");
            }
        }
    }
}
