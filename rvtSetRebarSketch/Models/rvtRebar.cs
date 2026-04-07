using Autodesk.Revit.DB;
using System;

namespace rvtSetRebarSketch.Models
{
    public class rvtRebar
    {
        private Guid _par_DOGMA_RebarFormNumber = new Guid("9fd2ad8f-69f7-4d6e-9261-8d50de85ac9d");//DOGMA_АрмФормаНомер
        private Guid _par_DOGMA_RebarSubtypeNumber = new Guid("83c6264a-5865-49d0-8876-2c150631527f");//DOGMA_АрмФормаПодтип

        public ElementId Id { get; set; }
        public int FormNamber { get; set; }
        public int SubtypeNumber { get; set; }


        public rvtRebar(Element element, Document doc)
        {
            Id = element.Id;

            Parameter par_FormNumber = element.get_Parameter(_par_DOGMA_RebarFormNumber);

            if (par_FormNumber == null)
            {
                par_FormNumber = element.Document.GetElement(element.GetTypeId()).get_Parameter(_par_DOGMA_RebarFormNumber);
            }
            if (par_FormNumber != null)
            {
                FormNamber = par_FormNumber.AsInteger();
            }

            Parameter par_SubtypeNumber = element.get_Parameter(_par_DOGMA_RebarSubtypeNumber);

            if (par_SubtypeNumber == null)
            {
                par_SubtypeNumber = element.Document.GetElement(element.GetTypeId()).get_Parameter(_par_DOGMA_RebarSubtypeNumber);
            }
            if (par_SubtypeNumber != null)
            {
                SubtypeNumber = par_SubtypeNumber.AsInteger();
            }

        }
    }
}
