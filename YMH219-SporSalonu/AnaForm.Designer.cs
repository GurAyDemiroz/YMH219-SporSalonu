namespace YMH219_SporSalonu;

partial class AnaForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        sagAlan = new DevExpress.XtraEditors.PanelControl();
        icerikPaneli = new DevExpress.XtraEditors.PanelControl();
        ustBaslik = new DevExpress.XtraEditors.HtmlContentControl();
        menu = new DevExpress.XtraEditors.HtmlContentControl();
        ((System.ComponentModel.ISupportInitialize)sagAlan).BeginInit();
        sagAlan.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)icerikPaneli).BeginInit();
        ((System.ComponentModel.ISupportInitialize)ustBaslik).BeginInit();
        ((System.ComponentModel.ISupportInitialize)menu).BeginInit();
        SuspendLayout();
        // 
        // sagAlan
        // 
        sagAlan.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        sagAlan.Controls.Add(icerikPaneli);
        sagAlan.Controls.Add(ustBaslik);
        sagAlan.Dock = DockStyle.Fill;
        sagAlan.Location = new Point(240, 0);
        sagAlan.Name = "sagAlan";
        sagAlan.Size = new Size(960, 760);
        sagAlan.TabIndex = 1;
        // 
        // icerikPaneli
        // 
        icerikPaneli.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        icerikPaneli.Dock = DockStyle.Fill;
        icerikPaneli.Location = new Point(0, 84);
        icerikPaneli.Name = "icerikPaneli";
        icerikPaneli.Size = new Size(960, 684);
        icerikPaneli.TabIndex = 1;
        // 
        // ustBaslik
        // 
        ustBaslik.Dock = DockStyle.Top;
        ustBaslik.Location = new Point(0, 0);
        ustBaslik.Name = "ustBaslik";
        ustBaslik.Size = new Size(960, 84);
        ustBaslik.TabIndex = 0;
        // 
        // menu
        // 
        menu.Dock = DockStyle.Left;
        menu.Location = new Point(0, 0);
        menu.Name = "menu";
        menu.Size = new Size(240, 760);
        menu.TabIndex = 0;
        // 
        // AnaForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1200, 760);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Spor Salonu Yönetim Sistemi";
        WindowState = FormWindowState.Maximized;
        Controls.Add(sagAlan);
        Controls.Add(menu);
        MinimumSize = new Size(1000, 640);
        ((System.ComponentModel.ISupportInitialize)sagAlan).EndInit();
        sagAlan.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)icerikPaneli).EndInit();
        ((System.ComponentModel.ISupportInitialize)ustBaslik).EndInit();
        ((System.ComponentModel.ISupportInitialize)menu).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.PanelControl sagAlan;
    private DevExpress.XtraEditors.PanelControl icerikPaneli;
    private DevExpress.XtraEditors.HtmlContentControl ustBaslik;
    private DevExpress.XtraEditors.HtmlContentControl menu;
}
