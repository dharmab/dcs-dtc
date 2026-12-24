using DTC.New.UI.Base.Systems;

namespace DTC.New.UI.Aircrafts.A10.Systems;

public partial class UploadPage : AircraftSystemPage
{
    public UploadPage(A10Page parent)
        : base(parent, nameof(parent.Configuration.Upload))
    {
        InitializeComponent();

        var upload = parent.Configuration.Upload!;

        chkWaypoints.Checked = upload.Waypoints;
        chkWaypoints.CheckedChanged += (s, e) =>
        {
            upload.Waypoints = chkWaypoints.Checked;
            this.SavePreset();
        };

        chkRadios.Checked = upload.Radios;
        chkRadios.CheckedChanged += (s, e) =>
        {
            upload.Radios = chkRadios.Checked;
            this.SavePreset();
        };

        chkMFDs.Checked = upload.MFDs;
        chkMFDs.CheckedChanged += (s, e) =>
        {
            upload.MFDs = chkMFDs.Checked;
            this.SavePreset();
        };

        chkWind.Checked = upload.Wind;
        chkWind.CheckedChanged += (s, e) =>
        {
            upload.Wind = chkWind.Checked;
            this.SavePreset();
        };

        chkCDU.Checked = upload.CDU;
        chkCDU.CheckedChanged += (s, e) =>
        {
            upload.CDU = chkCDU.Checked;
            this.SavePreset();
        };
    }

    public override string GetPageTitle()
    {
        return "Upload Settings";
    }
}
