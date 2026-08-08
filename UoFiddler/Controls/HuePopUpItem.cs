/***************************************************************************
 *
 * $Author: Turley
 * 
 * "THE BEER-WARE LICENSE"
 * As long as you retain this notice you can do whatever you want with 
 * this stuff. If we meet some day, and you think this stuff is worth it,
 * you can buy me a beer in return.
 *
 ***************************************************************************/

using System;
using System.Windows.Forms;

namespace FiddlerControls {
  internal class HuePopUpItem : Form {
    public HuePopUpItem(ItemShowAlternative itemShowAlternative, int defHue) {
      InitializeComponent();
      Icon = Options.GetFiddlerIcon();
      ItemShowAlternative = itemShowAlternative;
      DefHue = defHue;
      if (defHue >= 0)
        control.Selected = defHue;
    }

    public ItemShowAlternative ItemShowAlternative { get; set; }
    public int DefHue { get; set; }

    private void Click_OK(object sender, EventArgs e) {
      int Selected = control.Selected;
      ItemShowAlternative.defHue = Selected;
      Close();
    }

    private void OnClick_Clear(object sender, EventArgs e) {
      ItemShowAlternative.defHue = -1;
      Close();
    }
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }
    private void InitializeComponent() {
      toolStrip1 = new ToolStrip();
      toolStripButton1 = new ToolStripButton();
      toolStripButton2 = new ToolStripButton();
      control = new Hues();
      toolStrip1.SuspendLayout();
      SuspendLayout();
      // 
      // toolStrip1
      // 
      toolStrip1.Dock = System.Windows.Forms.DockStyle.Bottom;
      toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton1,
            this.toolStripButton2});
      toolStrip1.Location = new System.Drawing.Point(0, 265);
      toolStrip1.Name = "toolStrip1";
      toolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
      toolStrip1.Size = new System.Drawing.Size(520, 25);
      toolStrip1.TabIndex = 0;
      toolStrip1.Text = "toolStrip1";
      // 
      // toolStripButton1
      // 
      toolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Text;
      toolStripButton1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
      toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripButton1.Name = "toolStripButton1";
      toolStripButton1.Size = new System.Drawing.Size(26, 22);
      toolStripButton1.Text = "OK";
      toolStripButton1.Click += Click_OK;
      // 
      // toolStripButton2
      // 
      toolStripButton2.DisplayStyle = ToolStripItemDisplayStyle.Text;
      toolStripButton2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
      toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripButton2.Name = "toolStripButton2";
      toolStripButton2.Size = new System.Drawing.Size(40, 22);
      toolStripButton2.Text = "Clear";
      toolStripButton2.Click += OnClick_Clear;
      // 
      // control
      // 
      control.Dock = DockStyle.Fill;
      control.ForeColor = System.Drawing.SystemColors.ControlText;
      control.Location = new System.Drawing.Point(0, 0);
      control.Name = "control";
      control.Padding = new Padding(1);
      control.Selected = 0;
      control.Size = new System.Drawing.Size(520, 265);
      control.TabIndex = 1;
      // 
      // HuePopUpItem
      // 
      AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      ClientSize = new System.Drawing.Size(520, 290);
      Controls.Add(control);
      Controls.Add(toolStrip1);
      FormBorderStyle = FormBorderStyle.SizableToolWindow;
      Name = "HuePopUpItem";
      Text = "Hue Picker";
      toolStrip1.ResumeLayout(false);
      toolStrip1.PerformLayout();
      ResumeLayout(false);
      PerformLayout();

    }

    private ToolStrip toolStrip1;
    private ToolStripButton toolStripButton1;
    private Hues control;
    private ToolStripButton toolStripButton2;
  }
}