using FTN.Common;
using FTN.Services.NetworkModelService.DataModel.Core;
using FTN.Services.NetworkModelService.DataModel.Wires;
using System;
using System.Collections.Generic;

namespace FTN.Services.NetworkModelService.DataModel.IES_Projects
{
    public class ACLineSegment : Conductor
    {
        private float b0ch;
        private float bch;
        private float g0ch;
        private float gch;
        private float r;
        private float r0;
        private float x;
        private float x0;

        // Veza ka PerLengthSequenceImpedance (0..1)
        private long perLengthImpedance = 0;

        public ACLineSegment(long globalId) : base(globalId)
        {
        }

        #region Properties

        public float B0ch { get => b0ch; set => b0ch = value; }
        public float Bch { get => bch; set => bch = value; }
        public float G0ch { get => g0ch; set => g0ch = value; }
        public float Gch { get => gch; set => gch = value; }
        public float R { get => r; set => r = value; }
        public float R0 { get => r0; set => r0 = value; }
        public float X { get => x; set => x = value; }
        public float X0 { get => x0; set => x0 = value; }

        public long PerLengthImpedance
        {
            get => perLengthImpedance;
            set => perLengthImpedance = value;
        }

        #endregion

        #region GDA Overrides

        public override bool HasProperty(ModelCode property)
        {
            switch (property)
            {
                case ModelCode.ACL_B0CH:
                case ModelCode.ACL_BCH:
                case ModelCode.ACL_G0CH:
                case ModelCode.ACL_GCH:
                case ModelCode.ACL_R:
                case ModelCode.ACL_R0:
                case ModelCode.ACL_X:
                case ModelCode.ACL_X0:
                case ModelCode.ACL_PLI:
                    return true;

                default:
                    return base.HasProperty(property);
            }
        }

        public override void GetProperty(Property property)
        {
            switch (property.Id)
            {
                case ModelCode.ACL_B0CH: property.SetValue(b0ch); break;
                case ModelCode.ACL_BCH: property.SetValue(bch); break;
                case ModelCode.ACL_G0CH: property.SetValue(g0ch); break;
                case ModelCode.ACL_GCH: property.SetValue(gch); break;
                case ModelCode.ACL_R: property.SetValue(r); break;
                case ModelCode.ACL_R0: property.SetValue(r0); break;
                case ModelCode.ACL_X: property.SetValue(x); break;
                case ModelCode.ACL_X0: property.SetValue(x0); break;
                case ModelCode.ACL_PLI: property.SetValue(perLengthImpedance); break;

                default: base.GetProperty(property); break;
            }
        }

        public override void SetProperty(Property property)
        {
            switch (property.Id)
            {
                case ModelCode.ACL_B0CH: b0ch = property.AsFloat(); break;
                case ModelCode.ACL_BCH: bch = property.AsFloat(); break;
                case ModelCode.ACL_G0CH: g0ch = property.AsFloat(); break;
                case ModelCode.ACL_GCH: gch = property.AsFloat(); break;
                case ModelCode.ACL_R: r = property.AsFloat(); break;
                case ModelCode.ACL_R0: r0 = property.AsFloat(); break;
                case ModelCode.ACL_X: x = property.AsFloat(); break;
                case ModelCode.ACL_X0: x0 = property.AsFloat(); break;
                case ModelCode.ACL_PLI: perLengthImpedance = property.AsLong(); break;

                default: base.SetProperty(property); break;
            }
        }

        public override void AddReference(ModelCode referenceId, long globalId)
        {
            switch (referenceId)
            {
                case ModelCode.ACL_PLI:
                    perLengthImpedance = globalId;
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
                    if (perLengthImpedance == globalId)
                        perLengthImpedance = 0;
                    break;

                default:
                    base.RemoveReference(referenceId, globalId);
                    break;
            }
        }

        public override void GetReferences(Dictionary<ModelCode, List<long>> references, TypeOfReference refType)
        {
            if (perLengthImpedance != 0 && (refType == TypeOfReference.Reference || refType == TypeOfReference.Both))
                references[ModelCode.ACL_PLI] = new List<long>() { perLengthImpedance };

            base.GetReferences(references, refType);
        }

        #endregion
    }
}
