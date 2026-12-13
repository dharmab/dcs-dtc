using System.Net.Sockets;
using DTC.New.Presets.V2.Base;
using DTC.New.UI.Base.Systems;
using DTC.UI.Base.Controls;
using DTC.Utilities;
using DTC.Utilities.Network;

namespace DTC.New.UI.Base.Pages;

public partial class AircraftPage : Page
{
    protected readonly Aircraft aircraft;
    protected readonly Preset preset;
    private CockpitUploadHelper uploadHelper;

    public override string PageTitle
    {
        get { return preset.Name; }
    }

    public Configuration Configuration
    {
        get { return preset.Configuration; }
    }

    public Aircraft Aircraft
    {
        get { return aircraft; }
    }

    public AppServices Services { get; }

    public AircraftPage(Aircraft aircraft, Preset preset, AppServices services)
    {
        InitializeComponent();
        this.aircraft = aircraft;
        this.preset = preset;
        this.Services = services;

        RefreshPages();

        services.WaypointCapture.DataReceived += DataReceiver2_DataReceived;
        services.WaypointCapture.KneeboardNotesReceived += WaypointCapture_KneeboardNotesReceived;
        services.WaypointCapture.Start();

        uploadHelper = new CockpitUploadHelper(services.CockpitInfo, UploadToJet);
    }

    /// <summary>
    /// The receiver calls this on a socket thread. Saving the preset and updating the page
    /// must run on the UI thread, which also reads and edits the configuration.
    /// </summary>
    private void WaypointCapture_KneeboardNotesReceived(string presetName, string notes)
    {
        Invoke(() => KneeboardNotesReceived(presetName, notes));
    }

    protected virtual void KneeboardNotesReceived(string presetName, string notes)
    {
        System.Diagnostics.Debug.WriteLine(notes);
        if (this.preset.Name == presetName)
        {
            this.Configuration.KneeboardNotes = notes;
            this.SavePreset();
            var p = GetPageOfType<KneeboardPage>();
            p?.UpdateFields();
        }
    }

    public virtual void ShowKneeboard()
    {
        var p = GetPageOfType<KneeboardPage>();
        if (p == null)
        {
            p = new KneeboardPage(this);
            p.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(p);
        }
        SetPage(p);
        p.UpdateFields();
    }

    public virtual string GetKneeboardInfoText()
    {
        return "";
    }

    protected virtual string GetKneeboardNotesText()
    {
        return this.Configuration.KneeboardNotes ?? "";
    }

    private void DataReceiver2_DataReceived(WaypointCaptureData obj)
    {
        this.Invoke(new Action<WaypointCaptureData>(WaypointCaptureReceived), new[] { obj });
    }

    protected virtual void WaypointCaptureReceived(WaypointCaptureData data) { }

    /// <summary>
    /// Returns the pages of the aircraft. Implementations first create each system that the
    /// configuration is missing, which a preset converted from a partial V1 file can be.
    /// The pages then read the systems with the null-forgiving operator.
    /// </summary>
    protected virtual AircraftSystemPage[] GetPages(IConfiguration configuration)
    {
        throw new NotImplementedException();
    }

    private void SetPage(AircraftSystemPage page)
    {
        HideAllPages();
        page.Visible = true;
        page.Shown();
        page.Focus();
    }

    private void HideAllPages()
    {
        foreach (AircraftSystemPage ctl in pnlMain.Controls)
        {
            ctl.Visible = false;
        }
    }

    public void ToggleEnabled()
    {
        pnlLeft.Enabled = !pnlLeft.Enabled;
    }

    public void SavePreset()
    {
        aircraft.PersistPreset(preset);
    }

    public T? GetPageOfType<T>()
        where T : AircraftSystemPage
    {
        foreach (AircraftSystemPage ctl in pnlMain.Controls)
        {
            if (ctl is T page)
                return page;
        }
        return null;
    }

    /// <summary>
    /// Returns the page of type <typeparamref name="T"/>. Use it for pages that
    /// <see cref="GetPages"/> always returns.
    /// </summary>
    public T GetRequiredPageOfType<T>()
        where T : AircraftSystemPage
    {
        return GetPageOfType<T>()
            ?? throw new InvalidOperationException($"There is no {typeof(T).Name} page.");
    }

    public AircraftSystemPage? GetPageOfTitle(string title)
    {
        foreach (AircraftSystemPage ctl in pnlMain.Controls)
        {
            if (ctl.GetPageTitle() == title)
                return ctl;
        }
        return null;
    }

    /// <summary>
    /// Returns the page titled <paramref name="title"/>. Use it for pages that
    /// <see cref="GetPages"/> always returns.
    /// </summary>
    public AircraftSystemPage GetRequiredPageOfTitle(string title)
    {
        return GetPageOfTitle(title)
            ?? throw new InvalidOperationException($"There is no {title} page.");
    }

    internal void RefreshPages()
    {
        var pages = GetPages(preset.Configuration);

        var lst = new List<AircraftSystemPage>(pages);
        lst.Reverse();

        pnlMain.Controls.Clear();
        pnlLeft.Controls.Clear();

        var tabIndex = lst.Count - 1;

        foreach (var page in lst)
        {
            if (page.IsDivider())
            {
                var lbl = new DTCDividerLine();
                lbl.Dock = DockStyle.Top;
                pnlLeft.Controls.Add(lbl);
                continue;
            }

            page.Visible = false;

            var pageBtn = new AircraftSystemButton(page);
            pageBtn.Dock = DockStyle.Top;
            pageBtn.TabIndex = tabIndex--;
            pageBtn.BringToFront();
            pageBtn.Click += (object? sender, EventArgs e) =>
            {
                SetPage(page);
                foreach (var ctl in pnlLeft.Controls)
                {
                    if (!(ctl is AircraftSystemButton))
                        continue;
                    ((AircraftSystemButton)ctl).ResetAppearance();
                }
            };

            page.Dock = DockStyle.Fill;
            page.Visible = false;
            pnlMain.Controls.Add(page);
            pnlLeft.Controls.Add(pageBtn);
        }
    }

    protected void ShowControlAsPage(Control control)
    {
        HideAllPages();
        control.Dock = DockStyle.Fill;
        pnlMain.Controls.Add(control);
    }

    public virtual void UploadToJet(bool pilot, bool cpg)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Runs an upload, and shows an error if DCS is not listening.
    /// </summary>
    protected static void RunUpload(Action upload)
    {
        try
        {
            upload();
        }
        catch (SocketException)
        {
            DTCMessageBox.ShowError(
                "Error connecting to DCS. Make sure DTC is installed correctly, DCS is running and you are in the cockpit."
            );
        }
    }

    internal virtual bool AllowCopyFromClipboard(
        Configuration cfg,
        List<ConfigurationSystem> systems
    )
    {
        return false;
    }

    internal virtual Configuration? ConvertConfigFromClipboard(
        Configuration cfg,
        List<ConfigurationSystem> systems
    )
    {
        return cfg;
    }
}
