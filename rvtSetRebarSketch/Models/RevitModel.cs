using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using rvtSetRebarSketch.Views;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace rvtSetRebarSketch.Models
{
    public class RevitModel
    {
        private UIDocument uidoc = null;
        private Document doc = null;

        private string _commandName;

        private const string _sketchLibraryPath = "P:\\0000_BIM\\06_Библиотека\\02_КР\\260_Формы_арматурного_стержня\\Эскизы\\";

        private readonly Guid _par_DOGMA_RebarSketch = new Guid("bf6e307a-419e-4360-9da8-5f1aeb76e63f");//DOGMA_АрмФормаЭскиз
        private const string _par_DOGMA_RebarSketch_Name = "DOGMA_АрмФормаЭскиз";
        private readonly Guid _par_DOGMA_RebarFormCode = new Guid("23dcc5e5-950b-4050-af16-158723bd206c");//DOGMA_АрмФормаКод
        private const string _par_DOGMA_RebarFormCode_Name = "DOGMA_АрмФормаКод";

        private ViewSchedule schedule = null;
        private SharedParameterElement targetParameter = null;


        public RevitModel(UIApplication uiapp, string commandName)
        {
            uidoc = uiapp.ActiveUIDocument;
            doc = uidoc.Document;

            _commandName = commandName;
        }


        public bool GetTargetParameterId()
        {
            string exeptionMessage = string.Empty;

            List<SharedParameterElement> sharedParameters = new FilteredElementCollector(doc).OfClass(typeof(SharedParameterElement)).Cast<SharedParameterElement>().ToList();

            Category rebarCategory = Category.GetCategory(doc, BuiltInCategory.OST_Rebar);

            if (!CheckProjectParameter(sharedParameters, _par_DOGMA_RebarSketch, rebarCategory))
            {
                exeptionMessage += $"Для категории 'Несущая арматура' не назначен параметр проекта '{_par_DOGMA_RebarSketch_Name}'\n";
            }
            if (!CheckProjectParameter(sharedParameters, _par_DOGMA_RebarFormCode, rebarCategory))
            {
                exeptionMessage += $"Для категории 'Несущая арматура' не назначен параметр проекта '{_par_DOGMA_RebarFormCode_Name}'\n";
            }

            if (exeptionMessage == string.Empty)
            {
                targetParameter = sharedParameters.FirstOrDefault(p => p.GuidValue.Equals(_par_DOGMA_RebarSketch));

                return true;
            }

            exeptionMessage += "\n\nОбратитесь к BIM-координатору!";

            new MessageWindow(_commandName, exeptionMessage).ShowDialog();

            return false;
        }


        private bool CheckProjectParameter(List<SharedParameterElement> sharedParameters, Guid guid, Category category)
        {
            SharedParameterElement sharedParameter = sharedParameters.FirstOrDefault(p => p.GuidValue.Equals(guid));

            if (sharedParameter != null)
            {
                InstanceBinding projectParameter = doc.ParameterBindings.get_Item(sharedParameter.GetDefinition()) as InstanceBinding;

                if (projectParameter != null && projectParameter.Categories.Contains(category))
                {
                    return true;
                }
            }
            return false;
        }


        public List<rvtRebar> GetAllRebars()
        {
            List<Element> elements = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_Rebar).Where(el => el is RebarInSystem || el is FamilyInstance || el is Rebar).ToList();

            return elements.Select(e => new rvtRebar(e, doc)).ToList();
        }


        public void SetRebarSketch(List<rvtRebar> rebars)
        {
            if (!Directory.Exists(_sketchLibraryPath))
            {
                new MessageWindow(_commandName, $"Путь к библиотеке эскизов не существует!\nОбратитесь к BIM-координатору!\n\n{_sketchLibraryPath}").ShowDialog();

                return;
            }

            List<Element> rasterImages = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_RasterImages).ToList();

            ImageType errorImage = rasterImages.FirstOrDefault(x => x.Name == "Ошибка.png") as ImageType;

            foreach (var formNumberGroup in rebars.GroupBy(r => r.FormNamber))
            {
                if (formNumberGroup.Key > 1 && formNumberGroup.Key < 1000)
                {
                    foreach (var subtypeNumberGroup in formNumberGroup.GroupBy(r => r.SubtypeNumber))
                    {
                        double sketchCode = formNumberGroup.Key + (subtypeNumberGroup.Key.ToString() != "0" ? (double)subtypeNumberGroup.Key / 10 : 0);
                        string sketchName = subtypeNumberGroup.Key.ToString() != "0" ? $"{formNumberGroup.Key}_{subtypeNumberGroup.Key}" : formNumberGroup.Key.ToString();

                        SetImage(subtypeNumberGroup.ToList(), sketchName, sketchCode, ref rasterImages, ref errorImage);
                    }
                }
            }
        }


        public void SetImage(List<rvtRebar> rebars, string sketchName, double sketchCode, ref List<Element> rasterImages, ref ImageType errorImage)
        {
            ImageType targetImage = rasterImages.FirstOrDefault(x => x.Name == sketchName + ".png") as ImageType;

            if (targetImage != null)
            {
                if (targetImage.Source != ImageTypeSource.Link || targetImage.Path != _sketchLibraryPath + sketchName + ".png")
                {
                    targetImage.ReloadFrom(new ImageTypeOptions(_sketchLibraryPath + sketchName + ".png", false, ImageTypeSource.Link));
                }
            }
            else
            {
                if (File.Exists(_sketchLibraryPath + sketchName + ".png"))
                {
                    targetImage = ImageType.Create(doc, new ImageTypeOptions(_sketchLibraryPath + sketchName + ".png", false, ImageTypeSource.Link));

                    rasterImages.Add(targetImage);
                }
                else
                {
                    if (errorImage == null)
                    {
                        errorImage = ImageType.Create(doc, new ImageTypeOptions(_sketchLibraryPath + "Ошибка.png", false, ImageTypeSource.Link));
                    }
                    sketchCode = -1;
                }
            }

            foreach (rvtRebar rebar in rebars)
            {
                Element element = doc.GetElement(rebar.Id);
                element.get_Parameter(_par_DOGMA_RebarSketch).Set(targetImage?.Id ?? errorImage.Id);
                element.get_Parameter(_par_DOGMA_RebarFormCode).Set(sketchCode);
            }
        }
    }
}

