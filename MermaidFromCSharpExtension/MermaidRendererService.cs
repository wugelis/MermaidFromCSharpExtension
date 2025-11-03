using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MermaidFromCSharpExtension
{
    [Export(typeof(MermaidRendererService))]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public class MermaidRendererService
    {
        public string RenderMermaidToHtml(string mermaidSyntax)
        {
            // 簡化：把 Mermaid 語法包裝為 img 或 <div> 內嵌
            // 實務中你可能呼叫 mermaid-cli、或以 WebView2 在 memory 中產生 SVG，再 base64 嵌入
            var escaped = System.Net.WebUtility.HtmlEncode(mermaidSyntax);
            return $"<pre><code class=\"language-mermaid\">{escaped}</code></pre>";
        }
    }
}
