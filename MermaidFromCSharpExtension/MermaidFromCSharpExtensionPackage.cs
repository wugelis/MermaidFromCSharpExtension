using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using System;
using System.Runtime.InteropServices;
using System.Threading;
using Task = System.Threading.Tasks.Task;

namespace MermaidFromCSharpExtension
{
    /// <summary>
    /// 主 Package 類別，負責註冊與啟動
    /// </summary>
    [PackageRegistration(UseManagedResourcesOnly = true, AllowsBackgroundLoading = true)]
    [InstalledProductRegistration("MermaidFromCSharp", "Generates Mermaid diagrams from C# and embeds into Markdown", "1.0")]
    [ProvideAutoLoad(UIContextGuids80.NoSolution, PackageAutoLoadFlags.BackgroundLoad)]
    public sealed class MermaidFromCSharpExtensionPackage : AsyncPackage
    {
        protected override async Task InitializeAsync(System.Threading.CancellationToken cancellationToken, IProgress<ServiceProgressData> progress)
        {
            // 你可在這裡註冊服務／事件監聽器
            await base.InitializeAsync(cancellationToken, progress);

            // 註冊 Markdown Mermaid 攔截器服務 (假設 SDK 支援)
            var interceptor = await this.GetServiceAsync(typeof(MarkdownMermaidInterceptor)) as MarkdownMermaidAutoInterceptor;
            // 若需進一步註冊 DI／Service Locator，這裡 setup
        }
    }
}
