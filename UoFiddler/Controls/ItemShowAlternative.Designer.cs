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
  partial class ItemShowAlternative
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
            this.components = new System.ComponentModel.Container();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.DetailPictureBox = new System.Windows.Forms.PictureBox();
            this.DetailTextBox = new System.Windows.Forms.RichTextBox();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.vScrollBar = new System.Windows.Forms.VScrollBar();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
      this.zoomToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.boxedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.animateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.showGuidesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.setHueToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem(); 
      this.showFreeSlotsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();

      this.findNextFreeSlotToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
      this.CrossSelectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();

            this.extractToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bmpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tiffToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.asJpgToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.asPNGToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();

      this.extractHuedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.bmpHuedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.tiffHuedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.asJpgHuedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.asPNGHuedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();

      this.replaceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.removeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.insertAtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.InsertText = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.namelabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.graphiclabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.PreLoader = new System.ComponentModel.BackgroundWorker();
            this.collapsibleSplitter1 = new FiddlerControls.CollapsibleSplitter();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
           itemidBox= new System.Windows.Forms.ToolStripTextBox();
      gotobutton = new System.Windows.Forms.ToolStripButton();
      itemnameBox = new System.Windows.Forms.ToolStripTextBox();
      findfirst = new System.Windows.Forms.ToolStripButton();
      findprev = new System.Windows.Forms.ToolStripButton();
      findnext = new System.Windows.Forms.ToolStripButton();

            this.ProgressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.toolStripPreloadButton2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripDropDownButton1 = new System.Windows.Forms.ToolStripDropDownButton();
            this.exportAllAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.allAsBmpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.allAsTiffToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.allAsJpgToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.allAsPNGToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DetailPictureBox)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.DetailPictureBox);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.DetailTextBox);
            this.splitContainer2.Size = new System.Drawing.Size(155, 269);
            this.splitContainer2.SplitterDistance = 156;
            this.splitContainer2.TabIndex = 0;
            // 
            // DetailPictureBox
            // 
            this.DetailPictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DetailPictureBox.Location = new System.Drawing.Point(0, 0);
            this.DetailPictureBox.Name = "DetailPictureBox";
            this.DetailPictureBox.Size = new System.Drawing.Size(155, 156);
            this.DetailPictureBox.TabIndex = 0;
            this.DetailPictureBox.TabStop = false;
            // 
            // DetailTextBox
            // 
            this.DetailTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DetailTextBox.Location = new System.Drawing.Point(0, 0);
            this.DetailTextBox.Name = "DetailTextBox";
            this.DetailTextBox.Size = new System.Drawing.Size(155, 109);
            this.DetailTextBox.TabIndex = 0;
            this.DetailTextBox.Text = "";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 33);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.vScrollBar);
            this.splitContainer1.Panel1.Controls.Add(this.pictureBox);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(619, 269);
            this.splitContainer1.SplitterDistance = 460;
            this.splitContainer1.TabIndex = 6;
            // 
            // vScrollBar
            // 
            this.vScrollBar.Dock = System.Windows.Forms.DockStyle.Right;
            this.vScrollBar.Location = new System.Drawing.Point(443, 0);
            this.vScrollBar.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.vScrollBar.Name = "vScrollBar";
            this.vScrollBar.Size = new System.Drawing.Size(17, 269);
            this.vScrollBar.TabIndex = 0;
            this.vScrollBar.Scroll += new System.Windows.Forms.ScrollEventHandler(this.OnScroll);
            // 
            // pictureBox
            // 
            this.pictureBox.ContextMenuStrip = this.contextMenuStrip1;
            this.pictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox.Location = new System.Drawing.Point(0, 0);
            this.pictureBox.Margin = new System.Windows.Forms.Padding(0);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(460, 269);
            this.pictureBox.TabIndex = 1;
            this.pictureBox.TabStop = false;
            this.pictureBox.MouseClick += new System.Windows.Forms.MouseEventHandler(this.OnMouseClick);
      this.pictureBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.OnMouseUp);
      this.pictureBox.Paint += new System.Windows.Forms.PaintEventHandler(this.OnPaint);
            this.pictureBox.SizeChanged += new System.EventHandler(this.OnResize);

      // 
      // contextMenuStrip1
      // 
      //System.Console.WriteLine("strip1");
      var tmp = new System.Windows.Forms.ToolStripItem[] {



            this.CrossSelectToolStripMenuItem,
            this.toolStripSeparator2,
            this.extractToolStripMenuItem,
            extractHuedToolStripMenuItem,
            this.replaceToolStripMenuItem,
            this.removeToolStripMenuItem,
            this.toolStripSeparator1};
      foreach (var v in tmp) {
        if (v == null) System.Console.WriteLine("item null");
        else System.Console.WriteLine("item ok");
      }
      this.contextMenuStrip1.Items.AddRange(tmp);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(197, 220);
            // 
            // showFreeSlotsToolStripMenuItem
            // 
            this.showFreeSlotsToolStripMenuItem.CheckOnClick = true;
            this.showFreeSlotsToolStripMenuItem.Name = "showFreeSlotsToolStripMenuItem";
            this.showFreeSlotsToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
            this.showFreeSlotsToolStripMenuItem.Text = "Show Free Slots";
            this.showFreeSlotsToolStripMenuItem.Click += onClickShowFreeSlots;
      // 
      // showGuidesToolStripMenuItem
      // 
      this.showGuidesToolStripMenuItem.CheckOnClick = true;
      this.showGuidesToolStripMenuItem.Name = "showGuidesToolStripMenuItem";
      this.showGuidesToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
      this.showGuidesToolStripMenuItem.Text = "Show Guides";
      this.showGuidesToolStripMenuItem.Click += updatePictureBox;
     
      // 
      // showGuidesToolStripMenuItem
      // 
      this.zoomToolStripMenuItem.CheckOnClick = true;
      this.zoomToolStripMenuItem.Name = "zoomToolStripMenuItem";
      this.zoomToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
      this.zoomToolStripMenuItem.Text = "Zoom";
      this.zoomToolStripMenuItem.Click += updatePictureBox;

      // 
      // showGuidesToolStripMenuItem
      // 
      this.boxedToolStripMenuItem.CheckOnClick = true;
      this.boxedToolStripMenuItem.Name = "boxedToolStripMenuItem";
      this.boxedToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
      this.boxedToolStripMenuItem.Text = "Boxed";
      this.boxedToolStripMenuItem.Click += updatePictureBox;
     

      animateToolStripMenuItem.CheckOnClick = true;
      animateToolStripMenuItem.Name = "animateToolStripMenuItem";
      animateToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
      animateToolStripMenuItem.Text = "Animate";
      animateToolStripMenuItem.Click += onClickAnimate;

      setHueToolStripMenuItem.Name = "setHueToolStripMenuItem";
      setHueToolStripMenuItem.Click += onClickSetHue;
      setHueToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
      setHueToolStripMenuItem.Text = "Set Hue";

      // 
      // 
      // findNextFreeSlotToolStripMenuItem
      // 
      this.findNextFreeSlotToolStripMenuItem.Name = "findNextFreeSlotToolStripMenuItem";
            this.findNextFreeSlotToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
            this.findNextFreeSlotToolStripMenuItem.Text = "Find Next Free Slot";
            this.findNextFreeSlotToolStripMenuItem.Click += new System.EventHandler(this.onClickFindFree);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(193, 6);
            // 
            // selectInTileDataTabToolStripMenuItem
            // 
           
            // 
            // selectInRadarColorTabToolStripMenuItem
            // 

      // 
      // selectInRadarColorTabToolStripMenuItem
      // 
      this.CrossSelectToolStripMenuItem.Name = "selectInAnimDataTabToolStripMenuItem";
      this.CrossSelectToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
      this.CrossSelectToolStripMenuItem.Text = "Cross Select item";
      this.CrossSelectToolStripMenuItem.Click += new System.EventHandler(this.OnClickCrossSelect);
      // 
      // selectInGumpsTabToolStripMenuItem
      // 

            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(193, 6);
      // 
      // extractToolStripMenuItem
      // 
      //System.Console.WriteLine("strip2");
      this.extractToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bmpToolStripMenuItem,
            this.tiffToolStripMenuItem,
            this.asJpgToolStripMenuItem,
            asPNGToolStripMenuItem});
            this.extractToolStripMenuItem.Name = "extractToolStripMenuItem";
            this.extractToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
            this.extractToolStripMenuItem.Text = "Export Image(s)..";
            // 
            // bmpToolStripMenuItem
            // 
            this.bmpToolStripMenuItem.Name = "bmpToolStripMenuItem";
            this.bmpToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
            this.bmpToolStripMenuItem.Text = "As Bmp";
            this.bmpToolStripMenuItem.Click += new System.EventHandler(this.extract_Image_ClickBmp);
            // 
            // tiffToolStripMenuItem
            // 
            this.tiffToolStripMenuItem.Name = "tiffToolStripMenuItem";
            this.tiffToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
            this.tiffToolStripMenuItem.Text = "As Tiff";
            this.tiffToolStripMenuItem.Click += new System.EventHandler(this.extract_Image_ClickTiff);
            // 
            // asJpgToolStripMenuItem1
            // 
            this.asJpgToolStripMenuItem.Name = "asJpgToolStripMenuItem1";
            this.asJpgToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
            this.asJpgToolStripMenuItem.Text = "As Jpg";
            this.asJpgToolStripMenuItem.Click += new System.EventHandler(this.extract_Image_ClickJpg);
      // 
      // asJpgToolStripMenuItem1
      // 
      this.asPNGToolStripMenuItem.Name = "asPNGToolStripMenuItem1";
      this.asPNGToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
      this.asPNGToolStripMenuItem.Text = "As PNG";
      this.asPNGToolStripMenuItem.Click += new System.EventHandler(this.extract_image_ClickPNG);

      //--
      extractHuedToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            bmpHuedToolStripMenuItem,
            tiffHuedToolStripMenuItem,
            asJpgHuedToolStripMenuItem,
            asPNGHuedToolStripMenuItem});
      extractHuedToolStripMenuItem.Name = "extractToolStripMenuItem";
      extractHuedToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
      extractHuedToolStripMenuItem.Text = "Export Hued Image(s)..";
      // 
      // bmpToolStripMenuItem
      // 
      bmpHuedToolStripMenuItem.Name = "bmpToolStripMenuItem";
      bmpHuedToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
      bmpHuedToolStripMenuItem.Text = "As Bmp";
      bmpHuedToolStripMenuItem.Click += extract_HuedImage_ClickBmp;
      // 
      // tiffToolStripMenuItem
      // 
      tiffHuedToolStripMenuItem.Name = "tiffToolStripMenuItem";
      tiffHuedToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
      tiffHuedToolStripMenuItem.Text = "As Tiff";
      tiffHuedToolStripMenuItem.Click += extract_HuedImage_ClickTiff;
      // 
      // asJpgToolStripMenuItem1
      // 
      asJpgHuedToolStripMenuItem.Name = "asJpgToolStripMenuItem1";
      asJpgHuedToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
      asJpgHuedToolStripMenuItem.Text = "As Jpg";
      asJpgHuedToolStripMenuItem.Click += extract_HuedImage_ClickJpg;
      // 
      // asJpgToolStripMenuItem1
      // 
      asPNGHuedToolStripMenuItem.Name = "asPNGToolStripMenuItem1";
      asPNGHuedToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
      asPNGHuedToolStripMenuItem.Text = "As PNG";
      asPNGHuedToolStripMenuItem.Click += extract_Huedimage_ClickPNG;

      //--
      // 
      // replaceToolStripMenuItem
      // 
      this.replaceToolStripMenuItem.Name = "replaceToolStripMenuItem";
            this.replaceToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
            this.replaceToolStripMenuItem.Text = "Replace...";
            this.replaceToolStripMenuItem.Click += new System.EventHandler(this.OnClickReplace);
            // 
            // removeToolStripMenuItem
            // 
            this.removeToolStripMenuItem.Name = "removeToolStripMenuItem";
            this.removeToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
            this.removeToolStripMenuItem.Text = "Remove";
            this.removeToolStripMenuItem.Click += new System.EventHandler(this.OnClickRemove);
      // 
      // insertAtToolStripMenuItem
      // 
      //System.Console.WriteLine("strip3");

      this.insertAtToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.InsertText});
            this.insertAtToolStripMenuItem.Name = "insertAtToolStripMenuItem";
            this.insertAtToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
            this.insertAtToolStripMenuItem.Text = "Insert At..";
            // 
            // InsertText
            // 
            this.InsertText.Name = "InsertText";
            this.InsertText.Size = new System.Drawing.Size(100, 21);
            this.InsertText.KeyDown += new System.Windows.Forms.KeyEventHandler(this.onKeyDownInsertText);
            this.InsertText.TextChanged += new System.EventHandler(this.onTextChangedInsert);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(193, 6);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
            this.saveToolStripMenuItem.Text = "Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.onClickSave);
      this.saveAsToolStripMenuItem.Name = "saveToolStripMenuItem";
      this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
      this.saveAsToolStripMenuItem.Text = "Save as";
      this.saveAsToolStripMenuItem.Click += new System.EventHandler(this.onClickSaveAs);
      // 
      // statusStrip1
      // 
      //System.Console.WriteLine("strip4");

      this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.namelabel,
            this.graphiclabel});
            this.statusStrip1.Location = new System.Drawing.Point(0, 302);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(619, 22);
            this.statusStrip1.TabIndex = 5;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // namelabel
            // 
            this.namelabel.AutoSize = false;
            this.namelabel.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
            this.namelabel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.namelabel.Name = "namelabel";
            this.namelabel.Size = new System.Drawing.Size(250, 17);
            this.namelabel.Text = "Name:";
            this.namelabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      this.namelabel.Font = Utils.FontToolStripStatusLabel;
            // 
            // graphiclabel
            // 
            this.graphiclabel.AutoSize = false;
            this.graphiclabel.Name = "graphiclabel";
            this.graphiclabel.Size = new System.Drawing.Size(300, 17);
            this.graphiclabel.Text = "Graphic:";
            this.graphiclabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      this.graphiclabel.Font = Utils.FontToolStripStatusLabel;
            // 
            // PreLoader
            // 
            this.PreLoader.WorkerReportsProgress = true;
            this.PreLoader.DoWork += new System.ComponentModel.DoWorkEventHandler(this.PreLoaderDoWork);
            this.PreLoader.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.PreLoaderCompleted);
            this.PreLoader.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.PreLoaderProgressChanged);
            // 
            // collapsibleSplitter1
            // 
            this.collapsibleSplitter1.AnimationDelay = 20;
            this.collapsibleSplitter1.AnimationStep = 20;
            this.collapsibleSplitter1.BorderStyle3D = System.Windows.Forms.Border3DStyle.Flat;
            this.collapsibleSplitter1.ControlToHide = this.toolStrip1;
            this.collapsibleSplitter1.Dock = System.Windows.Forms.DockStyle.Top;
            this.collapsibleSplitter1.ExpandParentForm = false;
            this.collapsibleSplitter1.Location = new System.Drawing.Point(0, 25);
            this.collapsibleSplitter1.Name = "collapsibleSplitter1";
            this.collapsibleSplitter1.TabIndex = 8;
            this.collapsibleSplitter1.TabStop = false;
            this.collapsibleSplitter1.UseAnimations = false;
            this.collapsibleSplitter1.VisualStyle = FiddlerControls.VisualStyles.DoubleDots;
      // 
      // toolStrip1
      // 
      //System.Console.WriteLine("strip5");

      this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
      this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
           // this.toolStripButton1,
           // new ToolStripSeparator(),
                 itemidBox,
     gotobutton,
            new ToolStripSeparator(),
     itemnameBox,
     findfirst,
     findnext,
     findprev,
            new ToolStripSeparator(),

            this.ProgressBar,
            this.toolStripPreloadButton2,
            this.toolStripDropDownButton1});

            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.toolStrip1.Size = new System.Drawing.Size(619, 25);
            this.toolStrip1.TabIndex = 7;
            this.toolStrip1.Text = "toolStrip1";

   //   itemidBox.
      gotobutton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
      gotobutton.Size = new System.Drawing.Size(44, 22);
      gotobutton.Text = "Goto:";
      gotobutton.Click += OnGotoClick;
      //  itemnameBox
      findfirst.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
      findfirst.Size = new System.Drawing.Size(44, 22);
      findfirst.Text = "Find:";
      findfirst.Click += OnFindClick;

      findprev.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
      findprev.Size = new System.Drawing.Size(44, 22);
      findprev.Text = "Prev";
      findprev.Click += OnPrevClick;

      findnext.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
      findnext.Size = new System.Drawing.Size(44, 22);
      findnext.Text = "Next";
      findnext.Click += OnNextClick;

      itemidBox.Name = "Item ID";
      itemidBox.Size = new System.Drawing.Size(100, 25);
      itemidBox.Text = "Enter ID";
      itemidBox.Leave += (object a, EventArgs b) => { if (itemidBox.Text == "") itemnameBox.Text = "Enter ID"; };
      itemidBox.KeyDown += (object a, KeyEventArgs b) => {if (b.KeyCode == Keys.Enter) { OnGotoClick(a, b); b.SuppressKeyPress = true; b.Handled = true; }};
      itemnameBox.Name = "Item ID";
      itemnameBox.Size = new System.Drawing.Size(100, 25);
      itemnameBox.Text = "Enter text";
      itemnameBox.Leave += (object a, EventArgs b) => { if (itemnameBox.Text == "") itemnameBox.Text = "Enter text"; };
      itemnameBox.KeyDown += (object a, KeyEventArgs b) => { if (b.KeyCode == Keys.Enter) { OnFindClick(a, b); b.SuppressKeyPress = true; b.Handled = true; } };



      //  findfirst
      //  findnext

      // 
      // ProgressBar
      // 
      this.ProgressBar.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.ProgressBar.Name = "ProgressBar";
            this.ProgressBar.Size = new System.Drawing.Size(100, 22);
            // 
            // toolStripButton2
            // 
            this.toolStripPreloadButton2.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripPreloadButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripPreloadButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripPreloadButton2.Name = "toolStripButton2";
            this.toolStripPreloadButton2.Size = new System.Drawing.Size(77, 22);
            this.toolStripPreloadButton2.Text = "Preload Items";
            this.toolStripPreloadButton2.Click += new System.EventHandler(this.OnClickPreload);
      // 
      // toolStripDropDownButton1
      // 
      //System.Console.WriteLine("strip6");

      this.toolStripDropDownButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripDropDownButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showGuidesToolStripMenuItem,
            this.zoomToolStripMenuItem,
            this.boxedToolStripMenuItem,
            this.animateToolStripMenuItem,
            this.setHueToolStripMenuItem,
            new ToolStripSeparator(),
            this.showFreeSlotsToolStripMenuItem,
            this.findNextFreeSlotToolStripMenuItem,
            new ToolStripSeparator(),
            this.exportAllAsToolStripMenuItem,
            new ToolStripSeparator(),
                        this.insertAtToolStripMenuItem,
                        new ToolStripSeparator(),
            this.saveToolStripMenuItem,
            saveAsToolStripMenuItem

    }
            );
            this.toolStripDropDownButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            this.toolStripDropDownButton1.Size = new System.Drawing.Size(40, 22);
            this.toolStripDropDownButton1.Text = "Misc";
      // 
      // exportAllAsToolStripMenuItem
      // 
      //System.Console.WriteLine("strip7");

      this.exportAllAsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.allAsBmpToolStripMenuItem,
            this.allAsTiffToolStripMenuItem,
            this.allAsJpgToolStripMenuItem,
              allAsPNGToolStripMenuItem});
            this.exportAllAsToolStripMenuItem.Name = "exportAllAsToolStripMenuItem";
            this.exportAllAsToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.exportAllAsToolStripMenuItem.Text = "Export all..";
            // 
            // asBmpToolStripMenuItem
            // 
            this.allAsBmpToolStripMenuItem.Name = "asBmpToolStripMenuItem";
            this.allAsBmpToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
            this.allAsBmpToolStripMenuItem.Text = "As Bmp";
            this.allAsBmpToolStripMenuItem.Click += new System.EventHandler(this.OnClick_SaveAllBmp);
            // 
            // asTiffToolStripMenuItem
            // 
            this.allAsTiffToolStripMenuItem.Name = "asTiffToolStripMenuItem";
            this.allAsTiffToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
            this.allAsTiffToolStripMenuItem.Text = "As Tiff";
            this.allAsTiffToolStripMenuItem.Click += new System.EventHandler(this.OnClick_SaveAllTiff);
            // 
            // asJpgToolStripMenuItem
            // 
            this.allAsJpgToolStripMenuItem.Name = "asJpgToolStripMenuItem";
            this.allAsJpgToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
            this.allAsJpgToolStripMenuItem.Text = "As Jpg";
            this.allAsJpgToolStripMenuItem.Click += new System.EventHandler(this.OnClick_SaveAllJpg);

            this.allAsPNGToolStripMenuItem.Name = "asPNGToolStripMenuItem";
      this.allAsPNGToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
      this.allAsPNGToolStripMenuItem.Text = "As PNG";
      this.allAsPNGToolStripMenuItem.Click += new System.EventHandler(this.OnClick_SaveAllPNG);
      // 
      // ItemShowAlternative
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.collapsibleSplitter1);
            this.Controls.Add(this.toolStrip1);
            this.Name = "ItemShowAlternative";
            this.Size = new System.Drawing.Size(619, 324);
            this.Load += new System.EventHandler(this.OnLoad);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            this.splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DetailPictureBox)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.PictureBox DetailPictureBox;
        private System.Windows.Forms.RichTextBox DetailTextBox;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel namelabel;
        private System.Windows.Forms.ToolStripStatusLabel graphiclabel;
        private System.Windows.Forms.VScrollBar vScrollBar;
        public System.Windows.Forms.PictureBox pictureBox;
        private System.ComponentModel.BackgroundWorker PreLoader;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem setHueToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findNextFreeSlotToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem replaceToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem removeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem insertAtToolStripMenuItem;
        private System.Windows.Forms.ToolStripTextBox InsertText;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem showFreeSlotsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem zoomToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem boxedToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem animateToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem showGuidesToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem extractToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bmpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tiffToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem asJpgToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem asPNGToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem extractHuedToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem bmpHuedToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem tiffHuedToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem asJpgHuedToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem asPNGHuedToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem CrossSelectToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private FiddlerControls.CollapsibleSplitter collapsibleSplitter1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripProgressBar ProgressBar;
        private System.Windows.Forms.ToolStripButton toolStripPreloadButton2;
        private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton1;
        private System.Windows.Forms.ToolStripMenuItem exportAllAsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem allAsBmpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem allAsTiffToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem allAsJpgToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem allAsPNGToolStripMenuItem;

    private System.Windows.Forms.ToolStripTextBox itemidBox;
    private System.Windows.Forms.ToolStripButton gotobutton;
    private System.Windows.Forms.ToolStripTextBox itemnameBox;
    private System.Windows.Forms.ToolStripButton findfirst;
    private System.Windows.Forms.ToolStripButton findnext;
    private System.Windows.Forms.ToolStripButton findprev;
  }
}
