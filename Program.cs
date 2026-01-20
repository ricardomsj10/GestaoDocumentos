using System;
using System.IO;
using PdfTemplateManager.Services;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;

namespace PdfTemplateManager
{
    class Program
    {
        static void Main(string[] args)
        {
            var templateService = new TemplateService();

            if (args.Length > 0 && args[0] == "test")
            {
                RunTest(templateService);
                return;
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Gestor de Templates PDF ===");
                Console.WriteLine("1 - Incluir documento");
                Console.WriteLine("2 - Fazer replace");
                Console.WriteLine("3 - Excluir template");
                Console.WriteLine("4 - Como usar");
                Console.WriteLine("5 - Sair");
                Console.WriteLine("===============================");
                Console.Write("Opção: ");

                var option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        templateService.ImportFromNewTemplatesFolder();
                        Pause();
                        break;
                    case "2":
                        templateService.ProcessReplacement();
                        Pause();
                        break;
                    case "3":
                        templateService.RemoveTemplate();
                        Pause();
                        break;
                    case "4":
                        ShowHelp();
                        Pause();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Opção inválida!");
                        Pause();
                        break;
                }
            }
        }

        static void RunTest(TemplateService templateService)
        {
            Console.WriteLine("=== MODO DE TESTE ===");
            
            // --- TEST PDF ---
            Console.WriteLine("\n--- TEST: PDF ---");
            string testPdfPath = Path.Combine(Directory.GetCurrentDirectory(), "test_template.pdf");
            CreateDummyPdf(testPdfPath);
            Console.WriteLine($"[TEST] PDF Criado: {testPdfPath}");

            Console.WriteLine("[TEST] Registrando PDF...");
            templateService.RegisterTemplate(testPdfPath);

            Console.WriteLine("[TEST] Replace PDF...");
            var replacements = new System.Collections.Generic.Dictionary<string, string>
            {
                { "#nome", "Ricardo" },
                { "#data", DateTime.Now.ToString("dd/MM/yyyy") }
            };

            var pdfService = new PdfService();
            string outputPdfPath = Path.Combine(Directory.GetCurrentDirectory(), "Output", "test_output.pdf");
            pdfService.ReplaceVariables(testPdfPath, outputPdfPath, replacements);

            if (File.Exists(outputPdfPath)) Console.WriteLine($"[TEST] Sucesso PDF! Saída: {outputPdfPath}");
            else Console.WriteLine("[TEST] Falha PDF: Arquivo não encontrado.");

            // --- TEST TXT ---
            Console.WriteLine("\n--- TEST: TXT ---");
            string testTxtPath = Path.Combine(Directory.GetCurrentDirectory(), "test_template.txt");
            File.WriteAllText(testTxtPath, "Contrato Simples\nEu, #nome, aceito tudo no dia #data.\nFim.");
            Console.WriteLine($"[TEST] TXT Criado: {testTxtPath}");

            Console.WriteLine("[TEST] Registrando TXT...");
            templateService.RegisterTemplate(testTxtPath);

            Console.WriteLine("[TEST] Replace TXT...");
            var txtService = new TxtService();
            string outputTxtPath = Path.Combine(Directory.GetCurrentDirectory(), "Output", "test_output.txt");
            txtService.ReplaceVariables(testTxtPath, outputTxtPath, replacements);

            if (File.Exists(outputTxtPath))
            {
                string content = File.ReadAllText(outputTxtPath);
                if (content.Contains("Ricardo") && !content.Contains("#nome"))
                {
                    Console.WriteLine($"[TEST] Sucesso TXT! Conteúdo validado.");
                }
                else
                {
                    Console.WriteLine($"[TEST] Falha TXT: Conteúdo incorreto -> {content}");
                }
            }
            else
            {
                Console.WriteLine("[TEST] Falha TXT: Arquivo não encontrado.");
            }
        }

        static void CreateDummyPdf(string path)
        {
            using (var writer = new iText.Kernel.Pdf.PdfWriter(path))
            using (var pdf = new iText.Kernel.Pdf.PdfDocument(writer))
            using (var doc = new iText.Layout.Document(pdf))
            {
                doc.Add(new iText.Layout.Element.Paragraph("Contrato de Prestação de Serviços"));
                doc.Add(new iText.Layout.Element.Paragraph("Eu, #nome, portador do CPF #cpf, declaro estar ciente."));
                doc.Add(new iText.Layout.Element.Paragraph("Data: #data"));
                doc.Add(new iText.Layout.Element.Paragraph("Assinatura: ____________________"));
            }
        }

        static void ShowHelp()
        {
            Console.Clear();
            Console.WriteLine("=== COMO USAR ===");
            Console.WriteLine("Este programa permite gerenciar modelos de documentos (PDF e TXT) e substituir variáveis automaticamente.");
            Console.WriteLine("\nPASSO 1: Preparar o Modelo");
            Console.WriteLine("- Crie um arquivo PDF ou TXT.");
            Console.WriteLine("- No lugar onde deve entrar um valor variável, digite o nome começando com '#' (ex: #nome, #data, #cpf).");
            Console.WriteLine("- Coloque este arquivo na pasta 'novos_templates' (dentro da pasta do programa).");
            
            Console.WriteLine("\nPASSO 2: Importar (Menu 1)");
            Console.WriteLine("- Escolha a opção 1 no menu.");
            Console.WriteLine("- O programa vai listar os arquivos da pasta 'novos_templates'.");
            Console.WriteLine("- Selecione o número do arquivo para registrá-lo no sistema.");
            
            Console.WriteLine("\nPASSO 3: Gerar Documento (Menu 2)");
            Console.WriteLine("- Escolha a opção 2.");
            Console.WriteLine("- Selecione um template já registrado.");
            Console.WriteLine("- O programa pedirá que você digite os valores para cada variável encontrada (ex: Digite valor para #nome).");
            Console.WriteLine("- O arquivo final será gerado na pasta 'Output' com o sufixo '_gerado'.");
            Console.WriteLine("  * PDFs mantêm a fonte e estilo original.");
            Console.WriteLine("  * TXTs são gerados como texto simples.");
            
            Console.WriteLine("\nPASSO 4: Gerenciar (Menu 3)");
            Console.WriteLine("- Use a opção 3 se quiser remover um template da lista do sistema.");
        }

        static void Pause()
        {
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}
