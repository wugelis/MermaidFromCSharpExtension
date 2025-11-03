using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MermaidFromCSharpExtension
{
    /// <summary>
    /// Auto interceptor for processing mermaid-auto blocks in markdown
    /// </summary>
    public sealed class MarkdownMermaidAutoInterceptor
    {
        private readonly CSharpAnalyzerService _analyzer;
        private readonly MermaidRendererService _renderer;
        private static readonly Regex AutoPattern = new Regex(@"```mermaid-auto\s*(?<tag>[\s\S]*?)```", RegexOptions.Compiled);

        public MarkdownMermaidAutoInterceptor()
        {
            _analyzer = new CSharpAnalyzerService();
            _renderer = new MermaidRendererService();
        }

        public MarkdownMermaidAutoInterceptor(CSharpAnalyzerService analyzer, MermaidRendererService renderer)
        {
            _analyzer = analyzer ?? throw new ArgumentNullException(nameof(analyzer));
            _renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));
        }

        /// <summary>
        /// Processes markdown content and replaces mermaid-auto blocks with generated diagrams
        /// </summary>
        public Task<string> ProcessAsync(string markdown)
        {
            if (string.IsNullOrEmpty(markdown))
                return Task.FromResult(markdown);

            var newContent = AutoPattern.Replace(markdown, match =>
            {
                var tag = match.Groups["tag"].Value.Trim();
                try
                {
                    var mermaidCode = _analyzer.GenerateMermaidFromCSharp(tag);
                    var html = _renderer.RenderMermaidToHtml(mermaidCode);
                    return html;
                }
                catch (Exception ex)
                {
                    // Return error message wrapped in HTML comment for debugging
                    return $"<!-- Error processing mermaid-auto: {ex.Message} -->\n```\nError: Failed to generate diagram for '{tag}'\n```";
                }
            });

            return Task.FromResult(newContent);
        }

        /// <summary>
        /// Synchronous version of ProcessAsync for compatibility
        /// </summary>
        public string Process(string markdown)
        {
            return ProcessAsync(markdown).Result;
        }
    }
}
