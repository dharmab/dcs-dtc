using DTC.New.Presets.V2.Aircrafts.A10.Systems;
using DTC.New.UI.Base.Systems;
using DTC.UI.Base.Controls;

namespace DTC.New.UI.Aircrafts.A10.Systems;

/// <summary>
/// Selects the pages on OSB 12 to 15 of each MFCD, and the page that each MFCD shows after the
/// upload. The columns are in the cockpit's order, with OSB 15 on the left.
/// </summary>
public class MFDPage : AircraftSystemPage
{
    private const int Spacing = 5;
    private const int LabelWidth = 60;
    private const int ColumnWidth = 85;
    private const int RowHeight = 24;

    public MFDPage(A10Page parent)
        : base(parent, nameof(parent.Configuration.MFD))
    {
        this.AutoScaleDimensions = new SizeF(96F, 96F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        this.BackColor = Color.PaleGoldenrod;
        this.Name = nameof(MFDPage);
        this.Size = new Size(636, 554);

        var top = Spacing;
        for (var osb = MFDConfiguration.LastOSB; osb >= MFDConfiguration.FirstOSB; osb--)
        {
            AddLabel($"OSB {osb}", ColumnLeft(osb), top, ColumnWidth);
        }
        AddLabel("Show", SelectedLeft, top, ColumnWidth);

        var mfd = parent.Configuration.MFD!;
        top += RowHeight + Spacing;
        AddRow("L MFCD", mfd.Left, top);
        top += RowHeight + Spacing;
        AddRow("R MFCD", mfd.Right, top);
    }

    private static int SelectedLeft => ColumnLeft(MFDConfiguration.FirstOSB - 1);

    private static int ColumnLeft(int osb)
    {
        var column = MFDConfiguration.LastOSB - osb;
        return Spacing + LabelWidth + Spacing + column * (ColumnWidth + Spacing);
    }

    private void AddLabel(string text, int left, int top, int width)
    {
        this.Controls.Add(DTCLabel.Make(text, left, top, width, RowHeight));
    }

    private void AddRow(string name, MFDConfiguration mfd, int top)
    {
        AddLabel(name, Spacing, top, LabelWidth);

        var pageDropDowns = new Dictionary<int, DTCDropDown>();
        var selectedDropDown = DTCDropDown.Make(SelectedLeft, top, ColumnWidth);
        // Setting SelectedItem raises the same event as a selection by the user.
        var refreshing = false;

        void Refresh()
        {
            refreshing = true;
            selectedDropDown.Items.Clear();
            foreach (var (osb, dropDown) in pageDropDowns)
            {
                var page = mfd.GetPage(osb);
                dropDown.SelectedItem = page;
                if (page != Page.BLANK)
                {
                    selectedDropDown.Items.Add(page);
                }
            }
            if (mfd.GetOSBToShow() is int selected)
            {
                selectedDropDown.SelectedItem = mfd.GetPage(selected);
            }
            selectedDropDown.Enabled = selectedDropDown.Items.Count > 0;
            refreshing = false;
        }

        for (var i = MFDConfiguration.LastOSB; i >= MFDConfiguration.FirstOSB; i--)
        {
            var osb = i;
            var dropDown = DTCDropDown.Make(ColumnLeft(osb), top, ColumnWidth);
            foreach (var page in Enum.GetValues<Page>())
            {
                dropDown.Items.Add(page);
            }
            dropDown.SelectedIndexChanged += (_, _) =>
            {
                if (!refreshing && dropDown.SelectedItem is Page page)
                {
                    mfd.SetOrSwapPage(osb, page);
                    Refresh();
                    this.SavePreset();
                }
            };
            pageDropDowns.Add(osb, dropDown);
            this.Controls.Add(dropDown);
        }

        selectedDropDown.SelectedIndexChanged += (_, _) =>
        {
            if (!refreshing && selectedDropDown.SelectedItem is Page page)
            {
                mfd.SelectedOSB = pageDropDowns.Keys.First(osb => mfd.GetPage(osb) == page);
                this.SavePreset();
            }
        };
        this.Controls.Add(selectedDropDown);

        Refresh();
    }

    public override string GetPageTitle()
    {
        return "MFDs";
    }
}
