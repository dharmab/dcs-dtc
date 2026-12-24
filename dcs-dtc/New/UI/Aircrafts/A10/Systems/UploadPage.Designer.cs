
using DTC.UI.Base.Controls;

namespace DTC.New.UI.Aircrafts.A10.Systems
{
    partial class UploadPage
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            chkWaypoints = new CheckBox();
            chkRadios = new CheckBox();
            chkMFDs = new CheckBox();
            chkWind = new CheckBox();
            chkCDU = new CheckBox();
            toolTip1 = new ToolTip(components);
            SuspendLayout();
            // 
            // chkWaypoints
            // 
            chkWaypoints.Checked = true;
            chkWaypoints.CheckState = CheckState.Checked;
            chkWaypoints.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point);
            chkWaypoints.Location = new Point(15, 15);
            chkWaypoints.Margin = new Padding(4);
            chkWaypoints.Name = "chkWaypoints";
            chkWaypoints.Size = new Size(154, 25);
            chkWaypoints.TabIndex = 0;
            chkWaypoints.Text = "Waypoints";
            chkWaypoints.UseVisualStyleBackColor = true;
            // 
            // chkRadios
            // 
            chkRadios.Checked = true;
            chkRadios.CheckState = CheckState.Checked;
            chkRadios.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point);
            chkRadios.Location = new Point(15, 48);
            chkRadios.Margin = new Padding(4);
            chkRadios.Name = "chkRadios";
            chkRadios.Size = new Size(154, 25);
            chkRadios.TabIndex = 1;
            chkRadios.Text = "Radios";
            chkRadios.UseVisualStyleBackColor = true;
            // 
            // chkMFDs
            // 
            chkMFDs.Checked = true;
            chkMFDs.CheckState = CheckState.Checked;
            chkMFDs.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point);
            chkMFDs.Location = new Point(15, 81);
            chkMFDs.Margin = new Padding(4);
            chkMFDs.Name = "chkMFDs";
            chkMFDs.Size = new Size(154, 25);
            chkMFDs.TabIndex = 2;
            chkMFDs.Text = "MFDs";
            chkMFDs.UseVisualStyleBackColor = true;
            // 
            // chkWind
            // 
            chkWind.Checked = true;
            chkWind.CheckState = CheckState.Checked;
            chkWind.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point);
            chkWind.Location = new Point(15, 114);
            chkWind.Margin = new Padding(4);
            chkWind.Name = "chkWind";
            chkWind.Size = new Size(154, 25);
            chkWind.TabIndex = 3;
            chkWind.Text = "LASTE Wind";
            chkWind.UseVisualStyleBackColor = true;
            // 
            // chkCDU
            // 
            chkCDU.Checked = true;
            chkCDU.CheckState = CheckState.Checked;
            chkCDU.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point);
            chkCDU.Location = new Point(15, 147);
            chkCDU.Margin = new Padding(4);
            chkCDU.Name = "chkCDU";
            chkCDU.Size = new Size(154, 25);
            chkCDU.TabIndex = 4;
            chkCDU.Text = "CDU";
            chkCDU.UseVisualStyleBackColor = true;
            // 
            // toolTip1
            // 
            toolTip1.AutomaticDelay = 100;
            toolTip1.AutoPopDelay = 10000;
            toolTip1.InitialDelay = 100;
            toolTip1.IsBalloon = true;
            toolTip1.ReshowDelay = 20;
            // 
            // UploadPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.PaleGoldenrod;
            Controls.Add(chkWaypoints);
            Controls.Add(chkRadios);
            Controls.Add(chkMFDs);
            Controls.Add(chkWind);
            Controls.Add(chkCDU);
            Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "UploadPage";
            Size = new Size(636, 554);
            ResumeLayout(false);
        }

        #endregion
        private CheckBox chkWaypoints;
        private CheckBox chkRadios;
        private CheckBox chkMFDs;
        private CheckBox chkWind;
        private CheckBox chkCDU;
        private ToolTip toolTip1;
    }
}
