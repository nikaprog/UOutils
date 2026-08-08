using System;
using System.Windows.Forms;

namespace Region_Editor
{
  partial class RegionEditor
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
      ToolTip tooltip = new ToolTip();

      // Set up the delays for the ToolTip.
      tooltip.AutoPopDelay = 5000;
      tooltip.InitialDelay = 1000;
      tooltip.ReshowDelay = 500;
      // Force the ToolTip text to be displayed whether or not the form is active.
      tooltip.ShowAlways = true;

      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegionEditor));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mULFilePathToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.regionsxmlLocationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.reloadRegionsFromFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveRegionsToFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.optionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.compatible = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.facetList = new System.Windows.Forms.ComboBox();
            this.ShowMapButton = new System.Windows.Forms.Button();
            this.renderProgress = new System.Windows.Forms.ProgressBar();
            this.label2 = new System.Windows.Forms.Label();
            this.locationLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.facetView = new System.Windows.Forms.TreeView();
            this.newRegion = new System.Windows.Forms.Button();
            this.modifyRegion = new System.Windows.Forms.Button();
            this.removeRegion = new System.Windows.Forms.Button();
            this.addSpawn = new System.Windows.Forms.Button();
            this.removeSpawn = new System.Windows.Forms.Button();
            this.addSubRegion = new System.Windows.Forms.Button();
            this.addArea = new System.Windows.Forms.Button();
            this.removeArea = new System.Windows.Forms.Button();
            this.areaModify = new System.Windows.Forms.Button();
            this.modifySpawn = new System.Windows.Forms.Button();
      this.moveUp = new System.Windows.Forms.Button();
      this.moveDown = new System.Windows.Forms.Button();
      this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.goButton = new System.Windows.Forms.Button();
            this.clearFacet = new System.Windows.Forms.Button();
            this.goY = new Region_Editor.FilteredTextBox("1234567890", "0");
            this.goX = new Region_Editor.FilteredTextBox("1234567890", "0");
            //this.scaleSlider = new Region_Editor.Slider();

            this.scaleSlider = new System.Windows.Forms.ComboBox();
            this.ySlider = new Region_Editor.Slider();
            this.xSlider = new Region_Editor.Slider();
            this.mapDisplay = new Region_Editor.MapDisplay();

            this.heightView = new System.Windows.Forms.CheckBox();
      this.heightLines = new System.Windows.Forms.CheckBox();
      this.foldLines = new System.Windows.Forms.CheckBox();
      this.copyTile = new System.Windows.Forms.Button();
            this.fillTile = new System.Windows.Forms.Button();




      this.idL = new Region_Editor.FilteredTextBox("1234567890xabcdefABCDEF", "0");
      this.idlTile = new System.Windows.Forms.Label();

            this.idH = new Region_Editor.FilteredTextBox("1234567890xabcdefABCDEF", "0");
      this.idhTile = new System.Windows.Forms.Label();

      this.copyHeight = new System.Windows.Forms.Button();
      this.fillHeight = new System.Windows.Forms.Button();
      this.heightL = new Region_Editor.FilteredTextBox("1234567890-", "0");
      this.heightS = new Region_Editor.FilteredTextBox("1234567890", "0");
      this.heightH = new Region_Editor.FilteredTextBox("1234567890-", "0");

      this.copyArea = new System.Windows.Forms.Button();
            this.pasteArea = new System.Windows.Forms.Button();
      this.genSea = new System.Windows.Forms.Button();
      this.up = new System.Windows.Forms.Button();
            this.down = new System.Windows.Forms.Button();
            this.step = new Region_Editor.FilteredTextBox("1234567890", "1");
      this.flatten = new System.Windows.Forms.Button();

            this.undoArea = new System.Windows.Forms.Button();
            this.saveMap = new System.Windows.Forms.Button();

      this.showRegions = new CheckBox();

            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mapDisplay)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.optionsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1008, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mULFilePathToolStripMenuItem,
            this.regionsxmlLocationToolStripMenuItem,
            this.toolStripMenuItem1,
            this.reloadRegionsFromFileToolStripMenuItem,
            this.saveRegionsToFileToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // mULFilePathToolStripMenuItem
            // 
            this.mULFilePathToolStripMenuItem.Name = "mULFilePathToolStripMenuItem";
            this.mULFilePathToolStripMenuItem.Size = new System.Drawing.Size(207, 22);
            this.mULFilePathToolStripMenuItem.Text = "MUL File Path";
            this.mULFilePathToolStripMenuItem.Click += new System.EventHandler(this.mULFilePathToolStripMenuItem_Click);
            // 
            // regionsxmlLocationToolStripMenuItem
            // 
            this.regionsxmlLocationToolStripMenuItem.Name = "regionsxmlLocationToolStripMenuItem";
            this.regionsxmlLocationToolStripMenuItem.Size = new System.Drawing.Size(207, 22);
            this.regionsxmlLocationToolStripMenuItem.Text = "Regions.xml Location";
            this.regionsxmlLocationToolStripMenuItem.Click += new System.EventHandler(this.regionsxmlLocationToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(204, 6);
            // 
            // reloadRegionsFromFileToolStripMenuItem
            // 
            this.reloadRegionsFromFileToolStripMenuItem.Name = "reloadRegionsFromFileToolStripMenuItem";
            this.reloadRegionsFromFileToolStripMenuItem.Size = new System.Drawing.Size(207, 22);
            this.reloadRegionsFromFileToolStripMenuItem.Text = "Reload Regions From File";
            this.reloadRegionsFromFileToolStripMenuItem.Click += new System.EventHandler(this.reloadRegionsFromFileToolStripMenuItem_Click);
            // 
            // saveRegionsToFileToolStripMenuItem
            // 
            this.saveRegionsToFileToolStripMenuItem.Name = "saveRegionsToFileToolStripMenuItem";
            this.saveRegionsToFileToolStripMenuItem.Size = new System.Drawing.Size(207, 22);
            this.saveRegionsToFileToolStripMenuItem.Text = "Save Regions To File";
            this.saveRegionsToFileToolStripMenuItem.Click += new System.EventHandler(this.saveRegionsToFileToolStripMenuItem_Click);
            // 
            // optionsToolStripMenuItem
            // 
            this.optionsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.compatible});
            this.optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            this.optionsToolStripMenuItem.Size = new System.Drawing.Size(61, 20);
            this.optionsToolStripMenuItem.Text = "&Options";
            // 
            // compatible
            // 
            this.compatible.CheckOnClick = true;
            this.compatible.Name = "compatible";
            this.compatible.Size = new System.Drawing.Size(281, 22);
            this.compatible.Text = "Enable Compatibility with Older Clients";
            this.compatible.CheckedChanged += new System.EventHandler(this.compatible_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(598, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "Facet";
            // 
            // facetList
            // 
            this.facetList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.facetList.FormattingEnabled = true;
            this.facetList.Items.AddRange(new object[] {
            "Felucca",
            "Trammel",
            "Ilshenar",
            "Malas",
            "Tokuno",
            "Ter Mur"});
            this.facetList.Location = new System.Drawing.Point(634, 31);
            this.facetList.Name = "facetList";
            this.facetList.Size = new System.Drawing.Size(121, 21);
            this.facetList.TabIndex = 12;
            this.facetList.TabStop = false;
            this.facetList.SelectedIndexChanged += new System.EventHandler(this.facetList_SelectedIndexChanged);
            // 
            // ShowMapButton
            // 
            this.ShowMapButton.Location = new System.Drawing.Point(761, 30);
            this.ShowMapButton.Name = "ShowMapButton";
            this.ShowMapButton.Size = new System.Drawing.Size(75, 23);
            this.ShowMapButton.TabIndex = 13;
            this.ShowMapButton.TabStop = false;
            this.ShowMapButton.Text = "Map Display";
            this.ShowMapButton.UseVisualStyleBackColor = true;
            this.ShowMapButton.Click += new System.EventHandler(this.ShowMapButton_Click);
            // 
            // renderProgress
            // 
            this.renderProgress.Location = new System.Drawing.Point(842, 30);
            this.renderProgress.Name = "renderProgress";
            this.renderProgress.Size = new System.Drawing.Size(157, 23);
            this.renderProgress.TabIndex = 14;
            this.renderProgress.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 622);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Location :";
            // 
            // locationLabel
            // 
            this.locationLabel.AutoSize = true;
            this.locationLabel.Location = new System.Drawing.Point(69, 622);
            this.locationLabel.Name = "locationLabel";
            this.locationLabel.Size = new System.Drawing.Size(25, 13);
            this.locationLabel.TabIndex = 3;
            this.locationLabel.Text = "0, 0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(388, 622);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "Map Scale";
            // 
            // facetView
            // 
            this.facetView.Location = new System.Drawing.Point(601, 57);
            this.facetView.Name = "facetView";
            this.facetView.Size = new System.Drawing.Size(398, 513);
            this.facetView.TabIndex = 15;
            this.facetView.TabStop = false;
            this.facetView.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.facetView_AfterSelect);
            //this.facetView.DoubleClick += new System.EventHandler(this.facetView_DoubleClick);
            //this.facetView.BeforeCollapse += new TreeViewCancelEventHandler(this.facetView_BeforeCollapse);
            //this.facetView.BeforeExpand += new TreeViewCancelEventHandler(this.facetView_BeforeExpand);
            this.facetView.MouseDown += new MouseEventHandler(this.facetView_MouseDown);

            // 
            // newRegion
            // 
            this.newRegion.Location = new System.Drawing.Point(601, 570);
            this.newRegion.Name = "newRegion";
            this.newRegion.Size = new System.Drawing.Size(95, 23);
            this.newRegion.TabIndex = 16;
            this.newRegion.TabStop = false;
            this.newRegion.Text = "New Region";
            this.newRegion.UseVisualStyleBackColor = true;
            this.newRegion.Click += new System.EventHandler(this.newRegion_Click);
            // 
            // modifyRegion
            // 
            this.modifyRegion.Enabled = false;
            this.modifyRegion.Location = new System.Drawing.Point(803, 570);
            this.modifyRegion.Name = "modifyRegion";
            this.modifyRegion.Size = new System.Drawing.Size(95, 23);
            this.modifyRegion.TabIndex = 18;
            this.modifyRegion.TabStop = false;
            this.modifyRegion.Text = "Modify Region";
            this.modifyRegion.UseVisualStyleBackColor = true;
            this.modifyRegion.Click += new System.EventHandler(this.modifyRegion_Click);
            // 
            // removeRegion
            // 
            this.removeRegion.Enabled = false;
            this.removeRegion.Location = new System.Drawing.Point(904, 570);
            this.removeRegion.Name = "removeRegion";
            this.removeRegion.Size = new System.Drawing.Size(95, 23);
            this.removeRegion.TabIndex = 19;
            this.removeRegion.TabStop = false;
            this.removeRegion.Text = "Remove Region";
            this.removeRegion.UseVisualStyleBackColor = true;
            this.removeRegion.Click += new System.EventHandler(this.removeRegion_Click);
            // 
            // addSpawn
            // 
            this.addSpawn.Enabled = false;
            this.addSpawn.Location = new System.Drawing.Point(601, 595);
            this.addSpawn.Name = "addSpawn";
            this.addSpawn.Size = new System.Drawing.Size(95, 23);
            this.addSpawn.TabIndex = 20;
            this.addSpawn.TabStop = false;
            this.addSpawn.Text = "Add Spawn";
            this.addSpawn.UseVisualStyleBackColor = true;
            this.addSpawn.Click += new System.EventHandler(this.addSpawn_Click);
            // 
            // removeSpawn
            // 
            this.removeSpawn.Enabled = false;
            this.removeSpawn.Location = new System.Drawing.Point(803, 595);
            this.removeSpawn.Name = "removeSpawn";
            this.removeSpawn.Size = new System.Drawing.Size(95, 23);
            this.removeSpawn.TabIndex = 22;
            this.removeSpawn.TabStop = false;
            this.removeSpawn.Text = "Remove Spawn";
            this.removeSpawn.UseVisualStyleBackColor = true;
            this.removeSpawn.Click += new System.EventHandler(this.removeSpawn_Click);
            // 
            // addSubRegion
            // 
            this.addSubRegion.Enabled = false;
            this.addSubRegion.Location = new System.Drawing.Point(702, 570);
            this.addSubRegion.Name = "addSubRegion";
            this.addSubRegion.Size = new System.Drawing.Size(95, 23);
            this.addSubRegion.TabIndex = 17;
            this.addSubRegion.TabStop = false;
            this.addSubRegion.Text = "Add SubRegion";
            this.addSubRegion.UseVisualStyleBackColor = true;
            this.addSubRegion.Click += new System.EventHandler(this.addSubRegion_Click);
            // 
            // addArea
            // 
            this.addArea.Enabled = false;
            this.addArea.Location = new System.Drawing.Point(904, 595);
            this.addArea.Name = "addArea";
            this.addArea.Size = new System.Drawing.Size(95, 23);
            this.addArea.TabIndex = 23;
            this.addArea.TabStop = false;
            this.addArea.Text = "Add Area";
            this.addArea.UseVisualStyleBackColor = true;
            this.addArea.Click += new System.EventHandler(this.addArea_Click);
            // 
            // removeArea
            // 
            this.removeArea.Enabled = false;
            this.removeArea.Location = new System.Drawing.Point(702, 620);
            this.removeArea.Name = "removeArea";
            this.removeArea.Size = new System.Drawing.Size(95, 23);
            this.removeArea.TabIndex = 25;
            this.removeArea.TabStop = false;
            this.removeArea.Text = "Remove Area";
            this.removeArea.UseVisualStyleBackColor = true;
            this.removeArea.Click += new System.EventHandler(this.removeArea_Click);
            // 
            // areaModify
            // 
            this.areaModify.Enabled = false;
            this.areaModify.Location = new System.Drawing.Point(601, 620);
            this.areaModify.Name = "areaModify";
            this.areaModify.Size = new System.Drawing.Size(95, 23);
            this.areaModify.TabIndex = 24;
            this.areaModify.TabStop = false;
            this.areaModify.Text = "Modify Area";
            this.areaModify.UseVisualStyleBackColor = true;
            this.areaModify.Click += new System.EventHandler(this.areaModify_Click);
            // 
            // modifySpawn
            // 
            this.modifySpawn.Enabled = false;
            this.modifySpawn.Location = new System.Drawing.Point(702, 595);
            this.modifySpawn.Name = "modifySpawn";
            this.modifySpawn.Size = new System.Drawing.Size(95, 23);
            this.modifySpawn.TabIndex = 21;
            this.modifySpawn.TabStop = false;
            this.modifySpawn.Text = "Modify Spawn";
            this.modifySpawn.UseVisualStyleBackColor = true;
            this.modifySpawn.Click += new System.EventHandler(this.modifySpawn_Click);

      // 
      // modifySpawn
      // 
      this.moveUp.Enabled = true;
      this.moveUp.Location = new System.Drawing.Point(601, 670);
      this.moveUp.Name = "modifySpawn";
      this.moveUp.Size = new System.Drawing.Size(95, 23);
      this.moveUp.TabIndex = 21;
      this.moveUp.TabStop = false;
      this.moveUp.Text = "move up";
      this.moveUp.UseVisualStyleBackColor = true;
      this.moveUp.Click += new System.EventHandler(this.upRegion_click);

      // 
      // modifySpawn
      // 
      this.moveDown.Enabled = true;
      this.moveDown.Location = new System.Drawing.Point(601, 695);
      this.moveDown.Name = "modifySpawn";
      this.moveDown.Size = new System.Drawing.Size(95, 23);
      this.moveDown.TabIndex = 21;
      this.moveDown.TabStop = false;
      this.moveDown.Text = "move down";
      this.moveDown.UseVisualStyleBackColor = true;
      this.moveDown.Click += new System.EventHandler(this.downRegion_click);



      // 
      // label4
      // 
      this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(154, 621);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(14, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "X";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(213, 621);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(14, 13);
            this.label5.TabIndex = 6;
            this.label5.Text = "Y";
            // 
            // goButton
            // 
            this.goButton.Location = new System.Drawing.Point(271, 616);
            this.goButton.Name = "goButton";
            this.goButton.Size = new System.Drawing.Size(32, 23);
            this.goButton.TabIndex = 8;
            this.goButton.Text = "Go";
            this.goButton.UseVisualStyleBackColor = true;
            this.goButton.Click += new System.EventHandler(this.goButton_Click);
            // 
            // clearFacet
            // 
            this.clearFacet.Location = new System.Drawing.Point(904, 620);
            this.clearFacet.Name = "clearFacet";
            this.clearFacet.Size = new System.Drawing.Size(95, 23);
            this.clearFacet.TabIndex = 26;
            this.clearFacet.TabStop = false;
            this.clearFacet.Text = "Clear Facet";
            this.clearFacet.UseVisualStyleBackColor = true;
            this.clearFacet.Click += new System.EventHandler(this.clearFacet_Click);
            // 
            // goY
            // 
            this.goY.AllowedChars = "1234567890";
            this.goY.Location = new System.Drawing.Point(233, 617);
            this.goY.MaxLength = 4;
            this.goY.Name = "goY";
            this.goY.Size = new System.Drawing.Size(32, 20);
            this.goY.TabIndex = 7;
            // 
            // goX
            // 
            this.goX.AllowedChars = "1234567890";
            this.goX.Location = new System.Drawing.Point(174, 617);
            this.goX.MaxLength = 4;
            this.goX.Name = "goX";
            this.goX.Size = new System.Drawing.Size(32, 20);
            this.goX.TabIndex = 5;
            // 
            // scaleSlider
            // 
            this.scaleSlider.Location = new System.Drawing.Point(452, 617);
            this.scaleSlider.DataSource = Scaling_Extensions.Values(); 
            this.scaleSlider.Name = "scaleSlider";
            this.scaleSlider.Size = new System.Drawing.Size(100, 22);
            this.scaleSlider.TabIndex = 10;
            this.scaleSlider.TabStop = false;
            //this.scaleSlider.SelectedValueChanged += new EventHandler(
            // (a, b) => { mapDisplay.MapScale= (Scaling)scaleSlider.SelectedValue;
            //});
            this.scaleSlider.SelectedValueChanged += new EventHandler(scaleSlider_SliderMoveComplete);


            // 
            // ySlider
            // 
            this.ySlider.Location = new System.Drawing.Point(558, 30);
            this.ySlider.MaximumSize = new System.Drawing.Size(22, 1000);
            this.ySlider.MinimumSize = new System.Drawing.Size(22, 100);
            this.ySlider.Name = "ySlider";
            this.ySlider.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.ySlider.Size = new System.Drawing.Size(22, 540);
            this.ySlider.SmallChange = 5;
            this.ySlider.TabIndex = 0;
            this.ySlider.TabStop = false;
            this.ySlider.ValueChanged += new System.EventHandler(this.Slider_ValueChanged);
            this.ySlider.SliderMoveComplete += new System.EventHandler(this.Slider_SliderMoveComplete);
            // 
            // xSlider
            // 
            this.xSlider.Location = new System.Drawing.Point(12, 576);
            this.xSlider.MaximumSize = new System.Drawing.Size(1024, 22);
            this.xSlider.MinimumSize = new System.Drawing.Size(100, 22);
            this.xSlider.Name = "xSlider";
            this.xSlider.Size = new System.Drawing.Size(540, 22);
            this.xSlider.SmallChange = 5;
            this.xSlider.TabIndex = 1;
            this.xSlider.TabStop = false;
            this.xSlider.ValueChanged += new System.EventHandler(this.Slider_ValueChanged);
            this.xSlider.SliderMoveComplete += new System.EventHandler(this.Slider_SliderMoveComplete);
            // 
            // mapDisplay
            // 
            this.mapDisplay.Location = new System.Drawing.Point(12, 30);
            this.mapDisplay.MapScale = Region_Editor.Scaling.ScaleP30;
            this.mapDisplay.Name = "mapDisplay";
            this.mapDisplay.Size = new System.Drawing.Size(540, 540);
            this.mapDisplay.TabIndex = 6;
            this.mapDisplay.TabStop = false;
            this.mapDisplay.HoverCoordinatedChanged += new System.EventHandler(this.mapDisplay_HoverCoordinatedChanged);
            this.mapDisplay.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.mapDisplay_MouseWheel);




            // 
            // goButton
            // 
            this.heightView.Location = new System.Drawing.Point(900, 725);
            this.heightView.Name = "heightView";
           
            this.heightView.TabIndex = 8;
            this.heightView.Text = "Show Height-&Y";
            this.heightView.UseVisualStyleBackColor = true;
            this.heightView.Click += this.invalidate_map;

      this.heightLines.Location = new System.Drawing.Point(800, 725);
      this.heightLines.Name = "heightLines";
      this.heightLines.Size = new System.Drawing.Size(90, 23);
      this.heightLines.TabIndex = 8;
      this.heightLines.Text = "Height Lines-&U";
      this.heightLines.UseVisualStyleBackColor = true;
      this.heightLines.Click += invalidate_map;

      this.foldLines.Location = new System.Drawing.Point(700, 725);
      this.foldLines.Name = "foldLines";
      this.foldLines.Size = new System.Drawing.Size(90, 23);
      this.foldLines.TabIndex = 8;
      this.foldLines.Text = "Fold Lines-&U";
      this.foldLines.UseVisualStyleBackColor = true;
      this.foldLines.Click += invalidate_map;

      this.copyTile.Location = new System.Drawing.Point(100, 650);
            this.copyTile.Name = "copytile";
            this.copyTile.Size = new System.Drawing.Size(90, 23);
            this.copyTile.TabIndex = 8;
            this.copyTile.Text = "Copy Tile-&C";
            this.copyTile.UseVisualStyleBackColor = true;
            this.copyTile.Click += new System.EventHandler(this.copyTile_Click);

            this.fillTile.Location = new System.Drawing.Point(100, 675);
            this.fillTile.Name = "filltile";
            this.fillTile.Size = new System.Drawing.Size(90, 23);
            this.fillTile.TabIndex = 8;
            this.fillTile.Text = "Fill Area-&V";
            this.fillTile.UseVisualStyleBackColor = true;
            this.fillTile.Click += new System.EventHandler(this.fillTile_Click);



      this.idL.Location = new System.Drawing.Point(200, 650);
            this.idL.Size = new System.Drawing.Size(80, 23);
            this.idL.CausesValidation = true;
            this.idL.Validating += new System.ComponentModel.CancelEventHandler(this.idL_validating);

            Cache cache = new Cache(Scaling.ScaleP30);

            //this.idL.
            this.idlTile.Location = new System.Drawing.Point(200, 670);
            this.idlTile.Size = new System.Drawing.Size(30, 30);
            this.idlTile.Image = cache.GetTile(0);
            this.idlTile.Text = "0";

            this.idH.Location = new System.Drawing.Point(290, 650);
            this.idH.Size = new System.Drawing.Size(80, 23);
            this.idH.CausesValidation = true;
            this.idH.Validating += new System.ComponentModel.CancelEventHandler(this.idH_validating);

            this.idhTile.Location = new System.Drawing.Point(290, 670);
            this.idhTile.Size = new System.Drawing.Size(30, 30);
            this.idhTile.Image = cache.GetTile(0);
            this.idhTile.Text = "0";

      this.copyHeight.Location = new System.Drawing.Point(100, 700);
      this.copyHeight.Name = "copytile";
      this.copyHeight.Size = new System.Drawing.Size(90, 23);
      this.copyHeight.TabIndex = 8;
      this.copyHeight.Text = "Copy Height-&O";
      this.copyHeight.UseVisualStyleBackColor = true;
      this.copyHeight.Click += new System.EventHandler(this.copyHeight_Click);

      this.fillHeight.Location = new System.Drawing.Point(100, 725);
      this.fillHeight.Name = "filltile";
      this.fillHeight.Size = new System.Drawing.Size(90, 23);
      this.fillHeight.TabIndex = 8;
      this.fillHeight.Text = "Fill Height-&P";
      this.fillHeight.UseVisualStyleBackColor = true;
      this.fillHeight.Click += new System.EventHandler(this.fillHeight_Click);

      this.heightL.Location = new System.Drawing.Point(200, 700);
      this.heightL.Size = new System.Drawing.Size(80, 23);
      this.heightL.CausesValidation = true;
      this.heightL.Validating += new System.ComponentModel.CancelEventHandler(this.heightL_validating);

      this.heightH.Location = new System.Drawing.Point(290, 700);
      this.heightH.Size = new System.Drawing.Size(80, 23);
      this.heightH.CausesValidation = true;
      this.heightH.Validating += new System.ComponentModel.CancelEventHandler(this.heightH_validating);

      this.heightS.Location = new System.Drawing.Point(200, 725);
      this.heightS.Size = new System.Drawing.Size(80, 23);
      this.heightS.CausesValidation = true;
      this.heightS.Validating += new System.ComponentModel.CancelEventHandler(this.heightS_validating);

      this.copyArea.Location = new System.Drawing.Point(380, 650);
            this.copyArea.Name = "copyarea";
            this.copyArea.Size = new System.Drawing.Size(80, 23);
            this.copyArea.TabIndex = 8;
            this.copyArea.Text = "Copy Area";
            this.copyArea.UseVisualStyleBackColor = true;
            this.copyArea.Click += new System.EventHandler(this.copyArea_Click);

            this.pasteArea.Location = new System.Drawing.Point(380, 675);
            this.pasteArea.Name = "pastearea";
            this.pasteArea.Size = new System.Drawing.Size(80, 23);
            this.pasteArea.TabIndex = 8;
            this.pasteArea.Text = "Paste Area";
            this.pasteArea.UseVisualStyleBackColor = true;
            this.pasteArea.Click += new System.EventHandler(this.pasteArea_Click);

      this.genSea.Location = new System.Drawing.Point(380, 725);
      this.genSea.Name = "gensea";
      this.genSea.Size = new System.Drawing.Size(80, 23);
      this.genSea.TabIndex = 8;
      this.genSea.Text = "Gen Sea-&G";
      this.genSea.UseVisualStyleBackColor = true;
      this.genSea.Click += new System.EventHandler(this.genSea_Click); 



      this.up.Location = new System.Drawing.Point(470, 650);
            this.up.Name = "uparea";
            this.up.Size = new System.Drawing.Size(80, 23);
            this.up.TabIndex = 8;
            this.up.Text = "Up Area-&Q";
            this.up.UseVisualStyleBackColor = true;
            this.up.Click += new System.EventHandler(this.up_Click);

            this.down.Location = new System.Drawing.Point(470, 675);
            this.down.Name = "downarea";
            this.down.Size = new System.Drawing.Size(80, 23);
            this.down.TabIndex = 8;
            this.down.Text = "Down Area-&A";
            this.down.UseVisualStyleBackColor = true;
            this.down.Click += new System.EventHandler(this.down_Click);


            this.step.Location = new System.Drawing.Point(470, 700);
            this.step.Size = new System.Drawing.Size(80, 23);
            this.step.Text = "1";
            this.step.CausesValidation = true;
            this.step.Validating += new System.ComponentModel.CancelEventHandler(this.step_validating);

            this.flatten.Location = new System.Drawing.Point(470, 725);
            this.flatten.Name = "flatten";
            this.flatten.Size = new System.Drawing.Size(80, 23);
            this.flatten.TabIndex = 8;
            this.flatten.Text = "Flatten Area-&F";
            this.flatten.UseVisualStyleBackColor = true;
            this.flatten.Click += new System.EventHandler(this.flatten_Click);

      this.showRegions.Location = new System.Drawing.Point(600, 725);
      this.showRegions.AutoCheck = true;
      this.showRegions.Checked = true;
      this.showRegions.Name = "showRegions";
      this.showRegions.Text = "Show Regions";
      this.showRegions.Click += invalidate_map;

            this.undoArea.Location = new System.Drawing.Point(5, 725); //xxx
            this.undoArea.Name = "undo";
            this.undoArea.Size = new System.Drawing.Size(90, 23);
            this.undoArea.TabIndex = 8;
            this.undoArea.Text = "Undo Area-&Z";
            this.undoArea.UseVisualStyleBackColor = true;
            this.undoArea.Click += new System.EventHandler(this.undoArea_Click);

            this.saveMap.Location = new System.Drawing.Point(5, 700);
            this.saveMap.Name = "savemap";
            this.saveMap.Size = new System.Drawing.Size(90, 23);
            this.saveMap.TabIndex = 8;
            this.saveMap.Text = "Save Map";
            this.saveMap.UseVisualStyleBackColor = true;
            this.saveMap.Click += new System.EventHandler(this.savemap_Click);


            // 
            // RegionEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1008, 750);
            this.Controls.Add(this.clearFacet);
            this.Controls.Add(this.goButton);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.goY);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.goX);
            this.Controls.Add(this.modifySpawn);
      this.Controls.Add(this.moveUp);
      tooltip.SetToolTip(moveUp, "move region up");

      this.Controls.Add(this.moveDown);
      tooltip.SetToolTip(moveDown, "move region down");

            this.Controls.Add(this.areaModify);
            this.Controls.Add(this.removeArea);
            this.Controls.Add(this.addArea);
            this.Controls.Add(this.addSubRegion);
            this.Controls.Add(this.removeSpawn);
            this.Controls.Add(this.addSpawn);
            this.Controls.Add(this.removeRegion);
            this.Controls.Add(this.modifyRegion);
            this.Controls.Add(this.newRegion);
            this.Controls.Add(this.facetView);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.scaleSlider);
            this.Controls.Add(this.ySlider);
            this.Controls.Add(this.xSlider);
            this.Controls.Add(this.locationLabel);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.mapDisplay);
            this.Controls.Add(this.renderProgress);
            this.Controls.Add(this.ShowMapButton);
            this.Controls.Add(this.facetList);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);

            this.Controls.Add(this.heightView);
      this.Controls.Add(this.heightLines);
      this.Controls.Add(this.foldLines);

      this.Controls.Add(this.copyTile);
            this.Controls.Add(this.fillTile);


      this.Controls.Add(this.idL);
      tooltip.SetToolTip(idL, "ID low");
      this.Controls.Add(this.idlTile);

            this.Controls.Add(this.idH);
      tooltip.SetToolTip(idH, "ID height");
      this.Controls.Add(this.idhTile);

      this.Controls.Add(this.copyHeight);
      this.Controls.Add(this.fillHeight);

      this.Controls.Add(this.heightL);
      this.Controls.Add(this.heightH);
      this.Controls.Add(this.heightS);
      tooltip.SetToolTip(heightL, "Heigth/Z low");
      tooltip.SetToolTip(heightH, "Height/Z high");
      tooltip.SetToolTip(heightS, "Height/Z step, max diff .between locations (including borders)");

      this.Controls.Add(this.copyArea);
            this.Controls.Add(this.pasteArea);
      this.Controls.Add(this.genSea);

      tooltip.SetToolTip(genSea, "generate the land <> sea undeep water border by pushing the see out within the selection");

      this.Controls.Add(this.up);
            this.Controls.Add(this.down);
            this.Controls.Add(this.step);
      tooltip.SetToolTip(heightL, "up/down increment");
      this.Controls.Add(this.flatten);

      this.Controls.Add(this.showRegions);

      this.Controls.Add(this.undoArea);
            this.Controls.Add(this.saveMap);


            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RegionEditor";
            this.Text = "Region Editor v2.0";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.RegionEditor_FormClosing);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mapDisplay)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

      this.KeyPreview = true;
      //this.KeyUp+= Handle_KeyUp;
      //this.KeyDown+=Handle_KeyDown;
      //this.KeyPress += Handle_KeyPress;

         //   void HandleTreeViewCancelEventHandler(object sender, System.Windows.Forms.TreeViewCancelEventArgs e) {
         //   }
        }









    #endregion

    private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mULFilePathToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox facetList;
        private System.Windows.Forms.Button ShowMapButton;
        private System.Windows.Forms.ProgressBar renderProgress;
        private MapDisplay mapDisplay;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label locationLabel;
        private Slider xSlider;
        private Slider ySlider;
        private System.Windows.Forms.ComboBox scaleSlider;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ToolStripMenuItem regionsxmlLocationToolStripMenuItem;
        private System.Windows.Forms.TreeView facetView;
        private System.Windows.Forms.Button newRegion;
        private System.Windows.Forms.Button modifyRegion;
        private System.Windows.Forms.Button removeRegion;
        private System.Windows.Forms.Button addSpawn;
        private System.Windows.Forms.Button removeSpawn;
    private System.Windows.Forms.Button addSubRegion;
    private System.Windows.Forms.Button moveUp;
    private System.Windows.Forms.Button moveDown;
        private System.Windows.Forms.Button addArea;
        private System.Windows.Forms.Button removeArea;
        private System.Windows.Forms.Button areaModify;
        private System.Windows.Forms.Button modifySpawn;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem reloadRegionsFromFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveRegionsToFileToolStripMenuItem;
        private FilteredTextBox goX;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private FilteredTextBox goY;
        private System.Windows.Forms.Button goButton;
        private System.Windows.Forms.Button clearFacet;
        private System.Windows.Forms.ToolStripMenuItem optionsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem compatible;

        private System.Windows.Forms.CheckBox heightView;
    private System.Windows.Forms.CheckBox heightLines;
    private System.Windows.Forms.CheckBox foldLines;
    private System.Windows.Forms.Button copyTile;
        private System.Windows.Forms.Button fillTile;

        private FilteredTextBox idL;
        private System.Windows.Forms.Label idlTile;

        private FilteredTextBox idH;
        private System.Windows.Forms.Label idhTile;

    private System.Windows.Forms.Button copyHeight;
    private System.Windows.Forms.Button fillHeight;
    private FilteredTextBox heightL;
    private FilteredTextBox heightH;
    private FilteredTextBox heightS;


    private System.Windows.Forms.Button copyArea;
        private System.Windows.Forms.Button pasteArea;
    private System.Windows.Forms.Button genSea;
    private System.Windows.Forms.Button up;
        private System.Windows.Forms.Button down;
        private FilteredTextBox step;
        private System.Windows.Forms.Button flatten;

        private System.Windows.Forms.Button undoArea;
        private System.Windows.Forms.Button saveMap;

    private System.Windows.Forms.CheckBox showRegions;


    }
}

