using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MermaidFromCSharpExtension
{
    [Export(typeof(CSharpAnalyzerService))]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public class CSharpAnalyzerService
    {
        public string GenerateMermaidFromCSharp(string targetTag)
        {
            // 範例：使用 MSBuildWorkspace 打開 solution，找出 targetTag 所指定的類別，產生   Mermaid 語法
            // 在實務中你可能需要取得當前 Solution 或 Project 上下文。
            // 以下只是示意：
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("classDiagram");
            sb.AppendLine($"    {targetTag} <|-- SomeBaseClass");
            sb.AppendLine($"    {targetTag} : +Method1()");
            sb.AppendLine($"    {targetTag} : +Property1");
            return sb.ToString();
        }
    }
}
