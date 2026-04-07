using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using rvtSetRebarSketch.Models;
using rvtSetRebarSketch.Views;
using System;
using System.Collections.Generic;
using System.Linq;

namespace rvtSetRebarSketch
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]

    public class Command : IExternalCommand
    {
        internal static UIApplication uiapp;
        internal static UIDocument uidoc;
        internal static Document doc;

        const string commandName = "Ведомость деталей";

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            uiapp = commandData.Application;
            uidoc = uiapp.ActiveUIDocument;
            doc = uidoc.Document;

            try
            {
                RevitModel rvtModel = new RevitModel(uiapp, commandName);

                if (rvtModel.GetTargetParameterId())
                {
                    using (Transaction transaction = new Transaction(doc))
                    {
                        transaction.Start("SetRebarSketch");

                        List<rvtRebar> rebars = rvtModel.GetAllRebars();

                        if (rebars.Any())
                        {
                            rvtModel.SetRebarSketch(rebars);
                        }

                        transaction.Commit();

                    }
                    return Result.Succeeded;
                }
                return Result.Cancelled;
            }
            catch (Exception ex)
            {
                new MessageWindow(commandName, ex.Message + "\n\n" + ex.StackTrace).ShowDialog();
                return Result.Cancelled;
            }
        }
    }
}
