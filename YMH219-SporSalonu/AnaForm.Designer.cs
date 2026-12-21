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
        icerikPaneli = new DevExpress.XtraEditors.PanelControl();
        ustBaslik = new DevExpress.XtraEditors.HtmlContentControl();
        menu = new DevExpress.XtraEditors.HtmlContentControl();
        ((System.ComponentModel.ISupportInitialize)icerikPaneli).BeginInit();
        ((System.ComponentModel.ISupportInitialize)ustBaslik).BeginInit();
        ((System.ComponentModel.ISupportInitialize)menu).BeginInit();
        SuspendLayout();
        // 
        // icerikPaneli
        // 
        icerikPaneli.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        icerikPaneli.Dock = DockStyle.Fill;
        icerikPaneli.Location = new Point(240, 76);
        icerikPaneli.Name = "icerikPaneli";
        icerikPaneli.Size = new Size(960, 684);
        icerikPaneli.TabIndex = 2;
        // 
        // ustBaslik
        // 
        ustBaslik.Dock = DockStyle.Top;
        ustBaslik.Location = new Point(240, 0);
        ustBaslik.Name = "ustBaslik";
        ustBaslik.Size = new Size(960, 84);
        ustBaslik.TabIndex = 1;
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
        Controls.Add(icerikPaneli);
        Controls.Add(ustBaslik);
        Controls.Add(menu);
        MinimumSize = new Size(1000, 640);
        ((System.ComponentModel.ISupportInitialize)icerikPaneli).EndInit();
        ((System.ComponentModel.ISupportInitialize)ustBaslik).EndInit();
        ((System.ComponentModel.ISupportInitialize)menu).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.PanelControl icerikPaneli;
    private DevExpress.XtraEditors.HtmlContentControl ustBaslik;
    private DevExpress.XtraEditors.HtmlContentControl menu;
}
