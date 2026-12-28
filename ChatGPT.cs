using ArcGIS.Desktop.Framework;
using ArcGIS.Desktop.Framework.Contracts;

namespace ChatGPTPane
{
    internal class Module1 : Module { }

    internal class ChatGPTViewModel : DockPane { }

    internal class ShowButton : Button
    {
        protected override void OnClick() =>
            FrameworkApplication.DockPaneManager.Find("ChatGPTPane_Dock")?.Activate();
    }

    public partial class ChatGPTView : System.Windows.Controls.UserControl
    {
        public ChatGPTView() => InitializeComponent();
    }
}
