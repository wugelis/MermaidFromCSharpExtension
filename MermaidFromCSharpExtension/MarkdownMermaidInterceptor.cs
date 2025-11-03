using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MermaidFromCSharpExtension
{
    /// <summary>
    /// 假設 SDK 提供某 Markdown 渲染攔截器介面：IMarkdownRendererInterceptor
    /// 若實際 SDK 名稱不同，請改為對應名稱
    /// </summary>
    [Export(typeof(MarkdownMermaidInterceptor))]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public class MarkdownMermaidInterceptor /* : IMarkdownRendererInterceptor */
    {
        private readonly CSharpAnalyzerService _analyzerService;
        private readonly MermaidRendererService _rendererService;

        [ImportingConstructor]
        public MarkdownMermaidInterceptor(CSharpAnalyzerService analyzerService, MermaidRendererService rendererService)
        {
            _analyzerService = analyzerService;
            _rendererService = rendererService;
        }

        /// <summary>
        /// 在 Markdown 渲染前呼叫，讓你修改 markdownText
        /// </summary>
        public async Task<string> BeforeRenderAsync(string markdownText)
        {
            // 找到 ```mermaid-auto …``` 或自定標記
            var result = await ProcessMermaidAutoBlocksAsync(markdownText);
            return result;
        }

        private async Task<string> ProcessMermaidAutoBlocksAsync(string markdown)
        {
            var regex = new System.Text.RegularExpressions.Regex(@"```mermaid\-auto\s*(?<tag>[\s\S]*?)```",
                System.Text.RegularExpressions.RegexOptions.Compiled);
            var replaced = regex.Replace(markdown, match =>
            {
                // tag 可為類別名稱或提示你要分析哪個 C# 類別
                var tag = match.Groups["tag"].Value.Trim();
                // 呼叫分析服務，取得 Mermaid 語法
                var mermaidSyntax = _analyzerService.GenerateMermaidFromCSharp(tag);
                // 呼叫渲染服務，產生圖示 HTML (或圖片)
                var html = _rendererService.RenderMermaidToHtml(mermaidSyntax);
                return html;
            });
            return replaced;
        }
    }
}
