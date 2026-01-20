using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace PdfTemplateManager.Services
{
    public class TxtService
    {
        public List<string> ExtractVariables(string filePath)
        {
            var variables = new HashSet<string>();
            try
            {
                string content = File.ReadAllText(filePath);
                
                // Matches #word (alphanumeric + underscore)
                var matches = Regex.Matches(content, @"#\w+");
                
                foreach (Match match in matches)
                {
                    variables.Add(match.Value);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao ler arquivo TXT: {ex.Message}");
            }
            return variables.ToList();
        }

        public void ReplaceVariables(string inputPath, string outputPath, Dictionary<string, string> replacements)
        {
            try
            {
                string content = File.ReadAllText(inputPath);

                foreach (var kvp in replacements)
                {
                    // Case insensitive replacement could be tricky with simple String.Replace
                    // But if we assume variables are consistently cased as detected, simple Replace works.
                    // The detection uses regex which is case sensitive by default unless specified otherwise.
                    // We will just do direct replacement of the key found.
                    content = content.Replace(kvp.Key, kvp.Value);
                }

                File.WriteAllText(outputPath, content);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao gerar arquivo TXT: {ex.Message}");
                throw; // Rethrow to let caller handle logging if needed
            }
        }
    }
}
