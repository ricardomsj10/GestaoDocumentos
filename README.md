# Gestor de Templates PDF/TXT

Este é um projeto de console em .NET 9.0 para gerenciamento de templates de documentos (PDF e TXT) e substituição automática de variáveis.

## Funcionalidades

- **Importação de Templates**: Permite registrar novos templates (arquivos `.pdf` ou `.txt`) colocados na pasta `novos_templates`.
- **Substituição de Variáveis**: Identifica variáveis no formato `#nome_da_variavel` e solicita valores ao usuário para substituição.
- **Geração de Documentos**: Gera novos documentos na pasta `Output`, mantendo o formato original (PDF ou TXT).
- **Gerenciamento**: Permite excluir templates registrados.

## Pré-requisitos

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

## Instalação e Execução

1. Clone o repositório ou baixe o código fonte.
2. Abra um terminal na pasta do projeto.
3. Restaure os pacotes NuGet (caso necessário):
   ```bash
   dotnet restore
   ```
4. Execute a aplicação:
   ```bash
   dotnet run
   ```

## Como Usar

### 1. Preparar o Modelo
- Crie um arquivo PDF ou TXT.
- Nos locais onde deseja inserir valores variáveis, utilize o prefixo `#` (ex: `#nome`, `#data`, `#cpf`).
- Coloque o arquivo criado na pasta `novos_templates` localizada na raiz do projeto.

### 2. Importar Template
- No menu principal, escolha a **opção 1**.
- O sistema listará os arquivos encontrados na pasta `novos_templates`.
- Selecione o arquivo desejado para registrá-lo no sistema.

### 3. Gerar Documento
- No menu principal, escolha a **opção 2**.
- Selecione um dos templates já registrados.
- O sistema solicitará que você digite os valores para cada variável encontrada no template.
- O documento final será gerado na pasta `Output` com o sufixo `_gerado`.

### 4. Gerenciar Templates
- Utilize a **opção 3** para remover templates que não são mais necessários.

## Testes

O projeto inclui um modo de teste automatizado para verificar a funcionalidade básica.
Para executar os testes, use o comando:

```bash
dotnet run -- test
```

## Estrutura do Projeto

- **Models**: Definições de objetos (Templates).
- **Services**: Lógica de negócio para manipulação de PDFs (`PdfService`), arquivos de texto (`TxtService`) e gerenciamento geral (`TemplateService`).
- **Templates**: Pasta onde os metadados dos templates registrados são armazenados (JSON).
- **novos_templates**: Pasta de entrada para novos arquivos de template.
- **Output**: Pasta de saída para os documentos gerados.

## Dependências

- [iText7](https://itextpdf.com/) (9.5.0) - Manipulação de PDF.
- [PdfPig](https://github.com/UglyToad/PdfPig) (0.1.13) - Extração de conteúdo de PDF.
