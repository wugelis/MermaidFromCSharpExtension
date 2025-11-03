using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using System;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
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
    [ProvideMenuResource("Menus.ctmenu", 1)]
    [Guid(PackageGuidString)]
    public sealed class MermaidFromCSharpExtensionPackage : AsyncPackage
    {
        public const string PackageGuidString = "5c9d2c94-5a31-42bd-8985-6e37e306713f";

        private CompositionContainer _compositionContainer;
        private MarkdownMermaidInterceptor _interceptor;

        protected override async Task InitializeAsync(System.Threading.CancellationToken cancellationToken, IProgress<ServiceProgressData> progress)
        {
            // 你可在這裡註冊服務／事件監聽器
            await base.InitializeAsync(cancellationToken, progress);

            // 切換到 UI 執行緒
            await this.JoinableTaskFactory.SwitchToMainThreadAsync(cancellationToken);

            // 建立 MEF 容器並組合服務
            InitializeMefContainer();

            // 取得攔截器實例
            _interceptor = _compositionContainer.GetExportedValue<MarkdownMermaidInterceptor>();

            // 註冊命令
            await ProcessMermaidAutoCommand.InitializeAsync(this, _interceptor);
        }

        private void InitializeMefContainer()
        {
            // 建立包含當前組件的 MEF Catalog
            var catalog = new AssemblyCatalog(typeof(MermaidFromCSharpExtensionPackage).Assembly);
            _compositionContainer = new CompositionContainer(catalog);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _compositionContainer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
