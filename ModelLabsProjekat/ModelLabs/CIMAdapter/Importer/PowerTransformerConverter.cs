namespace FTN.ESI.SIMES.CIM.CIMAdapter.Importer
{
	using FTN.Common;
    using System.Collections.Generic;

    /// <summary>
    /// PowerTransformerConverter has methods for populating
    /// ResourceDescription objects using PowerTransformerCIMProfile_Labs objects.
    /// </summary>
    public static class PowerTransformerConverter
	{

		#region Populate ResourceDescription
		public static void PopulateIdentifiedObjectProperties(FTN.IdentifiedObject cimIdentifiedObject, ResourceDescription rd)
		{
			if ((cimIdentifiedObject != null) && (rd != null))
			{
				if (cimIdentifiedObject.MRIDHasValue)
				{
					rd.AddProperty(new Property(ModelCode.IDOBJ_MRID, cimIdentifiedObject.MRID));
				}
				if (cimIdentifiedObject.NameHasValue)
				{
					rd.AddProperty(new Property(ModelCode.IDOBJ_NAME, cimIdentifiedObject.Name));
				}
				if (cimIdentifiedObject.AliasNameHasValue)
				{
					rd.AddProperty(new Property(ModelCode.IDOBJ_ALIASNAME, cimIdentifiedObject.AliasName));
				}
			}
		}

        public static void PopulatePowerSystemResourceProperties(FTN.PowerSystemResource cimPSR, ResourceDescription rd)
        {
            if ((cimPSR != null) && (rd != null))
            {
                PopulateIdentifiedObjectProperties(cimPSR, rd);
            }
        }

        public static void PopulateTerminalProperties(FTN.Terminal cimTerminal, ResourceDescription rd, ImportHelper importHelper, TransformAndLoadReport report)
        {
            if ((cimTerminal != null) && (rd != null))
            {
                PopulateIdentifiedObjectProperties(cimTerminal, rd);

                if (cimTerminal.ConnectivityNodeHasValue)
                {
                    long gid = importHelper.GetMappedGID(cimTerminal.ConnectivityNode.ID);

                    if (gid >= 0)
                    {
                        rd.AddProperty(new Property(ModelCode.TERMINAL_CONNODE, gid));
                    }
                    else
                    {
                        report?.Report.Append("WARNING: Terminal ")
                            .Append(cimTerminal.ID)
                            .Append(" references ConnectivityNode that is not mapped.")
                            .AppendLine();
                    }
                }

                if (cimTerminal.ConductingEquipmentHasValue)
                {
                    long gid = importHelper.GetMappedGID(cimTerminal.ConductingEquipment.ID);

                    if (gid >= 0)
                    {
                        rd.AddProperty(new Property(ModelCode.TERMINAL_CONDUCTINGEQUIPMENT, gid));
                    }
                    else
                    {
                        report?.Report.Append("WARNING: Terminal ")
                            .Append(cimTerminal.ID)
                            .Append(" references ConductingEquipment that is not mapped.")
                            .AppendLine();
                    }
                }
            }
        }

        public static void PopulateConnectivityNodeProperties(FTN.ConnectivityNode cimConnectivityNode, ResourceDescription rd, ImportHelper importHelper, TransformAndLoadReport report)
        {
            if ((cimConnectivityNode != null) && (rd != null))
            {
                PopulateIdentifiedObjectProperties(cimConnectivityNode, rd);

                if (cimConnectivityNode.DescriptionHasValue)
                {
                    rd.AddProperty(new Property(ModelCode.CONNODE_DESCRIPTION,
                        cimConnectivityNode.Description));
                }
            }
        }

        public static void PopulatePerLengthImpedanceProperties(FTN.PerLengthImpedance cimImpedance, ResourceDescription rd, ImportHelper importHelper, TransformAndLoadReport report)
        {
            if ((cimImpedance != null) && (rd != null))
            {
                PopulateIdentifiedObjectProperties(cimImpedance, rd);

            }
        }

        public static void PopulateConductorProperties(FTN.Conductor cimConductor, ResourceDescription rd, ImportHelper importHelper, TransformAndLoadReport report)
        {
            if ((cimConductor != null) && (rd != null))
            {
                PopulateConductingEquipmentProperties(cimConductor, rd, importHelper, report);

                if (cimConductor.LengthHasValue)
                {
                    rd.AddProperty(new Property(ModelCode.CONDUCTOR_LENGTH,
                        cimConductor.Length));
                }
            }
        }
        
        public static void PopulateSeriesCompensatorProperties(FTN.SeriesCompensator cimSeries,ResourceDescription rd,ImportHelper importHelper,TransformAndLoadReport report)
        {
            if ((cimSeries != null) && (rd != null))
            {
                PopulateConductingEquipmentProperties(cimSeries, rd, importHelper, report);

                if (cimSeries.RHasValue)
                    rd.AddProperty(new Property(ModelCode.SERIESCOMP_R, cimSeries.R));

                if (cimSeries.R0HasValue)
                    rd.AddProperty(new Property(ModelCode.SERIESCOMP_R0, cimSeries.R0));

                if (cimSeries.XHasValue)
                    rd.AddProperty(new Property(ModelCode.SERIESCOMP_X, cimSeries.X));

                if (cimSeries.X0HasValue)
                    rd.AddProperty(new Property(ModelCode.SERIESCOMP_X0, cimSeries.X0));
            }
        }

        public static void PopulateACLineSegmentProperties(FTN.ACLineSegment cimAC,ResourceDescription rd, ImportHelper importHelper, TransformAndLoadReport report)
        {
            if ((cimAC != null) && (rd != null))
            {
                PopulateConductorProperties(cimAC, rd, importHelper, report);

                if (cimAC.B0chHasValue)
                    rd.AddProperty(new Property(ModelCode.ACL_B0CH, cimAC.B0ch));

                if (cimAC.BchHasValue)
                    rd.AddProperty(new Property(ModelCode.ACL_BCH, cimAC.Bch));

                if (cimAC.G0chHasValue)
                    rd.AddProperty(new Property(ModelCode.ACL_G0CH, cimAC.G0ch));

                if (cimAC.GchHasValue)
                    rd.AddProperty(new Property(ModelCode.ACL_GCH, cimAC.Gch));

                if (cimAC.RHasValue)
                    rd.AddProperty(new Property(ModelCode.ACL_R, cimAC.R));

                if (cimAC.R0HasValue)
                    rd.AddProperty(new Property(ModelCode.ACL_R0, cimAC.R0));

                if (cimAC.XHasValue)
                    rd.AddProperty(new Property(ModelCode.ACL_X, cimAC.X));

                if (cimAC.X0HasValue)
                    rd.AddProperty(new Property(ModelCode.ACL_X0, cimAC.X0));

                if (cimAC.PerLengthImpedanceHasValue)
                {
                    long gid = importHelper.GetMappedGID(cimAC.PerLengthImpedance.ID);
                    if (gid >= 0)
                    {
                        rd.AddProperty(new Property(ModelCode.ACL_PLI, gid));
                    }
                    else
                    {
                        report?.Report.Append("WARNING: ACLineSegment ")
                             .Append(cimAC.ID)
                             .Append(" references PerLengthImpedance that is not in DMS. Skipping ACL_PLI.").AppendLine();
                    }
                }

            }
        }

        public static void PopulateDCLineSegmentProperties(FTN.DCLineSegment cimDC, ResourceDescription rd, ImportHelper importHelper, TransformAndLoadReport report)
        {
            if ((cimDC != null) && (rd != null))
            {
                PopulateConductorProperties(cimDC, rd, importHelper, report);
            }
        }

        public static void PopulateEquipmentProperties(FTN.Equipment cimEquipment, ResourceDescription rd, ImportHelper importHelper, TransformAndLoadReport report)
        {
            if ((cimEquipment != null) && (rd != null))
            {
                PopulatePowerSystemResourceProperties(cimEquipment, rd);
            }
        }

        public static void PopulatePerLengthSequenceImpedanceProperties(FTN.PerLengthSequenceImpedance cimSeq, ResourceDescription rd, ImportHelper importHelper, TransformAndLoadReport report)
        {
            if ((cimSeq != null) && (rd != null))
            {
                PopulatePerLengthImpedanceProperties(cimSeq, rd, importHelper, report);

                if (cimSeq.B0chHasValue)
                    rd.AddProperty(new Property(ModelCode.PLSI_B0CH, cimSeq.B0ch));

                if (cimSeq.BchHasValue)
                    rd.AddProperty(new Property(ModelCode.PLSI_BCH, cimSeq.Bch));

                if (cimSeq.G0chHasValue)
                    rd.AddProperty(new Property(ModelCode.PLSI_G0CH, cimSeq.G0ch));

                if (cimSeq.GchHasValue)
                    rd.AddProperty(new Property(ModelCode.PLSI_GCH, cimSeq.Gch));

                if (cimSeq.RHasValue)
                    rd.AddProperty(new Property(ModelCode.PLSI_R, cimSeq.R));

                if (cimSeq.R0HasValue)
                    rd.AddProperty(new Property(ModelCode.PLSI_R0, cimSeq.R0));

                if (cimSeq.XHasValue)
                    rd.AddProperty(new Property(ModelCode.PLSI_X, cimSeq.X));

                if (cimSeq.X0HasValue)
                    rd.AddProperty(new Property(ModelCode.PLSI_X0, cimSeq.X0));
            }
        }

        public static void PopulateConductingEquipmentProperties(FTN.ConductingEquipment cimConductingEquipment,ResourceDescription rd,ImportHelper importHelper, TransformAndLoadReport report)
        {
            if ((cimConductingEquipment != null) && (rd != null))
            {
                PopulateEquipmentProperties(cimConductingEquipment, rd, importHelper, report);

            }
        }


        #endregion Populate ResourceDescription

    }
}
