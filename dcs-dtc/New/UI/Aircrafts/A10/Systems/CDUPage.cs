using DTC.New.Presets.V2.Aircrafts.A10.Systems;
using DTC.New.UI.Base.Systems;
using DTC.UI.Base.Controls;

namespace DTC.New.UI.Aircrafts.A10.Systems;

/// <summary>
/// Edits the display settings of the CDU.
/// </summary>
public class CDUPage : AircraftSystemPage
{
    private const int Spacing = 5;
    private const int ColumnWidth = 130;
    private const int RowHeight = 25;

    public CDUPage(A10Page parent)
        : base(parent, nameof(parent.Configuration.CDU))
    {
        this.AutoScaleDimensions = new SizeF(96F, 96F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        this.BackColor = Color.PaleGoldenrod;
        this.Name = nameof(CDUPage);
        this.Size = new Size(636, 554);

        var cdu = parent.Configuration.CDU!;

        this.Controls.Add(DTCLabel.Make("Speed", Spacing, Spacing, ColumnWidth, RowHeight));

        var dropDown = DTCDropDown.Make(2 * Spacing + ColumnWidth, Spacing, ColumnWidth);
        foreach (var speed in Enum.GetValues<CDUSpeed>())
        {
            dropDown.Items.Add(speed);
        }
        dropDown.SelectedItem = cdu.Speed;
        dropDown.SelectedIndexChanged += (_, _) =>
        {
            if (dropDown.SelectedItem is CDUSpeed speed)
            {
                cdu.Speed = speed;
                this.SavePreset();
            }
        };
        this.Controls.Add(dropDown);

        this.Controls.Add(
            DTCLabel.Make(
                "The current speed on the CDU's POSITION and STEER pages.",
                Spacing,
                RowHeight + 3 * Spacing,
                570,
                RowHeight
            )
        );
    }

    public override string GetPageTitle()
    {
        return "CDU";
    }
}
