using FTN.Common;
using FTN.Services.NetworkModelService.DataModel.Core;
using FTN.Services.NetworkModelService.DataModel.IES_Projects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTN.Services.NetworkModelService.DataModel.Wires
{
    public class PerLengthImpedance : IdentifiedObject
    {
        private List<long> acLineSegments = new List<long>();

        public PerLengthImpedance(long globalId) : base(globalId)
        {
        }

        #region Properties / IAccess implementation

        public List<long> ACLineSegments { get => acLineSegments; set => acLineSegments = value; }

        public override bool HasProperty(ModelCode property)
        {
            switch (property)
            {
                case ModelCode.PLI_ACLINESEGMENTS:
                    return true;

                default:
                    return base.HasProperty(property);
            }
        }

        public override void GetProperty(Property property)
        {
            switch (property.Id)
            {
                case ModelCode.PLI_ACLINESEGMENTS:
                    property.SetValue(acLineSegments);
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
                case ModelCode.PLI_ACLINESEGMENTS:
                    acLineSegments = property.AsReferences();
                    break;

                default:
                    base.SetProperty(property);
                    break;
            }
        }

        #endregion

        #region IReference implementation

        public override void GetReferences(Dictionary<ModelCode, List<long>> references, TypeOfReference refType)
        {
            if (acLineSegments != null && acLineSegments.Count > 0 &&
                (refType == TypeOfReference.Reference || refType == TypeOfReference.Both))
            {
                references[ModelCode.PLI_ACLINESEGMENTS] = new List<long>(acLineSegments);
            }

            base.GetReferences(references, refType);
        }
        public override void AddReference(ModelCode referenceId, long globalId)
        {
            switch (referenceId)
            {
                case ModelCode.ACL_PLI:
                    acLineSegments.Add(globalId);
                    break;

                default:
                    base.AddReference(referenceId, globalId);
                    break;
            }
        }

        public override void RemoveReference(ModelCode referenceId, long globalId)
        {
            switch (referenceId)
            {
                case ModelCode.ACL_PLI:
                    if (acLineSegments.Contains(globalId))
                    {
                        acLineSegments.Remove(globalId);
                    }
                    break;

                default:
                    base.RemoveReference(referenceId, globalId);
                    break;
            }
        }

        #endregion
    }
}
