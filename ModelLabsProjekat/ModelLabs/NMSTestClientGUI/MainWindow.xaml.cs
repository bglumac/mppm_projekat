using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using FTN.Common;

namespace NMSTestClientGUI
{
    public partial class MainWindow : Window
    {
        private TestGdaGUI gda;
        private ModelResourcesDesc desc;

        private List<long> currentGids = new List<long>();

        public MainWindow()
        {
            InitializeComponent();

            gda = new TestGdaGUI();
            desc = new ModelResourcesDesc();

            LoadTypes();
        }

        private void LoadTypes()
        {
            cmbType.Items.Add(DMSType.CONNODE);
            cmbType.Items.Add(DMSType.PLSI);
            cmbType.Items.Add(DMSType.SERIESCOMP);
            cmbType.Items.Add(DMSType.ACL);
            cmbType.Items.Add(DMSType.DCL);
            cmbType.Items.Add(DMSType.TERMINAL);

            cmbType.SelectedIndex = 0;
        }

        // EXTENT
        private void BtnLoad_Click(object sender, RoutedEventArgs e)
        {
            lstEntities.Items.Clear();
            pnlDetails.Children.Clear();

            DMSType type = (DMSType)cmbType.SelectedItem;

            ModelCode mc = desc.GetModelCodeFromType(type);
            List<ModelCode> props = desc.GetAllPropertyIds(type);

            currentGids = gda.GetExtentValues(mc, props);

            foreach (long gid in currentGids)
            {
                lstEntities.Items.Add($"0x{gid:X16}");
            }
        }

        // GET VALUES
        private void LstEntities_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            pnlDetails.Children.Clear();

            if (lstEntities.SelectedIndex < 0)
                return;

            long gid = currentGids[lstEntities.SelectedIndex];

            DMSType type = (DMSType)ModelCodeHelper.ExtractTypeFromGlobalId(gid);
            List<ModelCode> props = desc.GetAllPropertyIds(type);

            ResourceDescription rd = gda.GetValues(gid, props);

            AddRow("GID", $"0x{rd.Id:X16}");
            AddRow("Type", type.ToString());

            foreach (var p in rd.Properties)
            {
                AddRow(p.Id.ToString(), GetValueAsString(p));
            }
        }

        // RELATED
        private void BtnRelated_Click(object sender, RoutedEventArgs e)
        {
            lstRelated.Items.Clear();

            if (lstEntities.SelectedIndex < 0)
                return;

            long gid = currentGids[lstEntities.SelectedIndex];

            var referenceProps = desc
                .GetAllPropertyIdsForEntityId(gid)
                .Where(p => ((long)p & 0xF) == 0x9)
                .ToList();

            if (referenceProps.Count == 0)
            {
                lstRelated.Items.Add("Nema referenci.");
                return;
            }

            foreach (var refProp in referenceProps)
            {
                Association assoc = new Association()
                {
                    PropertyId = refProp,
                    Type = 0,
                    Inverse = false
                };

                var related = gda.GetRelatedValues(gid, assoc, new List<ModelCode>());

                foreach (var r in related)
                {
                    lstRelated.Items.Add(
                        $"{refProp} -> 0x{r:X16}");
                }
            }
        }

        // UI HELPERS
        private void AddRow(string name, string value)
        {
            StackPanel row = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 2, 0, 2)
            };

            row.Children.Add(new TextBlock
            {
                Text = name + ": ",
                FontWeight = FontWeights.Bold,
                Width = 250
            });

            row.Children.Add(new TextBlock
            {
                Text = value
            });

            pnlDetails.Children.Add(row);
        }

        private string GetValueAsString(Property p)
        {
            try
            {
                switch (p.Type)
                {
                    case PropertyType.Bool: return p.AsBool().ToString();
                    case PropertyType.Float: return p.AsFloat().ToString();
                    case PropertyType.Int32: return p.AsInt().ToString();
                    case PropertyType.Int64: return p.AsLong().ToString();
                    case PropertyType.String: return p.AsString();
                    case PropertyType.Reference: return $"0x{p.AsReference():X16}";
                    case PropertyType.ReferenceVector:
                        return string.Join(", ",
                            p.AsReferences().Select(x => $"0x{x:X16}"));
                    case PropertyType.Enum:
                        return p.AsEnum().ToString();
                    default:
                        return "";
                }
            }
            catch
            {
                return "N/A";
            }
        }
    }
}