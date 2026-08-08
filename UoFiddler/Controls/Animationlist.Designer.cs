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
using WinControls;

namespace FiddlerControls {
  partial class Animationlist {
    /// <summary> 
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary> 
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }


    #region Component Designer generated code
    private void InitInfoTab() {
      Label lbl;
      var tt = new ToolTip();
      tt.ShowAlways = true;
      tt.AutoPopDelay = 5000;
      tt.InitialDelay = 300;
      tt.ReshowDelay = 500;

      this.infoTab = new System.Windows.Forms.TabPage();
      this.infoTab.Controls.Add(this.framesListView);
      this.infoTab.Location = new System.Drawing.Point(4, 22);
      this.infoTab.Name = "tabPage3";
      this.infoTab.Padding = new System.Windows.Forms.Padding(3);
      this.infoTab.Size = new System.Drawing.Size(404, 276);
      this.infoTab.TabIndex = 2;
      this.infoTab.Text = "Info";
      this.infoTab.UseVisualStyleBackColor = true;

      int x = 10;
      int y = 10;
      //-- body def--
      ClrBodyButton = new System.Windows.Forms.Button();
      ClrBodyButton.Size = new System.Drawing.Size(75, 25);
      ClrBodyButton.Location = new System.Drawing.Point(x, y); x += 85;
      ClrBodyButton.Name = "button2";
      ClrBodyButton.TabIndex = 5;
      ClrBodyButton.Text = "Clr";
      ClrBodyButton.UseVisualStyleBackColor = true;
      ClrBodyButton.Click += OnClrBody;
      tt.SetToolTip(ClrBodyButton, "remove body.def content");

      infoTab.Controls.Add(ClrBodyButton);
      lbl = new Label();
      lbl.Size = new System.Drawing.Size(40, 25);
      lbl.Location = new System.Drawing.Point(x, y); x += 50;
      lbl.Text = "Body";
      infoTab.Controls.Add(lbl);

      BodyRef = new TextBox();
      BodyRef.Size = new System.Drawing.Size(150, 25);
      BodyRef.Location = new System.Drawing.Point(x, y); x += 160;
      BodyRef.Name = "textBoxMeanFrom";
      BodyRef.TabIndex = 13;
      BodyRef.TextChanged += OnBodyRefChanged;
      infoTab.Controls.Add(BodyRef);
      tt.SetToolTip(BodyRef, "body.def, alias to ...");

      lbl = new Label();
      lbl.Size = new System.Drawing.Size(60, 25);
      lbl.Location = new System.Drawing.Point(x, y); x += 70;
      lbl.Text = "Hue";
      infoTab.Controls.Add(lbl);

      BodyHue = new TextBox();
      BodyHue.Size = new System.Drawing.Size(60, 25);
      BodyHue.Location = new System.Drawing.Point(x, y); x += 70;
      BodyHue.Name = "textBoxMeanFrom";
      BodyHue.TabIndex = 13;
      BodyHue.TextChanged += OnBodyHueChanged;
      infoTab.Controls.Add(BodyHue);
      tt.SetToolTip(BodyHue, "body.def, hue for alias");
      //--bodyconv def---
      x = 10;
      y += 40;

      ClrBodyConvButton = new System.Windows.Forms.Button();
      ClrBodyConvButton.Size = new System.Drawing.Size(75, 25);
      ClrBodyConvButton.Location = new System.Drawing.Point(x, y + 30); x += 85;
      ClrBodyConvButton.Name = "button2";
      ClrBodyConvButton.TabIndex = 5;
      ClrBodyConvButton.Text = "Clr ";
      ClrBodyConvButton.UseVisualStyleBackColor = true;
      ClrBodyConvButton.Click += OnClrBodyConv;
      infoTab.Controls.Add(ClrBodyConvButton);
      tt.SetToolTip(ClrBodyConvButton, "remove bodyconv.def content");

      lbl = new Label();
      lbl.Size = new System.Drawing.Size(60, 25);
      lbl.Location = new System.Drawing.Point(x, y);
      lbl.Text = "Anim2";
      infoTab.Controls.Add(lbl);

      BodyConvIdx2 = new TextBox();
      BodyConvIdx2.Size = new System.Drawing.Size(60, 25);
      BodyConvIdx2.Location = new System.Drawing.Point(x, y + 30); x += 70;
      BodyConvIdx2.Name = "textBoxMeanFrom";
      BodyConvIdx2.TabIndex = 13;
      BodyConvIdx2.TextChanged += OnBodyConvIDx2Changed;
      infoTab.Controls.Add(BodyConvIdx2);
      tt.SetToolTip(BodyConvIdx2, "Bodyconv.def, use anim2 for this anim");

      lbl = new Label();
      lbl.Size = new System.Drawing.Size(60, 25);
      lbl.Location = new System.Drawing.Point(x, y);
      lbl.Text = "Anim3";
      infoTab.Controls.Add(lbl);

      BodyConvIdx3 = new TextBox();
      BodyConvIdx3.Size = new System.Drawing.Size(60, 25);
      BodyConvIdx3.Location = new System.Drawing.Point(x, y + 30); x += 70;
      BodyConvIdx3.Name = "textBoxMeanFrom";
      BodyConvIdx3.TabIndex = 13;
      BodyConvIdx3.TextChanged += OnBodyConvIDx3Changed;
      infoTab.Controls.Add(BodyConvIdx3);
      tt.SetToolTip(BodyConvIdx3, "Bodyconv.def, use anim3 for this anim");

      lbl = new Label();
      lbl.Size = new System.Drawing.Size(60, 25);
      lbl.Location = new System.Drawing.Point(x, y);
      lbl.Text = "Anim4";
      infoTab.Controls.Add(lbl);

      BodyConvIdx4 = new TextBox();
      BodyConvIdx4.Size = new System.Drawing.Size(60, 25);
      BodyConvIdx4.Location = new System.Drawing.Point(x, y + 30); x += 70;
      BodyConvIdx4.Name = "textBoxMeanFrom";
      BodyConvIdx4.TabIndex = 13;
      BodyConvIdx4.TextChanged += OnBodyConvIDx4Changed;
      infoTab.Controls.Add(BodyConvIdx4);
      tt.SetToolTip(BodyConvIdx4, "Bodyconv.def, use anim4 for this anim");

      lbl = new Label();
      lbl.Size = new System.Drawing.Size(60, 25);
      lbl.Location = new System.Drawing.Point(x, y);
      lbl.Text = "Anim5";
      infoTab.Controls.Add(lbl);

      BodyConvIdx5 = new TextBox();
      BodyConvIdx5.Size = new System.Drawing.Size(60, 25);
      BodyConvIdx5.Location = new System.Drawing.Point(x, y + 30); x += 70;
      BodyConvIdx5.Name = "textBoxMeanFrom";
      BodyConvIdx5.TabIndex = 13;
      BodyConvIdx5.TextChanged += OnBodyConvIDx5Changed;
      infoTab.Controls.Add(BodyConvIdx5);
      tt.SetToolTip(BodyConvIdx5, "Bodyconv.def, use anim5 for this anim");


      lbl = new Label();
      lbl.Size = new System.Drawing.Size(60, 25);
      lbl.Location = new System.Drawing.Point(x, y);
      lbl.Text = "Anim6";
      infoTab.Controls.Add(lbl);

      BodyConvIdx6 = new TextBox();
      BodyConvIdx6.Size = new System.Drawing.Size(60, 25);
      BodyConvIdx6.Location = new System.Drawing.Point(x, y + 30); x += 70;
      BodyConvIdx6.Name = "textBoxMeanFrom";
      BodyConvIdx6.TabIndex = 13;
      BodyConvIdx6.TextChanged += OnBodyConvIDx6Changed;
      infoTab.Controls.Add(BodyConvIdx6);
      tt.SetToolTip(BodyConvIdx6, "Bodyconv.def, use anim6 for this anim");


      lbl = new Label();
      lbl.Size = new System.Drawing.Size(60, 25);
      lbl.Location = new System.Drawing.Point(x, y);
      lbl.Text = "Cmnt";
      infoTab.Controls.Add(lbl);

      BodyConvCmnt = new TextBox();
      BodyConvCmnt.Size = new System.Drawing.Size(150, 25);
      BodyConvCmnt.Location = new System.Drawing.Point(x, y + 30); x += 160;
      BodyConvCmnt.Name = "textBoxMeanFrom";
      BodyConvCmnt.TabIndex = 13;
      BodyConvCmnt.TextChanged += OnBodyConvCmntChanged;
      infoTab.Controls.Add(BodyConvCmnt);
      tt.SetToolTip(BodyConvCmnt, "Bodyconv.def, comment");

      //-- mobtypes --
      x = 10;
      y += 80;

      lbl = new Label();
      lbl.Size = new System.Drawing.Size(60, 25);
      lbl.Location = new System.Drawing.Point(x, y); x += 70;
      lbl.Text = "Type";
      infoTab.Controls.Add(lbl);

      MobTypeType = new ComboBox();
      MobTypeType.Size = new System.Drawing.Size(80, 25);
      MobTypeType.Location = new System.Drawing.Point(x, y); x += 90;
      foreach (var t in Enum.GetValues(typeof(Ultima.MobTypes.MobType))) {
        MobTypeType.Items.Add(t.ToString());
      }
      MobTypeType.TextChanged += MobTypeTypeChanged;
      infoTab.Controls.Add(MobTypeType);
      tt.SetToolTip(MobTypeType, "mobtype.def action set");

      x = 10;
      y += 30;

      lbl = new Label();
      lbl.Size = new System.Drawing.Size(60, 25);
      lbl.Location = new System.Drawing.Point(x, y); x += 70;
      lbl.Text = "Flags";
      infoTab.Controls.Add(lbl);

      MobTypeFlagChk = new CheckBox[32];
      for (int i = 0; i < 32; i++) {
        MobTypeFlagChk[i] = new CheckBox();
        MobTypeFlagChk[i].Size = new System.Drawing.Size(15, 25);
        MobTypeFlagChk[i].Location = new System.Drawing.Point(x, y); x += 15;
        MobTypeFlagChk[i].CheckedChanged += MobTypeFlagChanged;
        infoTab.Controls.Add(MobTypeFlagChk[i]);
        Ultima.MobTypes.MobTypeFlags flg = (Ultima.MobTypes.MobTypeFlags)(1 << i);
        tt.SetToolTip(MobTypeFlagChk[i], flg.ToString());
      }

      x = 80;
      y += 30;
      MobTypeFlagTxt = new Label();
      MobTypeFlagTxt.Size = new System.Drawing.Size(800, 25);
      MobTypeFlagTxt.Location = new System.Drawing.Point(x, y); x += 810;
      MobTypeFlagTxt.Name = "textBoxMeanFrom";
      MobTypeFlagTxt.TabIndex = 13;
      infoTab.Controls.Add(MobTypeFlagTxt);

      x = 10;
      y += 30;
      lbl = new Label();
      lbl.Size = new System.Drawing.Size(60, 25);
      lbl.Location = new System.Drawing.Point(x, y); x += 70;
      lbl.Text = "Cmnt";
      infoTab.Controls.Add(lbl);

      MobTypeCmnt = new TextBox();
      MobTypeCmnt.Size = new System.Drawing.Size(150, 25);
      MobTypeCmnt.Location = new System.Drawing.Point(x, y); x += 160;
      MobTypeCmnt.Name = "textBoxMeanFrom";
      MobTypeCmnt.TabIndex = 13;
      MobTypeCmnt.TextChanged += OnMobTypeCmntChanged;
      infoTab.Controls.Add(MobTypeCmnt);
      tt.SetToolTip(MobTypeCmnt, "mobtype.def comment");

      x = 10;
      y += 40;
      lbl = new Label();
      lbl.Size = new System.Drawing.Size(60, 25);
      lbl.Location = new System.Drawing.Point(x, y); x += 70;
      lbl.Text = "Xtra";
      infoTab.Controls.Add(lbl);

      MobTypeXtra = new TextBox();
      MobTypeXtra.Size = new System.Drawing.Size(150, 25);
      MobTypeXtra.Location = new System.Drawing.Point(x, y); x += 160;
      MobTypeXtra.Name = "textBoxMeanFrom";
      MobTypeXtra.TabIndex = 13;
      MobTypeXtra.TextChanged += OnMobTypeXtraChanged;
      infoTab.Controls.Add(MobTypeXtra);
      tt.SetToolTip(MobTypeXtra, "mobtype.def xtra field");
      //--- file ---
      x = 10;
      y += 80;

      lbl = new Label();
      lbl.Size = new System.Drawing.Size(60, 25);
      lbl.Location = new System.Drawing.Point(x, y); x += 70;
      lbl.Text = "File";
      infoTab.Controls.Add(lbl);

      FileTypeCB = new ComboBox();
      FileTypeCB.Size = new System.Drawing.Size(80, 25);
      FileTypeCB.Location = new System.Drawing.Point(x, y); x += 90;
      foreach (var t in Enum.GetValues(typeof(Ultima.AnimInfo.Storage))) {
        FileTypeCB.Items.Add(t.ToString());
      }
      FileTypeCB.TextChanged += FileTypeChanged;
      infoTab.Controls.Add(FileTypeCB);
      tt.SetToolTip(FileTypeCB, "File where this is stored");

      //--- WARNING TEXT ---

      x = 10;
      y += 30;
      infoLbl1 = GenInfo(x, y);
      infoTab.Controls.Add(infoLbl1);

      x = 10;
      y += 30;
      infoLbl2 = GenInfo(x, y);
      infoTab.Controls.Add(infoLbl2);
      x = 10;
      y += 30;
      infoLbl3 = GenInfo(x, y);
      infoTab.Controls.Add(infoLbl3);


      //-- animation sequence --
      //(or is that another tab? 

    }

