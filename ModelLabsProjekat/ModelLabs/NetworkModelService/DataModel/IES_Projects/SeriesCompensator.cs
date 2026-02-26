using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FTN.Common;
using FTN.Services.NetworkModelService.DataModel.Core;

namespace FTN.Services.NetworkModelService.DataModel.IES_Projects
{
    public class SeriesCompensator : ConductingEquipment
    {
        private float r;
        private float r0;
        private float x;
        private float x0;

        public SeriesCompensator(long globalId) : base(globalId)
        {
        }

        #region IAccess implementation

        public override bool HasProperty(ModelCode property)
        {
            switch (property)
            {
                case ModelCode.SERIESCOMP_R:
                case ModelCode.SERIESCOMP_R0:
                case ModelCode.SERIESCOMP_X:
                case ModelCode.SERIESCOMP_X0:
                    return true;

                default:
                    return base.HasProperty(property);
            }
        }

        public override void GetProperty(Property property)
        {
            switch (property.Id)
            {
                case ModelCode.SERIESCOMP_R:
                    property.SetValue(r);
                    break;

                case ModelCode.SERIESCOMP_R0:
                    property.SetValue(r0);
                    break;

                case ModelCode.SERIESCOMP_X:
                    property.SetValue(x);
                    break;

                case ModelCode.SERIESCOMP_X0:
                    property.SetValue(x0);
                    break;

                default:
                    base.GetProperty(property);
                    break;
            }
        }

        public override void SetProperty(Property property)
        {
            switch (property.Id)
            {
                case ModelCode.SERIESCOMP_R:
                    r = property.AsFloat();
                    break;

                case ModelCode.SERIESCOMP_R0:
                    r0 = property.AsFloat();
                    break;

                case ModelCode.SERIESCOMP_X:
                    x = property.AsFloat();
                    break;

                case ModelCode.SERIESCOMP_X0:
                    x0 = property.AsFloat();
                    break;

                default:
                    base.SetProperty(property);
                    break;
            }
        }

        #endregion IAccess implementation

        #region IReference implementation

        public override void GetReferences(Dictionary<ModelCode, List<long>> references, TypeOfReference refType)
        {
            // Trenutno nema referenci, ali kostur je spreman
            base.GetReferences(references, refType);
        }

        #endregion IReference implementation
    }
}
