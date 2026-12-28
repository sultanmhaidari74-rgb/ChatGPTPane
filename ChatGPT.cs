using System;
using ArcGIS.Desktop.Framework;
using ArcGIS.Desktop.Framework.Contracts;

namespace ChatGPTPane
{
    internal class Module1 : Module { }

    internal abstract class WebPaneViewModel : DockPane
    {
        public abstract Uri Url { get; }
    }

    // ChatGPT
    internal class ChatGPTViewModel : WebPaneViewModel
    {
        public override Uri Url { get; } = new Uri("https://chatgpt.com");
    }

    internal class ShowButton : Button
    {
        protected override void OnClick() =>
            FrameworkApplication.DockPaneManager.Find("ChatGPTPane_Dock")?.Activate();
    }

    // Claude
    internal class ClaudeViewModel : WebPaneViewModel
    {
        public override Uri Url { get; } = new Uri("https://claude.ai");
    }

    internal class ShowClaudeButton : Button
    {
        protected override void OnClick() =>
            FrameworkApplication.DockPaneManager.Find("ClaudePane_Dock")?.Activate();
    }

    // DeepSeek
    internal class DeepSeekViewModel : WebPaneViewModel
    {
        public override Uri Url { get; } = new Uri("https://chat.deepseek.com");
    }

    internal class ShowDeepSeekButton : Button
    {
        protected override void OnClick() =>
            FrameworkApplication.DockPaneManager.Find("DeepSeekPane_Dock")?.Activate();
    }

    // Qwen
    internal class QwenViewModel : WebPaneViewModel
    {
        public override Uri Url { get; } = new Uri("https://chat.qwen.ai");
    }

    internal class ShowQwenButton : Button
    {
        protected override void OnClick() =>
            FrameworkApplication.DockPaneManager.Find("QwenPane_Dock")?.Activate();
    }

    public partial class ChatGPTView : System.Windows.Controls.UserControl
    {
        public ChatGPTView() => InitializeComponent();
    }
}
