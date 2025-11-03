using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;
using System;
using System.ComponentModel.Composition;

namespace MermaidFromCSharpExtension
{
    /// <summary>
    /// 監聽 Markdown 文件的 TextView 創建事件
  /// 當使用者打開 .md 文件時，此監聽器會被觸發
    /// </summary>
    [Export(typeof(IWpfTextViewCreationListener))]
    [ContentType("markdown")]
    [TextViewRole(PredefinedTextViewRoles.Document)]
    internal sealed class MarkdownTextViewCreationListener : IWpfTextViewCreationListener
    {
        private readonly MarkdownMermaidInterceptor _interceptor;

        [ImportingConstructor]
   public MarkdownTextViewCreationListener(MarkdownMermaidInterceptor interceptor)
  {
            _interceptor = interceptor ?? throw new ArgumentNullException(nameof(interceptor));
    }

  /// <summary>
        /// 當 Markdown TextView 被創建時呼叫
        /// </summary>
        public void TextViewCreated(IWpfTextView textView)
    {
if (textView == null)
            return;

     // 為這個 TextView 附加我們的處理器
      textView.Properties.GetOrCreateSingletonProperty(
         () => new MermaidAutoProcessor(textView, _interceptor));
        }
    }

    /// <summary>
    /// 處理 Markdown 文件中的 mermaid-auto 區塊
    /// </summary>
    internal sealed class MermaidAutoProcessor : IDisposable
    {
        private readonly IWpfTextView _textView;
        private readonly MarkdownMermaidInterceptor _interceptor;
        private bool _isProcessing;

        public MermaidAutoProcessor(IWpfTextView textView, MarkdownMermaidInterceptor interceptor)
     {
        _textView = textView ?? throw new ArgumentNullException(nameof(textView));
            _interceptor = interceptor ?? throw new ArgumentNullException(nameof(interceptor));

   // 監聽文字變更事件
            _textView.TextBuffer.Changed += OnTextBufferChanged;

       // 監聽文件儲存事件（可選）
    _textView.Closed += OnTextViewClosed;
  }

        private async void OnTextBufferChanged(object sender, TextContentChangedEventArgs e)
   {
       if (_isProcessing)
  return;

            // 檢查是否包含 ```mermaid-auto
        var text = _textView.TextSnapshot.GetText();
            if (!text.Contains("```mermaid-auto"))
      return;

   try
   {
     _isProcessing = true;

  // 呼叫攔截器處理
    var processedText = await _interceptor.BeforeRenderAsync(text);

   // 注意：這裡只是處理，實際的渲染需要整合到 Markdown 預覽
  // 如果 VS 有 Markdown 預覽視窗，需要找到對應的服務來更新預覽
      
   // 記錄處理結果（用於除錯）
      System.Diagnostics.Debug.WriteLine($"Processed markdown with mermaid-auto blocks");
     }
   catch (Exception ex)
     {
          System.Diagnostics.Debug.WriteLine($"Error processing mermaid-auto: {ex.Message}");
       }
       finally
     {
       _isProcessing = false;
         }
        }

        private void OnTextViewClosed(object sender, EventArgs e)
        {
        Dispose();
        }

  public void Dispose()
    {
            _textView.TextBuffer.Changed -= OnTextBufferChanged;
   _textView.Closed -= OnTextViewClosed;
        }
    }
}
