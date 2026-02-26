using FTN.Services.NetworkModelService.DataModel.Wires;
using System;
using System.Collections.Generic;
using FTN.Common;

namespace FTN.Services.NetworkModelService.DataModel.IES_Projects
{
    public class PerLengthSequenceImpedance : PerLengthImpedance
    {
        private float b0ch;
        private float bch;
        private float g0ch;
        private float gch;
        private float r;
        private float r0;
        private float x;
        private float x0;

        public PerLengthSequenceImpedance(long globalId) : base(globalId)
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

        #endregion Properties

        #region IAccess implementation

        public override bool HasProperty(ModelCode property)
        {
            switch (property)
            {
                case ModelCode.PLSI_B0CH:
                case ModelCode.PLSI_BCH:
                case ModelCode.PLSI_G0CH:
                case ModelCode.PLSI_GCH:
                case ModelCode.PLSI_R:
                case ModelCode.PLSI_R0:
                case ModelCode.PLSI_X:
                case ModelCode.PLSI_X0:
                    return true;

                default:
                    return base.HasProperty(property);
            }
        }

        public override void GetProperty(Property property)
        {
            switch (property.Id)
            {
                case ModelCode.PLSI_B0CH:
                    property.SetValue(b0ch);
                    break;
                case ModelCode.PLSI_BCH:
                    property.SetValue(bch);
                    break;
                case ModelCode.PLSI_G0CH:
                    property.SetValue(g0ch);
                    break;
                case ModelCode.PLSI_GCH:
                    property.SetValue(gch);
                    break;
                case ModelCode.PLSI_R:
                    property.SetValue(r);
                    break;
                case ModelCode.PLSI_R0:
                    property.SetValue(r0);
                    break;
                case ModelCode.PLSI_X:
                    property.SetValue(x);
                    break;
                case ModelCode.PLSI_X0:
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
                case ModelCode.PLSI_B0CH:
                    b0ch = property.AsFloat();
                    break;
                case ModelCode.PLSI_BCH:
                    bch = property.AsFloat();
                    break;
                case ModelCode.PLSI_G0CH:
                    g0ch = property.AsFloat();
                    break;
                case ModelCode.PLSI_GCH:
                    gch = property.AsFloat();
                    break;
                case ModelCode.PLSI_R:
                    r = property.AsFloat();
                    break;
                case ModelCode.PLSI_R0:
                    r0 = property.AsFloat();
                    break;
                case ModelCode.PLSI_X:
                    x = property.AsFloat();
                    break;
                case ModelCode.PLSI_X0:
                    x0 = property.AsFloat();
                    break;

                default:
                    base.SetProperty(property);
                    break;
            }
        }

        #endregion IAccess implementation
    }
}
