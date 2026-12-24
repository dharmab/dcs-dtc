using DTC.New.Presets.V2.Aircrafts.A10.Systems;
using DTC.New.UI.Base.Systems;
using DTC.UI.Base.Controls;

namespace DTC.New.UI.Aircrafts.A10.Systems;

/// <summary>
/// Edits the wind and temperature at up to 7 altitudes, for the CDU's LASTE WIND pages.
/// </summary>
public class WindPage : AircraftSystemPage
{
    private const int Spacing = 5;
    private const int ColumnWidth = 130;
    private const int RowHeight = 25;
    private const int ModeHintHeight = 68;

    public WindPage(A10Page parent)
        : base(parent, nameof(parent.Configuration.Wind))
    {
        this.AutoScaleDimensions = new SizeF(96F, 96F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        this.BackColor = Color.PaleGoldenrod;
        this.Name = nameof(WindPage);
        this.Size = new Size(636, 554);

        var wind = parent.Configuration.Wind!;
        var levels = wind.Levels ??= new();
        while (levels.Count < WindSystem.MaxLevels)
        {
            levels.Add(new());
        }

        var top = Spacing;
        AddModeDropDown(wind, top);

        top += ModeHintHeight + Spacing;
        AddLabel("Alt MSL (ft)", 0, top);
        AddLabel("Wind From (° mag)", 1, top);
        AddLabel("Speed (kt)", 2, top);
        AddLabel("Temp (°C)", 3, top);

        for (var i = 0; i < WindSystem.MaxLevels; i++)
        {
            var level = levels[i];
            top += RowHeight + Spacing;
            AddAltitudeField(level, top);
            AddField(1, top, 0, WindLevel.MaxDirection, level.Direction, v => level.Direction = v);
            AddField(2, top, 0, WindLevel.MaxSpeed, level.Speed, v => level.Speed = v);
            AddField(
                3,
                top,
                -WindLevel.MaxTemperature,
                WindLevel.MaxTemperature,
                level.Temperature,
                v => level.Temperature = v
            );
        }

        top += RowHeight + 3 * Spacing;
        this.Controls.Add(
            DTCLabel.Make(
                "Rows without an altitude are skipped. Wind needs both a direction and a speed.\n"
                    + "The upload replaces all wind data in the CDU.",
                Spacing,
                top,
                570,
                40
            )
        );
    }

    private static int ColumnLeft(int column)
    {
        return Spacing + column * (ColumnWidth + Spacing);
    }

    private void AddLabel(string text, int column, int top)
    {
        this.Controls.Add(DTCLabel.Make(text, ColumnLeft(column), top, ColumnWidth, RowHeight));
    }

    private void AddModeDropDown(WindSystem wind, int top)
    {
        AddLabel("Model mode", 0, top);
        var dropDown = DTCDropDown.Make(ColumnLeft(1), top, ColumnWidth);
        foreach (var mode in Enum.GetValues<WindMode>())
        {
            dropDown.Items.Add(mode);
        }
        dropDown.SelectedItem = wind.Mode;
        dropDown.SelectedIndexChanged += (_, _) =>
        {
            if (dropDown.SelectedItem is WindMode mode)
            {
                wind.Mode = mode;
                this.SavePreset();
            }
        };
        this.Controls.Add(dropDown);
        this.Controls.Add(
            DTCLabel.Make(
                "None: ignore the data below\n"
                    + "Wind: correct aim for wind only\n"
                    + "Temp: correct aim for temperature only\n"
                    + "Both: correct aim for wind and temperature",
                ColumnLeft(2),
                top,
                300,
                ModeHintHeight
            )
        );
    }

    /// <summary>
    /// Adds the altitude field, which changes to the rounded altitude after an edit.
    /// </summary>
    private void AddAltitudeField(WindLevel level, int top)
    {
        DTCNumericTextBox? field = null;
        field = AddField(
            0,
            top,
            0,
            WindLevel.MaxAltitude,
            level.Altitude,
            v =>
            {
                level.Altitude = v is int feet ? WindLevel.RoundAltitude(feet) : null;
                field!.Value = level.Altitude;
            }
        );
    }

    private DTCNumericTextBox AddField(
        int column,
        int top,
        int minimum,
        int maximum,
        int? value,
        Action<int?> setValue
    )
    {
        var field = new DTCNumericTextBox
        {
            Unit = DTCNumericTextBox.UnitEnum.None,
            MinimumValue = minimum,
            MaximumValue = maximum,
            Location = new Point(ColumnLeft(column), top),
            Size = new Size(ColumnWidth, RowHeight),
            Value = value,
        };
        field.TextBoxChanged += _ =>
        {
            setValue((int?)field.Value);
            this.SavePreset();
        };
        this.Controls.Add(field);
        return field;
    }

    public override string GetPageTitle()
    {
        return "LASTE Wind";
    }
}
