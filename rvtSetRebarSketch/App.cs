using Autodesk.Revit.UI;
using System;
using System.Linq;
using System.Reflection;
using System.Windows.Media.Imaging;

namespace rvtSetRebarSketch
{
    internal class rvtSetRebarSketchApp : IExternalApplication
    {
        private const string TabName = "DOGMA_КР";
        private const string PanelName = "Спецификации";
        private const string HelpURLPath = "https://apilc.1dogma.ru/pages/viewpage.action?pageId=51085814";

        public Result OnStartup(UIControlledApplication application)
        {
            try
            {
                string assemblyName = Assembly.GetExecutingAssembly().Location;
                try
                {
                    application.CreateRibbonTab(TabName);
                }
                catch { }

                RibbonPanel ribbonPanel = application.GetRibbonPanels(TabName).FirstOrDefault(p => p.Name == PanelName);

                if (ribbonPanel == null)
                {
                    ribbonPanel = application.CreateRibbonPanel(TabName, PanelName);
                }

                PushButtonData buttonData = new PushButtonData(name: "SetRebarSketch", text: $"Ведомость{Environment.NewLine}деталей", assemblyName: assemblyName, className: "rvtSetRebarSketch.Command");

                PushButton pushButton = ribbonPanel.AddItem(buttonData) as PushButton;

                pushButton.Image = new BitmapImage(new Uri(@"pack://application:,,,/rvtSetRebarSketch;component/Icons/Icon_32.ico"));
                pushButton.LargeImage = new BitmapImage(new Uri(@"pack://application:,,,/rvtSetRebarSketch;component/Icons/Icon_32.ico"));
                pushButton.ToolTip = "Устанавливает эскизы форм арматурных стержней";

                pushButton.SetContextualHelp(new ContextualHelp(ContextualHelpType.Url, HelpURLPath));

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error: rvtSetRebarSketch", ex.StackTrace);
                return Result.Failed;
            }
        }
        public Result OnShutdown(UIControlledApplication application)
        {
            try
            {
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error: rvtSetRebarSketch", ex.StackTrace);
                return Result.Failed;
            }
        }
    }
}