    private TextBox GenInfo(int x, int y) {
      var bb = new TextBox();
      bb.Size = new System.Drawing.Size(500, 25);
      bb.ForeColor = System.Drawing.Color.Red;
      bb.Location = new System.Drawing.Point(x, y);
      bb.ReadOnly = true;
      bb.WordWrap = true;
      bb.TabStop = false;
      return bb;
    }
















    /// <summary> 
    /// Required method for Designer support - do not modify 
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent() {
      InitInfoTab();
      this.components = new System.ComponentModel.Container();
      this.splitContainer1 = new System.Windows.Forms.SplitContainer();
      this.TreeViewMobs = new System.Windows.Forms.TreeView();
      this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
      this.removeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.FacingBar = new System.Windows.Forms.TrackBar();
      this.tabRight = new System.Windows.Forms.TabControl();
      this.tabLeft = new System.Windows.Forms.TabControl();
      this.animationTab = new System.Windows.Forms.TabPage();
      this.MainPictureBox = new System.Windows.Forms.PictureBox();
      this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
      this.extractImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.asTiffToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.extractAnimationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.asTiffToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
      this.showBoxToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.showRiderToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.zoomToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.slowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();

      this.thumbTab = new System.Windows.Forms.TabPage();
      this.treeTab = new System.Windows.Forms.TabPage();

      // this.thumbs = new System.Windows.Forms.ListView();
      thumbs = new Thumbs<TreeNode>();
      this.framesTab = new System.Windows.Forms.TabPage();
      this.framesListView = new Thumbs<int>();
      this.framesCtxMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
      this.exportFrameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.asTiffToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
      this.statusStrip1 = new System.Windows.Forms.StatusStrip();
      this.SettingsButton = new System.Windows.Forms.ToolStripDropDownButton();
      this.sortAlphaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.hueToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.animateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
      this.tryToFindNewGraphicsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.animationEditToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.animationEdit2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      SaveMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.GraphicLabel = new System.Windows.Forms.ToolStripStatusLabel();
      this.BaseGraphicLabel = new System.Windows.Forms.ToolStripStatusLabel();
      this.HueLabel = new System.Windows.Forms.ToolStripStatusLabel();



      //x this.splitContainer1.Panel1.SuspendLayout();
      //x this.splitContainer1.Panel2.SuspendLayout();
      //x this.splitContainer1.SuspendLayout();
      //x this.contextMenuStrip2.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.FacingBar)).BeginInit();
      //x this.tabControl1.SuspendLayout();
      //xthis.tabPage1.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.MainPictureBox)).BeginInit();
      //x    this.contextMenuStrip1.SuspendLayout();
      //x this.tabPage2.SuspendLayout();
      //x this.tabPage3.SuspendLayout();
      //x this.contextMenuStrip3.SuspendLayout();
      //x this.statusStrip1.SuspendLayout();
      //x this.SuspendLayout();
      // 
      // splitContainer1
      // 
      this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
      this.splitContainer1.Location = new System.Drawing.Point(0, 0);
      this.splitContainer1.Name = "splitContainer1";
      // 
      // splitContainer1.Panel1
      // 
      this.splitContainer1.Panel1.Controls.Add(this.tabLeft);
      // 
      // splitContainer1.Panel2
      // 
      this.splitContainer1.Panel2.Controls.Add(this.FacingBar);
      this.splitContainer1.Panel2.Controls.Add(this.tabRight);
      this.splitContainer1.Panel2.Controls.Add(this.statusStrip1);
      this.splitContainer1.Size = new System.Drawing.Size(619, 324);
      this.splitContainer1.SplitterDistance = 203;
      this.splitContainer1.TabIndex = 1;
      // 
      // TreeViewMobs
      // 
      //this.TreeViewMobs.ContextMenuStrip = this.contextMenuStrip2;
      this.TreeViewMobs.Dock = System.Windows.Forms.DockStyle.Fill;
      this.TreeViewMobs.HideSelection = false;
      this.TreeViewMobs.LabelEdit = true;
      this.TreeViewMobs.Location = new System.Drawing.Point(0, 0);
      this.TreeViewMobs.Name = "TreeViewMobs";
      this.TreeViewMobs.ShowNodeToolTips = true;
      this.TreeViewMobs.Size = new System.Drawing.Size(203, 324);
      this.TreeViewMobs.TabIndex = 0;
      this.TreeViewMobs.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TreeViewMobs_AfterSelect);
      this.TreeViewMobs.NodeMouseClick += MouseClickTree;
      // 
      // contextMenuStrip2
      // 
      this.contextMenuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.removeToolStripMenuItem}
      );
      this.contextMenuStrip2.Name = "contextMenuStrip2";
      this.contextMenuStrip2.Size = new System.Drawing.Size(125, 26);
      // 
      // removeToolStripMenuItem
      // 
      this.removeToolStripMenuItem.Name = "removeToolStripMenuItem";
      this.removeToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
      this.removeToolStripMenuItem.Text = "Remove";
      this.removeToolStripMenuItem.Click += new System.EventHandler(this.OnClickRemoveAnim);
      // 
      // FacingBar
      // 
      this.FacingBar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.FacingBar.AutoSize = false;
      this.FacingBar.LargeChange = 1;
      this.FacingBar.Location = new System.Drawing.Point(324, 304);
      this.FacingBar.Maximum = 7;
      this.FacingBar.Name = "FacingBar";
      this.FacingBar.Size = new System.Drawing.Size(88, 20);
      this.FacingBar.TabIndex = 2;
      this.FacingBar.Scroll += new System.EventHandler(this.OnScrollFacing);
      // 
      // tabControl1
      // 
      this.tabRight.Controls.Add(this.animationTab);
      this.tabRight.Controls.Add(this.framesTab);
      this.tabRight.Controls.Add(this.infoTab);

      this.tabRight.Controls.Add(this.thumbTab);
      this.tabRight.Dock = System.Windows.Forms.DockStyle.Fill;
      this.tabRight.Location = new System.Drawing.Point(0, 0);
      this.tabRight.Name = "tabControl1";
      this.tabRight.SelectedIndex = 0;
      this.tabRight.Size = new System.Drawing.Size(412, 302);
      this.tabRight.TabIndex = 1;
      tabRight.Selected += OnTabRightSelected;


      this.tabLeft.Controls.Add(this.treeTab);
      this.tabLeft.Controls.Add(this.thumbTab);

      this.tabLeft.Dock = System.Windows.Forms.DockStyle.Fill;
      this.tabLeft.Location = new System.Drawing.Point(0, 0);
      this.tabLeft.Name = "tabControl1";
      this.tabLeft.SelectedIndex = 0;
      this.tabLeft.Size = new System.Drawing.Size(412, 302);
      this.tabLeft.TabIndex = 1;
      //tabLeft.Selected += OnTabRightSelected;



      // 
      // tabPage1
      // 
      this.animationTab.Controls.Add(this.MainPictureBox);
      this.animationTab.Location = new System.Drawing.Point(4, 22);
      this.animationTab.Name = "tabPage1";
      this.animationTab.Padding = new System.Windows.Forms.Padding(3);
      this.animationTab.Size = new System.Drawing.Size(404, 276);
      this.animationTab.TabIndex = 0;
      this.animationTab.Text = "Animation";
      this.animationTab.UseVisualStyleBackColor = true;
      // 
      // MainPictureBox
      // 
      this.MainPictureBox.BackColor = System.Drawing.Color.White;
      this.MainPictureBox.ContextMenuStrip = this.contextMenuStrip1;
      this.MainPictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
      this.MainPictureBox.Location = new System.Drawing.Point(3, 3);
      this.MainPictureBox.Name = "MainPictureBox";
      this.MainPictureBox.Size = new System.Drawing.Size(398, 270);
      this.MainPictureBox.TabIndex = 0;
      this.MainPictureBox.TabStop = false;
      this.MainPictureBox.Paint += new System.Windows.Forms.PaintEventHandler(this.OnPaint_Animation);
      // 
      // contextMenuStrip1
      // 
      this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.extractImageToolStripMenuItem,
            this.extractAnimationToolStripMenuItem,
            this.viewToolStripMenuItem
            });
      this.contextMenuStrip1.Name = "contextMenuStrip1";
      this.contextMenuStrip1.Size = new System.Drawing.Size(176, 48);


      this.extractImageToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {

            this.asTiffToolStripMenuItem});

      this.extractImageToolStripMenuItem.Name = "extractImageToolStripMenuItem";
      this.extractImageToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
      this.extractImageToolStripMenuItem.Text = "Export Image..";


      // 
      // extractImageToolStripMenuItem
      // 
      this.extractImageToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {

            this.asTiffToolStripMenuItem});

      this.extractImageToolStripMenuItem.Name = "extractImageToolStripMenuItem";
      this.extractImageToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
      this.extractImageToolStripMenuItem.Text = "Export Image..";
      // 
      // asTiffToolStripMenuItem
      // 
      this.asTiffToolStripMenuItem.Name = "asTiffToolStripMenuItem";
      this.asTiffToolStripMenuItem.Size = new System.Drawing.Size(120, 22);
      this.asTiffToolStripMenuItem.Text = "As Tiff";
      this.asTiffToolStripMenuItem.Click += new System.EventHandler(this.extract_Image_ClickTiff);

      this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showBoxToolStripMenuItem,
            this.zoomToolStripMenuItem,
            this.slowToolStripMenuItem,
            this.showRiderToolStripMenuItem

   });
      this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
      this.viewToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
      this.viewToolStripMenuItem.Text = "View";


      this.showBoxToolStripMenuItem.Name = "asTiffToolStripMenuItem1";
      this.showBoxToolStripMenuItem.Size = new System.Drawing.Size(120, 22);
      this.showBoxToolStripMenuItem.Text = "Show Box";
      this.showBoxToolStripMenuItem.Click += new System.EventHandler(this.OnClickShowBox);

      this.showRiderToolStripMenuItem.Name = "asTiffToolStripMenuItem1";
      this.showRiderToolStripMenuItem.Size = new System.Drawing.Size(120, 22);
      this.showRiderToolStripMenuItem.Text = "Show Rider";
      this.showRiderToolStripMenuItem.Click += new System.EventHandler(this.OnClickShowRider);

      this.zoomToolStripMenuItem.Name = "asTiffToolStripMenuItem1";
      this.zoomToolStripMenuItem.Size = new System.Drawing.Size(120, 22);
      this.zoomToolStripMenuItem.Text = "Zoom";
      this.zoomToolStripMenuItem.Click += new System.EventHandler(this.OnClickZoom);
      this.slowToolStripMenuItem.Name = "asTiffToolStripMenuItem1";
      this.slowToolStripMenuItem.Size = new System.Drawing.Size(120, 22);
      this.slowToolStripMenuItem.Text = "Slow";
      this.slowToolStripMenuItem.Click += new System.EventHandler(this.OnClickSlow);

      // 
      // extractAnimationToolStripMenuItem
      // 
      this.extractAnimationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {

            this.asTiffToolStripMenuItem1
   });
      this.extractAnimationToolStripMenuItem.Name = "extractAnimationToolStripMenuItem";
      this.extractAnimationToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
      this.extractAnimationToolStripMenuItem.Text = "Export Animation..";
      // 
      // asTiffToolStripMenuItem1
      // 
      this.asTiffToolStripMenuItem1.Name = "asTiffToolStripMenuItem1";
      this.asTiffToolStripMenuItem1.Size = new System.Drawing.Size(120, 22);
      this.asTiffToolStripMenuItem1.Text = "As Tiff";
      this.asTiffToolStripMenuItem1.Click += new System.EventHandler(this.OnClickExtractAnimTiff);
      // 
      // tabPage2
      // 
      this.thumbTab.Controls.Add(this.thumbs);
      this.thumbTab.Location = new System.Drawing.Point(4, 22);
      this.thumbTab.Name = "tabPage2";
      this.thumbTab.Padding = new System.Windows.Forms.Padding(3);
      this.thumbTab.Size = new System.Drawing.Size(404, 276);
      this.thumbTab.TabIndex = 1;
      this.thumbTab.Text = "Thumbs";
      this.thumbTab.UseVisualStyleBackColor = true;
      // 
      // tabPage2
      // 
      this.treeTab.Controls.Add(this.TreeViewMobs);
      this.treeTab.Location = new System.Drawing.Point(4, 22);
      this.treeTab.Name = "tabPage2";
      this.treeTab.Padding = new System.Windows.Forms.Padding(3);
      this.treeTab.Size = new System.Drawing.Size(404, 276);
      this.treeTab.TabIndex = 1;
      this.treeTab.Text = "Tree";
      this.treeTab.UseVisualStyleBackColor = true;
      // 
      // listView
      // 
      this.thumbs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.thumbs.Dock = System.Windows.Forms.DockStyle.Fill;
      this.thumbs.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      //this.thumbs.HideSelection = false;
      this.thumbs.Location = new System.Drawing.Point(3, 3);
      this.thumbs.Margin = new System.Windows.Forms.Padding(0);
      //this.thumbs.MultiSelect = false;
      this.thumbs.Name = "listView";
      //this.thumbs.OwnerDraw = true;
      this.thumbs.Size = new System.Drawing.Size(398, 270);
      this.thumbs.TabIndex = 0;
      //this.thumbs.TileSize = new System.Drawing.Size(81, 110);
      //this.thumbs.View = System.Windows.Forms.View.Tile;
      //this.thumbs.UseCompatibleStateImageBehavior = false;
      //this.thumbs.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.thumbs_DoubleClick);
      //this.thumbs.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.thumbs_drawItem);
      this.thumbs.SelectedIndexChanged += new System.EventHandler(this.thumbs_selectChanged);

      // 
      // tabPage3
      // 
      this.framesTab.Controls.Add(this.framesListView);
      this.framesTab.Location = new System.Drawing.Point(4, 22);
      this.framesTab.Name = "tabPage3";
      this.framesTab.Padding = new System.Windows.Forms.Padding(3);
      this.framesTab.Size = new System.Drawing.Size(404, 276);
      this.framesTab.TabIndex = 2;
      this.framesTab.Text = "Frames";
      this.framesTab.UseVisualStyleBackColor = true;
      // 
      // listView1
      // 
      this.framesListView.ContextMenuStrip = this.framesCtxMenuStrip;
      this.framesListView.Dock = System.Windows.Forms.DockStyle.Fill;
      this.framesListView.Location = new System.Drawing.Point(3, 3);
      //this.listView1.MultiSelect = false;
      this.framesListView.Name = "listView1";
      //this.listView1.OwnerDraw = true;
      this.framesListView.Size = new System.Drawing.Size(398, 270);
      this.framesListView.TabIndex = 0;
      //this.framesListView.TileSize = new System.Drawing.Size(81, 110);
      //this.listView1.UseCompatibleStateImageBehavior = false;
      //this.listView1.View = System.Windows.Forms.View.Tile;
      //this.listView1.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.Frames_ListView_DrawItem);
      // 
      // contextMenuStrip3
      // 
      this.framesCtxMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.exportFrameToolStripMenuItem });
      this.framesCtxMenuStrip.Name = "contextMenuStrip3";
      this.framesCtxMenuStrip.Size = new System.Drawing.Size(159, 26);
      // 
      // exportFrameToolStripMenuItem
      // 
      this.exportFrameToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.asTiffToolStripMenuItem2 });
      this.exportFrameToolStripMenuItem.Name = "exportFrameToolStripMenuItem";
      this.exportFrameToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
      this.exportFrameToolStripMenuItem.Text = "Export Frame..";
      // 
      // asTiffToolStripMenuItem2
      // 
      this.asTiffToolStripMenuItem2.Name = "asTiffToolStripMenuItem2";
      this.asTiffToolStripMenuItem2.Size = new System.Drawing.Size(120, 22);
      this.asTiffToolStripMenuItem2.Text = "As Tiff";
      this.asTiffToolStripMenuItem2.Click += new System.EventHandler(this.OnClickExportFrameTiff);
      // 
      // statusStrip1
      // 
      this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SettingsButton,
            this.GraphicLabel,
            this.BaseGraphicLabel,
            this.HueLabel});
      this.statusStrip1.Location = new System.Drawing.Point(0, 302);
      this.statusStrip1.Name = "statusStrip1";
      this.statusStrip1.RightToLeft = System.Windows.Forms.RightToLeft.No;
      this.statusStrip1.Size = new System.Drawing.Size(412, 22);
      this.statusStrip1.SizingGrip = false;
      this.statusStrip1.TabIndex = 0;
      this.statusStrip1.Text = "statusStrip1";
      // 
      // SettingsButton
      // 
      this.SettingsButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
      this.SettingsButton.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sortAlphaToolStripMenuItem,
            this.hueToolStripMenuItem,
            this.animateToolStripMenuItem,
            this.toolStripSeparator1,
            this.tryToFindNewGraphicsToolStripMenuItem,
      //      this.animationEditToolStripMenuItem,
            this.animationEdit2ToolStripMenuItem,
            SaveMenuItem});
      this.SettingsButton.ImageTransparentColor = System.Drawing.Color.Magenta;
      this.SettingsButton.Name = "SettingsButton";
      this.SettingsButton.Size = new System.Drawing.Size(59, 20);
      this.SettingsButton.Text = "Settings";
      // 
      // sortAlphaToolStripMenuItem
      // 
      this.sortAlphaToolStripMenuItem.CheckOnClick = true;
      this.sortAlphaToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
      this.sortAlphaToolStripMenuItem.Name = "sortAlphaToolStripMenuItem";
      this.sortAlphaToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
      this.sortAlphaToolStripMenuItem.Text = "Sort alphabetically";
      this.sortAlphaToolStripMenuItem.Click += new System.EventHandler(this.OnClick_Sort);
      // 
      // hueToolStripMenuItem
      // 
      this.hueToolStripMenuItem.Name = "hueToolStripMenuItem";
      this.hueToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
      this.hueToolStripMenuItem.Text = "Hue";
      this.hueToolStripMenuItem.Click += new System.EventHandler(this.OnClick_Hue);
      // 
      // animateToolStripMenuItem
      // 
      this.animateToolStripMenuItem.CheckOnClick = true;
      this.animateToolStripMenuItem.Name = "animateToolStripMenuItem";
      this.animateToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
      this.animateToolStripMenuItem.Text = "Animate";
      this.animateToolStripMenuItem.Click += new System.EventHandler(this.Animate_Click);
      // 
      // toolStripSeparator1
      // 
      this.toolStripSeparator1.Name = "toolStripSeparator1";
      this.toolStripSeparator1.Size = new System.Drawing.Size(199, 6);
      // 
      // rewriteXmlToolStripMenuItem
      // 
      // 
      // tryToFindNewGraphicsToolStripMenuItem
      // 
      this.tryToFindNewGraphicsToolStripMenuItem.Name = "tryToFindNewGraphicsToolStripMenuItem";
      this.tryToFindNewGraphicsToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
      this.tryToFindNewGraphicsToolStripMenuItem.Text = "Try to find new Graphics";
      // this.tryToFindNewGraphicsToolStripMenuItem.Click += new System.EventHandler(this.OnClickFindNewEntries);
      // 
      // animationEditToolStripMenuItem
      // 
      this.animationEditToolStripMenuItem.Name = "animationEditToolStripMenuItem";
      this.animationEditToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
      this.animationEditToolStripMenuItem.Text = "Animation Edit old";
      this.animationEditToolStripMenuItem.Click += new System.EventHandler(this.onClickAnimationEdit);

      this.animationEdit2ToolStripMenuItem.Name = "animationEditToolStripMenuItem";
      this.animationEdit2ToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
      this.animationEdit2ToolStripMenuItem.Text = "Animation Edit";
      this.animationEdit2ToolStripMenuItem.Click += new System.EventHandler(this.onClickAnimationEdit2);

      // 
      // animationEditToolStripMenuItem
      // 
      this.SaveMenuItem.Name = "animationEditToolStripMenuItem";
      this.SaveMenuItem.Size = new System.Drawing.Size(202, 22);
      this.SaveMenuItem.Text = "Save";
      this.SaveMenuItem.Click += new System.EventHandler(this.onClickSave);
      // 
      // GraphicLabel
      // 
      this.GraphicLabel.AutoSize = true;
      this.GraphicLabel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
      this.GraphicLabel.Name = "GraphicLabel";
      this.GraphicLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
      this.GraphicLabel.Size = new System.Drawing.Size(50, 17);
      this.GraphicLabel.Text = "Graphic: ";
      this.GraphicLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      GraphicLabel.Font = Utils.FontToolStripStatusLabel;
      // 
      // BaseGraphicLabel
      // 
      this.BaseGraphicLabel.AutoSize = true;
      this.BaseGraphicLabel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
      this.BaseGraphicLabel.Name = "BaseGraphicLabel";
      this.BaseGraphicLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
      this.BaseGraphicLabel.Size = new System.Drawing.Size(100, 17);
      this.BaseGraphicLabel.Text = "BaseGraphic:";
      this.BaseGraphicLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      BaseGraphicLabel.Font = Utils.FontToolStripStatusLabel;
      // 
      // HueLabel
      // 
      this.HueLabel.AutoSize = true;
      this.HueLabel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
      this.HueLabel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
      this.HueLabel.Name = "HueLabel";
      this.HueLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
      this.HueLabel.Size = new System.Drawing.Size(60, 17);
      this.HueLabel.Text = "Hue:";
      this.HueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      HueLabel.Font = Utils.FontToolStripStatusLabel;
      // 
      // Animationlist
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.Controls.Add(this.splitContainer1);
      this.DoubleBuffered = true;
      this.Name = "Animationlist";
      this.Size = new System.Drawing.Size(619, 324);
      this.Load += new System.EventHandler(this.OnLoad);
      this.splitContainer1.Panel1.ResumeLayout(false);
      this.splitContainer1.Panel2.ResumeLayout(false);
      this.splitContainer1.Panel2.PerformLayout();
      this.splitContainer1.ResumeLayout(false);
      this.contextMenuStrip2.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.FacingBar)).EndInit();
      this.tabRight.ResumeLayout(false);
      this.tabLeft.ResumeLayout(false);
      this.animationTab.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.MainPictureBox)).EndInit();
      this.contextMenuStrip1.ResumeLayout(false);
      this.thumbTab.ResumeLayout(false);
      this.treeTab.ResumeLayout(false);
      this.framesTab.ResumeLayout(false);
      this.framesCtxMenuStrip.ResumeLayout(false);
      this.statusStrip1.ResumeLayout(false);
      this.statusStrip1.PerformLayout();
      this.ResumeLayout(false);

    }








    #endregion

    private System.Windows.Forms.SplitContainer splitContainer1;
    private System.Windows.Forms.TreeView TreeViewMobs;
    private System.Windows.Forms.TabControl tabRight;
    private System.Windows.Forms.TabControl tabLeft;
    private System.Windows.Forms.TabPage animationTab;
    private System.Windows.Forms.PictureBox MainPictureBox;
    private System.Windows.Forms.TabPage thumbTab;
    private System.Windows.Forms.TabPage treeTab;
    private WinControls.Thumbs<TreeNode> thumbs;
    private System.Windows.Forms.StatusStrip statusStrip1;
    private System.Windows.Forms.ToolStripStatusLabel GraphicLabel;
    private System.Windows.Forms.ToolStripStatusLabel BaseGraphicLabel;
    private System.Windows.Forms.ToolStripStatusLabel HueLabel;
    private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
    private System.Windows.Forms.ToolStripMenuItem extractImageToolStripMenuItem;
    private System.Windows.Forms.TabPage framesTab;
    private System.Windows.Forms.TabPage infoTab;
    //private System.Windows.Forms.ListView listView1;
    private WinControls.Thumbs<int> framesListView;
    private System.Windows.Forms.TrackBar FacingBar;
    private System.Windows.Forms.ToolStripDropDownButton SettingsButton;
    private System.Windows.Forms.ToolStripMenuItem sortAlphaToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem hueToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem animateToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem extractAnimationToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem tryToFindNewGraphicsToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
    private System.Windows.Forms.ToolStripMenuItem removeToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem animationEditToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem animationEdit2ToolStripMenuItem;
    private System.Windows.Forms.ContextMenuStrip framesCtxMenuStrip;
    private System.Windows.Forms.ToolStripMenuItem exportFrameToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem asTiffToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem asTiffToolStripMenuItem1;
    private System.Windows.Forms.ToolStripMenuItem asTiffToolStripMenuItem2;

    private System.Windows.Forms.ToolStripMenuItem showBoxToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem showRiderToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem zoomToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem slowToolStripMenuItem;


    private Button ClrBodyButton;
    private TextBox BodyRef;
    private TextBox BodyHue;
    private TextBox BodyConvIdx2;
    private TextBox BodyConvIdx3;
    private TextBox BodyConvIdx4;
    private TextBox BodyConvIdx5;
    private TextBox BodyConvIdx6;
    private TextBox BodyConvCmnt;
    private ComboBox MobTypeType;
    private CheckBox[] MobTypeFlagChk;
    private Control MobTypeFlagTxt;
    private TextBox MobTypeCmnt;
    private TextBox MobTypeXtra;
    private TextBox infoLbl1;
    private TextBox infoLbl2;
    private TextBox infoLbl3;
    private ComboBox FileTypeCB;
    private Button ClrBodyConvButton;
    private ToolStripItem SaveMenuItem;
  }
}
