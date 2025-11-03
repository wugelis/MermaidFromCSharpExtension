using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using System;
using System.ComponentModel.Design;
using SystemTasks = System.Threading.Tasks;

namespace MermaidFromCSharpExtension
{
    /// <summary>
    /// 提供 "處理 Mermaid Auto 區塊" 命令
  /// 使用者可以透過命令面板或快捷鍵觸發
    /// </summary>
    internal sealed class ProcessMermaidAutoCommand
    {
        public const int CommandId = 0x0100;
        public static readonly Guid CommandSet = new Guid("a1b2c3d4-e5f6-4a5b-9c8d-1e2f3a4b5c6d");

      private readonly AsyncPackage _package;
   private readonly MarkdownMermaidInterceptor _interceptor;

 private ProcessMermaidAutoCommand(AsyncPackage package, OleMenuCommandService commandService, MarkdownMermaidInterceptor interceptor)
        {
            _package = package ?? throw new ArgumentNullException(nameof(package));
         _interceptor = interceptor ?? throw new ArgumentNullException(nameof(interceptor));

   commandService = commandService ?? throw new ArgumentNullException(nameof(commandService));

            var menuCommandID = new CommandID(CommandSet, CommandId);
 var menuItem = new OleMenuCommand(Execute, menuCommandID);
   commandService.AddCommand(menuItem);
        }

        public static ProcessMermaidAutoCommand Instance { get; private set; }

     private Microsoft.VisualStudio.Shell.IAsyncServiceProvider ServiceProvider => _package;

        public static async SystemTasks.Task InitializeAsync(AsyncPackage package, MarkdownMermaidInterceptor interceptor)
        {
await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync(package.DisposalToken);

var commandService = await package.GetServiceAsync(typeof(IMenuCommandService)) as OleMenuCommandService;
    Instance = new ProcessMermaidAutoCommand(package, commandService, interceptor);
  }

        private async void Execute(object sender, EventArgs e)
        {
            await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();

        try
   {
           // 取得當前的文字視圖
         var textView = await GetActiveTextViewAsync();
          if (textView == null)
           {
        ShowMessage("無法取得當前的編輯器視圖", "Mermaid Auto", OLEMSGICON.OLEMSGICON_WARNING);
        return;
     }

     // 取得文件內容
    var snapshot = textView.TextSnapshot;
           var text = snapshot.GetText();

  // 檢查是否包含 mermaid-auto 區塊
          if (!text.Contains("```mermaid-auto"))
                {
         ShowMessage("文件中沒有找到 ```mermaid-auto 區塊", "Mermaid Auto", OLEMSGICON.OLEMSGICON_INFO);
         return;
      }

      // 處理內容
  var processedText = await _interceptor.BeforeRenderAsync(text);

         // 替換文件內容
    using (var edit = textView.TextBuffer.CreateEdit())
   {
    edit.Replace(0, snapshot.Length, processedText);
                    edit.Apply();
                }

   ShowMessage("成功處理 mermaid-auto 區塊！", "Mermaid Auto", OLEMSGICON.OLEMSGICON_INFO);
        }
        catch (Exception ex)
   {
          ShowMessage($"處理時發生錯誤：{ex.Message}", "Mermaid Auto", OLEMSGICON.OLEMSGICON_CRITICAL);
   }
        }

        private void ShowMessage(string message, string title, OLEMSGICON icon)
        {
      ThreadHelper.ThrowIfNotOnUIThread();
            VsShellUtilities.ShowMessageBox(
      _package,
                message,
       title,
 icon,
     OLEMSGBUTTON.OLEMSGBUTTON_OK,
            OLEMSGDEFBUTTON.OLEMSGDEFBUTTON_FIRST);
        }

  private async SystemTasks.Task<IWpfTextView> GetActiveTextViewAsync()
        {
            await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();

            var textManager = await ServiceProvider.GetServiceAsync(typeof(Microsoft.VisualStudio.TextManager.Interop.SVsTextManager))
  as Microsoft.VisualStudio.TextManager.Interop.IVsTextManager;

  if (textManager == null)
        return null;

            textManager.GetActiveView(1, null, out var textView);
         if (textView == null)
         return null;

            var userData = textView as Microsoft.VisualStudio.TextManager.Interop.IVsUserData;
       if (userData == null)
          return null;

 var guidViewHost = Microsoft.VisualStudio.Editor.DefGuidList.guidIWpfTextViewHost;
         userData.GetData(ref guidViewHost, out var holder);

   var viewHost = holder as IWpfTextViewHost;
       return viewHost?.TextView;
        }
    }
}
