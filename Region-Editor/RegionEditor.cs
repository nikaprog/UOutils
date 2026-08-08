using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Ultima;

namespace Region_Editor {
  public partial class RegionEditor: Form {
    private Bitmap[] RenderedMaps = new Bitmap[6] { null, null, null, null, null, null };
    private Facet facet = null;
    private bool ChangesMade = false;

    public RegionEditor() {
      InitializeComponent();

      // Load Paramters and Regions
      Parameters.LoadParameters();
      Regions.LoadRegions();

      mapDisplay.MapScale = Scaling.ScaleP30;
      mapDisplay.Refresh();

      // Load Prerendered Maps
      for (int map = 0; map < 6; map++)
        if (File.Exists(String.Format("Map{0}.bmp", map)))
          RenderedMaps[map] = (Bitmap)Bitmap.FromFile(String.Format("Map{0}.bmp", map));

      // Initialize the Facet
      facetList.SelectedIndex = 0;

      Version v = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;

      Text = String.Format("Region Editor {0}", v);


    }

    private void RegionEditor_FormClosing(object sender, FormClosingEventArgs e) {
      Parameters.SaveParameters();

      if (ChangesMade) {
        DialogResult result = MessageBox.Show("Changes were made to the regions.  Would you like to save the changes before closing?", "Save Changes", MessageBoxButtons.YesNo);

        if (result == System.Windows.Forms.DialogResult.Yes)
          Regions.SaveRegions();
      }
    }

    #region Menu Handlers

    private void mULFilePathToolStripMenuItem_Click(object sender, EventArgs e) {
      FolderBrowserDialog dialog = new FolderBrowserDialog();
      dialog.SelectedPath = Parameters.MulPath;
      //dialog.ShowDialog(this);
      if (dialog.ShowDialog(this) == DialogResult.OK) {
        Parameters.MulPath = dialog.SelectedPath;
        InitializeDisplay(); // Reset the map and regions
      }
    }

    private void regionsxmlLocationToolStripMenuItem_Click(object sender, EventArgs e) {
      OpenFileDialog dialog = new OpenFileDialog();
      dialog.FileName = Parameters.RegionsFile;
      //dialog.ShowDialog(this);
      if (dialog.ShowDialog(this) == DialogResult.OK) {
        Parameters.RegionsFile = dialog.FileName;
        Regions.LoadRegions();
        InitializeDisplay(); // Reset the map and regions
      }
    }

    private void reloadRegionsFromFileToolStripMenuItem_Click(object sender, EventArgs e) {
      Regions.LoadRegions();
      ChangesMade = false;
      InitializeDisplay(); // Reset the map and regions
    }

    private void saveRegionsToFileToolStripMenuItem_Click(object sender, EventArgs e) {
      Regions.SaveRegions();
      ChangesMade = false;
      MessageBox.Show("Save complete!");
    }

    #endregion

    #region Facet and Map Handlers

    private void compatible_CheckedChanged(object sender, EventArgs e) {
      Parameters.Compatibility = compatible.Checked;
      InitializeDisplay();
    }

    private void facetList_SelectedIndexChanged(object sender, EventArgs e) {
      InitializeDisplay(); // Reset the map and regions
    }

    private void mapDisplay_HoverCoordinatedChanged(object sender, EventArgs e) {
      locationLabel.Text = String.Format("{0}, {1}", mapDisplay.Hover_Coordinate.X, mapDisplay.Hover_Coordinate.Y);
      mapDisplay.Focus();
      ySlider.Value = mapDisplay.Upper_Coordinate.Y;
      xSlider.Value = mapDisplay.Upper_Coordinate.X;
    }

    private void mapDisplay_MouseWheel(object sender, System.Windows.Forms.MouseEventArgs e) {
      //e.Delta
      // (System.Windows.Input.Keyboard.GetKeyStates(System.Windows.Input.Key.Return) & KeyStates.Down)


      if ((Control.ModifierKeys & Keys.Control) != 0) {
        //  Console.WriteLine("w {0} {1} {2}", e.X, e.Y, e.Delta);

        if (e.Delta > 0) mapDisplay.Zoom(e.X, e.Y, mapDisplay.MapScale.Next());
        if (e.Delta < 0) mapDisplay.Zoom(e.X, e.Y, mapDisplay.MapScale.Prev());
        Console.WriteLine("scale {0} {1}", mapDisplay.MapScale, (int)mapDisplay.MapScale);
        scaleSlider.SelectedItem = (int)mapDisplay.MapScale;
        return;
        //  Console.WriteLine("{0}", Control.MousePosition.X);
      }
      if ((Control.ModifierKeys & Keys.Shift) != 0) {
        var p = mapDisplay.Upper_Coordinate;
        p.Y += e.Delta;
        mapDisplay.Upper_Coordinate = p;
        mapDisplay.Invalidate();
        return;
      }

      var q = mapDisplay.Upper_Coordinate;
      q.X += e.Delta;
      mapDisplay.Upper_Coordinate = q;
      mapDisplay.Invalidate();
      return;


    }


    private void Slider_ValueChanged(object sender, EventArgs e) {
      locationLabel.Text = String.Format("{0}, {1}", xSlider.Value, ySlider.Value);
    }

    private void Slider_SliderMoveComplete(object sender, EventArgs e) {
      int x = xSlider.Value;
      int y = ySlider.Value;
      int TileWidth = mapDisplay.TileWidth;
      if (x > xSlider.Maximum - TileWidth)
        x = xSlider.Maximum - TileWidth;

      if (y > ySlider.Maximum - TileWidth)
        y = ySlider.Maximum - TileWidth;

      mapDisplay.Upper_Coordinate = new Point(x, y);
      locationLabel.Text = String.Format("{0}, {1}", x, y);
    }

    private void scaleSlider_SliderMoveComplete(object sender, EventArgs e) {

      //mapDisplay()
      //mapDisplay.MapScale = (Scaling)scaleSlider.Value;
      if (mapDisplay == null) { Console.WriteLine("123: mapDisplay==null"); return; }
      if (scaleSlider == null) { Console.WriteLine("123: scaleSlider==null"); return; }
      Console.WriteLine("x1 {0}", scaleSlider.SelectedItem);
      if (scaleSlider.SelectedItem == null) {
        Console.WriteLine("123: no selection"); return;
      }
      mapDisplay.Zoom(mapDisplay.Width / 2, mapDisplay.Height / 2, (Scaling)scaleSlider.SelectedItem);
      Console.WriteLine("x2");
      if (xSlider == null) { Console.WriteLine("123: xSlider==null"); return; }
      Console.WriteLine("x3");
      xSlider.SmallChange = mapDisplay.TileWidth / 4;
      if (ySlider == null) { Console.WriteLine("123: ySlider==null"); return; }
      Console.WriteLine("x4");
      ySlider.SmallChange = mapDisplay.TileWidth / 4;
      Console.WriteLine("x5");
    }

    private void ShowMapButton_Click(object sender, EventArgs e) {
      try { Application.OpenForms["MapViewer"].Close(); } catch { }

      MapViewer DWM = new MapViewer();

      if (RenderedMaps[facetList.SelectedIndex] == null) {
        TileMatrix matrix = Parameters.CurrentMap.Tiles;
        Cache cache = new Cache();
        cache.Scale = Scaling.ScaleP1;

        Bitmap bmp = new Bitmap(Parameters.CurrentMap.Width, Parameters.CurrentMap.Height);

        renderProgress.Visible = true;
        renderProgress.Value = 0;
        renderProgress.Maximum = bmp.Width;

        for (int x = 0; x < Parameters.CurrentMap.Width; x++) {
          for (int y = 0; y < Parameters.CurrentMap.Height; y++) {
            var c = cache.GetTile(matrix.GetLandTile(x, y).ID).GetPixel(0, 0);
            bmp.SetPixel(x, y, c);
          }

          renderProgress.Increment(1);
        }

        renderProgress.Visible = false;

        bmp.Save(String.Format("Map{0}.bmp", facetList.SelectedIndex));
        RenderedMaps[facetList.SelectedIndex] = bmp;
      }

      if (RenderedMaps[facetList.SelectedIndex] != null) {
        DWM.Editor = this;

        System.Drawing.Size size = new System.Drawing.Size(RenderedMaps[facetList.SelectedIndex].Width, RenderedMaps[facetList.SelectedIndex].Height);

        int reductionPercentage = 100;

        while ((size.Width > Screen.GetWorkingArea(DWM).Width - 100 || size.Height > Screen.GetWorkingArea(DWM).Height - 100) && reductionPercentage > 0) {
          double reduction = (double)reductionPercentage * 0.01;

          size.Width = (int)((double)RenderedMaps[facetList.SelectedIndex].Width * reduction);
          size.Height = (int)((double)RenderedMaps[facetList.SelectedIndex].Height * reduction);

          reductionPercentage -= 1;
        }

        size.Width += 6;
        size.Height += 51;

        DWM.Location = new Point((Screen.PrimaryScreen.WorkingArea.Width - size.Width) / 2, (Screen.PrimaryScreen.WorkingArea.Height - size.Height) / 2);
        DWM.Size = size;

        Bitmap newBMP = new Bitmap(DWM.mapImage.Width, DWM.mapImage.Height);
        Graphics g = Graphics.FromImage(newBMP);
        g.DrawImage(RenderedMaps[facetList.SelectedIndex], 0, 0, DWM.mapImage.Width, DWM.mapImage.Height);
        g.Dispose();

        DWM.mapImage.Image = newBMP;
        DWM.Show();
        DWM.Focus();
        DWM.Select();
      }
    }

    private void goButton_Click(object sender, EventArgs e) {
      int x = -1;
      int y = -1;

      if (goX.Text == "" || goY.Text == "")
        return;

      try { x = Convert.ToInt32(goX.Text); } catch { }

      try { y = Convert.ToInt32(goY.Text); } catch { }

      if (x < 0 || x > xSlider.Maximum) {
        MessageBox.Show(String.Format("X value is out of range.  Please enter an X value in the range of 0 to {0}.", xSlider.Maximum));
        return;
      }

      if (y < 0 || y > ySlider.Maximum) {
        MessageBox.Show(String.Format("Y value is out of range.  Please enter an Y value in the range of 0 to {0}.", ySlider.Maximum));
        return;
      }

      xSlider.Value = x;
      xSlider.InvokeSliderMoveComplete(this, new EventArgs());

      ySlider.Value = y;
      ySlider.InvokeSliderMoveComplete(this, new EventArgs());

      goX.Text = "";
      goY.Text = "";
    }

    #endregion

    void SelectNode(TreeNode node) {
      this.ActiveControl = facetView;
      facetView.SelectedNode = node;
    }

    #region Region Control Handlers
    private void facetView_MouseDown(object sender, MouseEventArgs e) {
      //Console.WriteLine("mousedown {0}", e.Clicks);
      //isDoubleClick = e.Clicks > 1;
      if (e.Button != MouseButtons.Right) return;

      TreeNode node = facetView.GetNodeAt(e.X, e.Y);
      Console.WriteLine("md {0}", node);
      if (node == null) return;
      SelectNode(node);

      RETag tag = (RETag)node.Tag;
      switch (tag.type) {
      case RETag.eTagType.REGION: { // if (facetView.SelectedNode.IsExpanded) {
          mapDisplay.HighlightedRegion.Clear();
          HighlightRegion(tag.region, true);
          break;
        }
      case RETag.eTagType.GOLOCATION: {
          mapDisplay.HighlightedArea = new Rectangle(tag.region.GoLocation.X, tag.region.GoLocation.Y, 1, 1);
          GotoLocation(tag.region.GoLocation.X, tag.region.GoLocation.Y);
          break;
        }
      case RETag.eTagType.ENTRANCE: {
          mapDisplay.HighlightedArea = new Rectangle(tag.region.Entrance.X, tag.region.Entrance.Y, 1, 1);
          GotoLocation(tag.region.Entrance.X, tag.region.Entrance.Y);
          break;
        }
      case RETag.eTagType.AREA: {
          Rectangle area = ((REAreaTag)tag).area.Area;
          mapDisplay.HighlightedArea = area;
          GotoLocation(area.X + area.Width / 2, area.Y + area.Height / 2);
          break;
        }
      case RETag.eTagType.AREAS: {
          mapDisplay.HighlightedRegion.Clear();
          HighlightRegion(tag.region, false);
          break;
        }
      default: {
          Console.WriteLine("cms_clicked show {0}", tag.type); break;
        }
      }
    }

    private void HighlightRegion(Region r, bool recurse) {
      foreach (RegionArea ra in r.Area) {


        mapDisplay.HighlightedRegion.Add(ra.Area);
      }
      if (recurse) {
        foreach (Region rc in r.Regions) {
          HighlightRegion(rc, true);
        }
      }
      Rectangle bounds;
      foreach (Rectangle rh in mapDisplay.HighlightedRegion) {
        if (bounds.Width == 0) bounds = rh;
        else bounds = Rectangle.Union(bounds, rh);
      }
      GotoLocation(bounds.X + bounds.Width / 2, bounds.Y + bounds.Height / 2);
    }

    /*
    private void facetView_DoubleClick(object sender, EventArgs e) {
        if (facetView.SelectedNode != null) {
            //RegionTag tag = (RegionTag)facetView.SelectedNode.Tag;
            RETag tag = (RETag)facetView.SelectedNode.Tag;
            switch (tag.type) {
            case RETag.eTagType.REGION: { // if (facetView.SelectedNode.IsExpanded) {
                    mapDisplay.HighlightedRegion.Clear();
                    HighlightRegion(tag.region, true);
                    break;
                }
            case RETag.eTagType.GOLOCATION: {
                    mapDisplay.HighlightedArea = new Rectangle(tag.region.GoLocation.X, tag.region.GoLocation.Y, 1, 1);
                    GotoLocation(tag.region.GoLocation.X, tag.region.GoLocation.Y);
                    break;
                }
            case RETag.eTagType.ENTRANCE: {
                    mapDisplay.HighlightedArea = new Rectangle(tag.region.Entrance.X, tag.region.Entrance.Y, 1, 1);
                    GotoLocation(tag.region.Entrance.X, tag.region.Entrance.Y);
                    break;
                }
            case RETag.eTagType.AREA: {
                    Rectangle area = ((REAreaTag)tag).area.Area;
                    mapDisplay.HighlightedArea = area;
                    //int TileWidth = mapDisplay.TileWidth;
                    //bool center = mapDisplay.HighlightedArea.Width < mapDisplay.TileWidth && mapDisplay.HighlightedArea.Height < mapDisplay.TileWidth;
                    //
                    Console.WriteLine("area {0}", area);
                    GotoLocation(area.X + area.Width / 2, area.Y + area.Height / 2);
                    break;
                }
            case RETag.eTagType.AREAS: {
                    mapDisplay.HighlightedRegion.Clear();
                    HighlightRegion(tag.region, false);
                    break;
                }
            }


        }
    }
    */
    /*
    private void FindRegionRecursivly(TreeNode oParentNode) {
        foreach (TreeNode oSubNode in oParentNode.Nodes) {
            RegionTag tag = (RegionTag)oSubNode.Tag;
            Region r = tag.Parent;

            if (r != null) {
                foreach (RegionArea ra in r.Area) {
                    mapDisplay.HighlightedRegion.Add(ra.Area);
                }

                foreach (Region rg in r.Regions) {
                    foreach (RegionArea ra in rg.Area) {
                        mapDisplay.HighlightedRegion.Add(ra.Area);
                    }
                }

                GotoLocation(r.GoLocation.X, r.GoLocation.Y);

                return;
            }

            FindRegionRecursivly(oSubNode);
        }
    }
    */
    private void facetView_AfterSelect(object sender, TreeViewEventArgs e) {
      if (facetView.SelectedNode != null) {
        RETag tag = (RETag)facetView.SelectedNode.Tag;
        Region r = tag.region;

        addSubRegion.Enabled = true;
        modifyRegion.Enabled = true;
        removeRegion.Enabled = true;
        addSpawn.Enabled = true;
        addArea.Enabled = true;
        modifySpawn.Enabled = false;
        removeSpawn.Enabled = false;
        removeArea.Enabled = false;
        areaModify.Enabled = false;


        switch (tag.type) {
        case RETag.eTagType.SPAWN: {
            modifySpawn.Enabled = true;
            removeSpawn.Enabled = true;
            break;
          }
        case RETag.eTagType.AREA: {
            removeArea.Enabled = true;
            areaModify.Enabled = true;
            break;
          }
        }
      }

    }


    #endregion

    #region Button Handlers

    private void newRegion_Click(object sender, EventArgs e) {
      ModifyRegion mr = new ModifyRegion();
      mr.ShowDialog();

      if (mr.Canceled)
        return;

      ChangesMade = true;

      facet.Regions.Add(mr.ModdedRegion);
      TreeNode nn = BuildRegionNode(mr.ModdedRegion);
      facetView.Nodes.Add(nn);

      SelectNode(nn);

    }

    private void addSubRegion_Click(object sender, EventArgs e) {
      TreeNode node = facetView.SelectedNode;
      if (node == null) return;
      RETag tag = (RETag)node.Tag;

      if (tag.type != RETag.eTagType.REGION) return;
      Region r = tag.region;

      ModifyRegion mr = new ModifyRegion();
      mr.ShowDialog();

      if (mr.Canceled)
        return;

      ChangesMade = true;

      r.Regions.Add(mr.ModdedRegion);
      TreeNode nn = BuildRegionNode(mr.ModdedRegion);
      node.Nodes.Add(nn);

      SelectNode(nn);

    }


    //public enum eTagType { REGION, GOLOCATION, ENTRANCE, AREA, AREAS, SPAWNS, SPAWN, RUNENAME, MUSIC, MINZRANGE, 
    //LOGOUTDELAY, GUARDS, SMARTHOUSING, QUESTTYPE, QUESTNOENTRY, QUESTCOMPLETE };
    private TreeNode GetRegionNode(TreeNode node) {
      RETag tag = (RETag)node.Tag;
      switch (tag.type) {
      case RETag.eTagType.REGION: { return node; }
      case RETag.eTagType.GOLOCATION:
      case RETag.eTagType.RUNENAME:
      case RETag.eTagType.GUARDS:
      case RETag.eTagType.SMARTHOUSING:
      case RETag.eTagType.QUESTTYPE:
      case RETag.eTagType.MUSIC:
      case RETag.eTagType.QUESTNOENTRY:
      case RETag.eTagType.QUESTCOMPLETE:
      case RETag.eTagType.MINZRANGE:
      case RETag.eTagType.LOGOUTDELAY:
      case RETag.eTagType.ENTRANCE: {
          return node.Parent;
        }
      }
      return null;
    }


    private void modifyRegion_Click(object sender, EventArgs e) {
      TreeNode node = facetView.SelectedNode;
      if (node == null) return;
      node = GetRegionNode(node);
      if (node == null) return;
      RETag tag = (RETag)node.Tag;
      Region r = tag.region;

      ModifyRegion mr = new ModifyRegion();
      mr.Initialize(r.Dupe());
      mr.ShowDialog();

      if (mr.Canceled)
        return;

      ChangesMade = true;
      mr.UpdateRegion(r, node);

    }

    private void upRegion_click(object sender, EventArgs e) {
      TreeNode node = facetView.SelectedNode;
      SelectNode(null);
      RETag tag = (RETag)node.Tag;
      if (tag.type != RETag.eTagType.REGION) return;
      Region r = tag.region;
      ChangesMade = true;
      Console.WriteLine("up node");
      if (node.Parent == null) {
        Console.WriteLine("region");
        var idx = facet.Regions.IndexOf(r);
        if (idx == 0) return;
        facet.Regions.Remove(r);
        facet.Regions.Insert(idx - 1, r);
        idx = facetView.Nodes.IndexOf(node);
        facetView.Nodes.Remove(node);
        facetView.Nodes.Insert(idx - 1, node);
      } else {
        Console.WriteLine("subregion");
        RETag ptg = (Region_Editor.RETag)node.Parent.Tag;
        Console.WriteLine("sr {0}", ptg);
        var idx = ptg.region.Regions.IndexOf(r);
        Console.WriteLine("sr i{0}", idx);
        if (idx == 0) return;
        ptg.region.Regions.Remove(r);
        Console.WriteLine("sr 1");
        ptg.region.Regions.Insert(idx - 1, r);
        Console.WriteLine("sr 2");
        var pp = node.Parent;
        idx = pp.Nodes.IndexOf(node);
        Console.WriteLine("sr i{0}", idx);
        pp.Nodes.Remove(node);
        Console.WriteLine("sr 3");
        pp.Nodes.Insert(idx - 1, node);
        Console.WriteLine("sr 4");
      }
      SelectNode(node);
    }
    private void downRegion_click(object sender, EventArgs e) {
      TreeNode node = facetView.SelectedNode;
      SelectNode(null);
      RETag tag = (RETag)node.Tag;
      if (tag.type != RETag.eTagType.REGION) return;
      Region r = tag.region;
      ChangesMade = true;
      Console.WriteLine("down node");
      if (node.Parent == null) {
        Console.WriteLine("region");
        var idx = facet.Regions.IndexOf(r);
        if (idx == facet.Regions.Count - 1) return;
        facet.Regions.Remove(r);
        facet.Regions.Insert(idx + 1, r);
        idx = facetView.Nodes.IndexOf(node);
        facetView.Nodes.Remove(node);
        facetView.Nodes.Insert(idx + 1, node);
      } else {
        Console.WriteLine("subregion");
        RETag ptg = (Region_Editor.RETag)node.Parent.Tag;
        var idx = ptg.region.Regions.IndexOf(r);
        if (idx == ptg.region.Regions.Count - 1) return;
        ptg.region.Regions.Remove(r);
        ptg.region.Regions.Insert(idx + 1, r);
        var pp = node.Parent;
        idx = pp.Nodes.IndexOf(node);
        pp.Nodes.Remove(node);
        pp.Nodes.Insert(idx + 1, node);

      }
      SelectNode(node);
    }

    internal void SelectRegions(int x, int y) {
      //facetView.SelectedNode = null;
      TreeNode best = null;
      Console.WriteLine("select {0} {1}", x, y);
      foreach ( var v in facetView.Nodes) {

        TreeNode r=NodeContains(v as TreeNode, x, y);
        if (r != null) best = r;
      }
      Console.WriteLine("best {0}", best);
      //  facetView.SelectedNode = best;
      SelectNode(best);
    }
    TreeNode NodeContains(TreeNode tn,int x, int y) {
      Console.WriteLine("node: {0}", tn);
      TreeNode res = null;
      if (tn == null) return null;
      foreach(var v in tn.Nodes) {

        TreeNode rd = NodeContains(v as TreeNode, x, y);
        if (rd != null) res = rd;
      }
      RETag tag = (RETag)tn.Tag;

      switch(tag.type) {
    //  case RETag.eTagType.REGION:
    //    Region r = tag.region;
    //    Console.WriteLine("region: {0}", r);
    //    foreach (var v in r.Area) if (v.Area.Contains(x, y)) res = tn;
    //    break;
      case RETag.eTagType.AREA: {
          Rectangle area = ((REAreaTag)tag).area.Area;
          Console.WriteLine("area: {0}", area);
          if (area.Contains(x, y)) res = tn;
          break;
        }
      }
      if (res!=null) Console.WriteLine("--Res-- {0}", res);

      return res;
    }

    private void removeRegion_Click(object sender, EventArgs e) {
      DialogResult result = MessageBox.Show("Delete region?", "Confirm Delete", MessageBoxButtons.YesNo);

      if (result != System.Windows.Forms.DialogResult.Yes)
        return;
      TreeNode node = facetView.SelectedNode;
      SelectNode(null);

      if (node == null) return;
      RETag tag = (RETag)node.Tag;
      if (tag.type != RETag.eTagType.REGION) return;
      Region r = tag.region;

      ChangesMade = true;
      Console.WriteLine("removeing node");
      if (node.Parent == null) {
        Console.WriteLine("region");
        facet.Regions.Remove(r);
        facetView.Nodes.Remove(node);
      } else {
        Console.WriteLine("subregion");
        RETag ptg = (Region_Editor.RETag)node.Parent.Tag;
        ptg.region.Regions.Remove(r);
        node.Parent.Nodes.Remove(node);

      }
      Console.WriteLine("done");

    }

    private void addSpawn_Click(object sender, EventArgs e) {

      TreeNode node = facetView.SelectedNode;
      if (node == null) return;
      RETag tag = (RETag)node.Tag;
      if (tag.type != RETag.eTagType.SPAWNS) {
        node = GetRegionNode(node);
        if (node == null) return;
        foreach (TreeNode child in node.Nodes) {
          RETag tg = (RETag)child.Tag;

          if (tg.type == RETag.eTagType.SPAWNS) {
            node = child;
            tag = tg;
            break;
          }
        }
        if (tag.type != RETag.eTagType.SPAWNS) {
          TreeNode tmp = BuildSpawnsNode(tag.region);
          node.Nodes.Add(tmp);
          node = tmp;
          tag = (RETag)node.Tag;
        }
      }




      if (tag.type != RETag.eTagType.REGION && tag.type != RETag.eTagType.SPAWNS) return;

      ModifySpawn ms = new ModifySpawn();
      ms.ShowDialog(this);

      if (ms.Canceled) return;

      Region r = tag.region;
      ChangesMade = true;

      Spawn s = ms.Spawn;
      r.Spawns.Add(s);
      node.Nodes.Add(BuildSpawnNode(r, s));
      SelectNode(node);
    }



    private void modifySpawn_Click(object sender, EventArgs e) {
      TreeNode node = facetView.SelectedNode;
      if (node == null) return;

      RESpawnTag rst = node.Tag as RESpawnTag;
      if (rst == null) return;

      Spawn s = rst.spawn;

      ModifySpawn ms = new ModifySpawn();
      ms.Initialize(s);
      ms.ShowDialog(this);

      if (ms.Canceled)
        return;

      ChangesMade = true;

      s = ms.Spawn;

      //ms.UpdateSpawn(s, node);
      ms.UpdateSpawn(rst.spawn, node);
    }

    private void removeSpawn_Click(object sender, EventArgs e) {
      TreeNode node = facetView.SelectedNode;
      if (node == null) return;
      RESpawnTag rst = node.Tag as RESpawnTag;
      if (rst == null) return;

      DialogResult result = MessageBox.Show("Delete spawn?", "Confirm Delete", MessageBoxButtons.YesNo);

      if (result != System.Windows.Forms.DialogResult.Yes)
        return;

      SelectNode(null);
      rst.region.Spawns.Remove(rst.spawn);
      node.Parent.Nodes.Remove(node);

    }



    private void addArea_Click(object sender, EventArgs e) {
      TreeNode node = facetView.SelectedNode;
      if (node == null) return;
      RETag tag = (RETag)node.Tag;
      if (tag.type != RETag.eTagType.AREAS) {
        node = GetRegionNode(node);
        if (node == null) return;
        foreach (TreeNode child in node.Nodes) {
          RETag tg = (RETag)child.Tag;

          if (tg.type == RETag.eTagType.AREAS) {
            node = child;
            tag = tg;
            break;
          }
        }
        if (tag.type != RETag.eTagType.AREAS) {
          TreeNode tmp = BuildAreasNode(tag.region);
          node.Nodes.Add(tmp);
          node = tmp;
          tag = (RETag)node.Tag;
        }
      }

      Rectangle rect = mapDisplay.HighlightedArea;
      int zMin = 9999;

      if (rect.Width <= 0) {
        ModifyArea sa = new ModifyArea();
        sa.Initialize(xSlider.Maximum, ySlider.Maximum);
        sa.ShowDialog();

        if (sa.Canceled)
          return;

        rect = sa.Area;
        zMin = sa.zMin;
      }

      Region r = tag.region;

      foreach (RegionArea area in r.Area) {
        if (area.Area.X == rect.X &&
            area.Area.Y == rect.Y &&
            area.Area.Width == rect.Width &&
            area.Area.Height == rect.Height)
          return;
      }

      ChangesMade = true;

      RegionArea newArea = new RegionArea(rect, zMin);
      r.Area.Add(newArea);
      node.Nodes.Add(BuildAreaNode(r, newArea));
      SelectNode(node);

    }



    private void removeArea_Click(object sender, EventArgs e) {
      TreeNode node = facetView.SelectedNode;
      if (node == null) return;
      REAreaTag tag = (REAreaTag)node.Tag;
      if (tag.type != RETag.eTagType.AREA) return;

      DialogResult result = MessageBox.Show("Delete area?", "Confirm Delete", MessageBoxButtons.YesNo);

      if (result != System.Windows.Forms.DialogResult.Yes)
        return;


      SelectNode(null);
      node.Parent.Nodes.Remove(node);
      tag.region.Area.Remove(tag.area);

    }

    private void areaModify_Click(object sender, EventArgs e) {
      TreeNode node = facetView.SelectedNode;
      if (node == null) return;
      REAreaTag tag = (node.Tag) as REAreaTag;
      //if (tag==null) Console.WriteLine("trying to modify non area {0}", node.Tag);
      if (tag == null) return;

      RegionArea ra = tag.area;

      ModifyArea sa = new ModifyArea();
      sa.Initialize(xSlider.Maximum, ySlider.Maximum, ra.Area, ra.ZMin);
      sa.ShowDialog(this);

      if (sa.Canceled)
        return;
      ChangesMade = true;
      sa.UpdateArea(ra, node);
      this.ActiveControl = facetView;
      SelectNode(node);

    }

    private void clearFacet_Click(object sender, EventArgs e) {
      DialogResult result = MessageBox.Show("This option will remove every region from the current facet.  Are you sure you want to perform this action?", "Remove Facet Regions", MessageBoxButtons.YesNo);

      if (result == DialogResult.No)
        return;

      ChangesMade = true;

      facet.Regions = new List<Region>();
      SelectNode(null);

      facetView.Nodes.Clear();
    }
    /*
    private void FindRegionNode(ref Region region, ref TreeNode node) {
        RETag tag = new RETag();

        FindRegionNode(ref region, ref node, true, false, ref tag);
    }

    private void FindRegionNode(ref Region region, ref TreeNode node, bool parent) {
        RETag tag = new RETag();

        FindRegionNode(ref region, ref node, parent, false, ref tag);
    }

    private void FindRegionNode(ref Region region, ref TreeNode node, bool parent, bool allowNullRegion, ref RETag tag) {
        if (facetView.SelectedNode == null)
            return;

        region = null;
        node = facetView.SelectedNode;

        bool done = false;

        while (node != null && region == null && !done) {
            tag = (RETag)node.Tag;

            if (tag.type == RETag.eTagType.REGION) {
                if (parent)
                    region = tag.Parent;
                else
                    region = tag.OwnRegion;

                if (allowNullRegion)
                    done = true;
            } else
                node = node.Parent;
        }
    }
    */
    #endregion

    #region Private Routines

    private void InitializeDisplay() {
      switch (facetList.SelectedIndex) {
      case 0:
        Parameters.CurrentMap = Parameters.MyFelucca;
        break;
      case 1:
        Parameters.CurrentMap = Parameters.MyTrammel;
        break;
      case 2:
        Parameters.CurrentMap = Map.Ilshenar;
        break;
      case 3:
        Parameters.CurrentMap = Map.Malas;
        break;
      case 4:
        Parameters.CurrentMap = Map.Tokuno;
        break;
      case 5:
        Parameters.CurrentMap = Map.TerMur;
        break;
      }

      mapDisplay.Upper_Coordinate = new Point(0, 0);

      xSlider.Value = 0;
      ySlider.Value = 0;
      xSlider.Maximum = Parameters.CurrentMap.Width;
      ySlider.Maximum = Parameters.CurrentMap.Height;

      facet = Regions.Facets[facetList.SelectedIndex];
      Parameters.CurrentFacet = facet;
      BuildRegions();
    }

    private void ResetButtons() {
      addSubRegion.Enabled = false;
      modifyRegion.Enabled = false;
      removeRegion.Enabled = false;
      addSpawn.Enabled = false;
      modifySpawn.Enabled = false;
      removeSpawn.Enabled = false;
      addArea.Enabled = false;
      removeArea.Enabled = false;
      areaModify.Enabled = false;
    }

    #endregion

    #region Public Routines

    public void ForceRender(MapViewer viewer) {
      Select();
      viewer.Close();
      RenderedMaps[facetList.SelectedIndex] = null;
      ShowMapButton_Click(this, new EventArgs());
    }

    public void GotoLocation(int x, int y) {
      GotoLocation(x, y, true);
    }

    public void GotoLocation(int x, int y, bool center) {
      int displayX = x - (center ? (mapDisplay.TileWidth / 2) : 0);
      int displayY = y - (center ? (mapDisplay.TileWidth / 2) : 0);

      if (displayX < 0)
        displayX = 0;

      if (displayY < 0)
        displayY = 0;

      Select();

      mapDisplay.Upper_Coordinate = new Point(displayX, displayY);

      xSlider.Value = displayX;
      ySlider.Value = displayY;
    }

    #endregion

    #region Region Display
    private TreeNode BuildRegionNode(Region region) {
      //Console.WriteLine("brn0 {0}",region);
      TreeNode node = new TreeNode("Region") {
        Tag = new RETag(RETag.eTagType.REGION, region)
      };
      //Console.WriteLine("brn1");
      ModifyRegion mr = new ModifyRegion();
      //Console.WriteLine("brn2");
      mr.Initialize(region);
      //Console.WriteLine("brn3");
      mr.UpdateRegion(region, node);
      //Console.WriteLine("brn4");
      return node;
    }
    private TreeNode BuildSpawnsNode(Region region) {
      TreeNode node = new TreeNode("spawns") {
        Tag = new RETag(RETag.eTagType.SPAWNS, region)
      };
      return node;
    }
    private TreeNode BuildSpawnNode(Region region, Spawn s) {
      TreeNode node = new TreeNode("spawn") {

        Tag = new RESpawnTag(region, s)
      };

      ModifySpawn ms = new ModifySpawn();
      ms.Initialize(s);
      ms.UpdateSpawn(s, node);
      return node;
    }
    private TreeNode BuildAreasNode(Region region) {
      TreeNode node = new TreeNode("Areas") {
        Tag = new RETag(RETag.eTagType.AREAS, region)
      };
      return node;
    }

    private TreeNode BuildAreaNode(Region region, RegionArea newArea) {


      TreeNode node = new TreeNode("area") {
        Tag = new REAreaTag(region, newArea)
      };
      ModifyArea ma = new ModifyArea();
      ma.Initialize(xSlider.Maximum, ySlider.Maximum, newArea.Area, newArea.ZMin);
      ma.UpdateArea(newArea, node);
      return node;
    }

    private TreeNode BuildFullRegionNode(Region r) {
      //Console.WriteLine("bfrn0");
      TreeNode rn = BuildRegionNode(r);
      if (r.Area.Count > 0) {
        TreeNode cn = BuildAreasNode(r);
        foreach (RegionArea ra in r.Area) {
          cn.Nodes.Add(BuildAreaNode(r, ra));
        }
        rn.Nodes.Add(cn);
      }
      if (r.Spawns.Count > 0) {
        TreeNode cn = BuildSpawnsNode(r);
        foreach (Spawn sp in r.Spawns) {
          cn.Nodes.Add(BuildSpawnNode(r, sp));
        }
        rn.Nodes.Add(cn);

      }
      if (r.Regions.Count > 0) {
        foreach (Region sp in r.Regions) {
          rn.Nodes.Add(BuildFullRegionNode(sp));
        }
      }
      return rn;
    }

    private void BuildRegions() {
      facetView.BeginUpdate();
      SelectNode(null);
      facetView.Nodes.Clear();
      for (int x = 0; x < facet.Regions.Count; x++) {
        // Console.WriteLine(x);
        facetView.Nodes.Add(BuildFullRegionNode(facet.Regions[x]));
        //  Console.WriteLine(x);
      }
      facetView.EndUpdate();
    }


    /*
    private void RebuildRegionList2() {
        facetView.Nodes.Clear();

        for (int x = 0; x < facet.Regions.Count; x++) {
            Region r = facet.Regions[x];

            TreeNode parentNode = new TreeNode(String.Format("{0}{1}{2}", r.Name, (r.Priority != 9999 ? String.Format(", Priority : {0}", r.Priority) : ""),
                (r.Type != null ? String.Format(", [{0}]", r.Type) : "")));
            parentNode.Tag = new RegionTag(null, "regionnode", x, r);

            BuildRegionNode2(r, ref parentNode);

            facetView.Nodes.Add(parentNode);
        }
    }*/
    /*
    private void BuildRegionNode2(Region r, ref TreeNode parentNode) {
        TreeNode childNode = null;

        if (r.RuneName != null) {
            childNode = new TreeNode(String.Format("Rune Name = \"{0}\"", r.RuneName));
            childNode.Tag = new RegionTag(r, "runename");
            parentNode.Nodes.Add(childNode);
        }

        if (r.GoLocation.X != 9999) {
            childNode = new TreeNode(String.Format("Go Location : ({0}, {1}, {2})", r.GoLocation.X, r.GoLocation.Y, r.GoLocationZ));
            childNode.Tag = new RegionTag(r, "golocation");
            parentNode.Nodes.Add(childNode);
        }

        if (r.Entrance.X != 9999) {
            childNode = new TreeNode(String.Format("Entrance : ({0}, {1})", r.Entrance.X, r.Entrance.Y));
            childNode.Tag = new RegionTag(r, "entrance");
            parentNode.Nodes.Add(childNode);
        }

        if (r.MusicName != null) {
            childNode = new TreeNode(String.Format("Music : {0}", r.MusicName));
            childNode.Tag = new RegionTag(r, "music");
            parentNode.Nodes.Add(childNode);
        }

        if (r.MinZRange != 9999) {
            childNode = new TreeNode(String.Format("Minimum Z Range : {0}", r.MinZRange));
            childNode.Tag = new RegionTag(r, "minzrange");
            parentNode.Nodes.Add(childNode);
        }

        if (!r.LogoutDelayActive) {
            childNode = new TreeNode(String.Format("Logout Delay Not Active"));
            childNode.Tag = new RegionTag(r, "logoutdelay");
            parentNode.Nodes.Add(childNode);
        }

        if (r.GuardsDisabled) {
            childNode = new TreeNode(String.Format("Guards Disabled"));
            childNode.Tag = new RegionTag(r, "guards");
            parentNode.Nodes.Add(childNode);
        }

        if (r.SmartNoHousing) {
            childNode = new TreeNode(String.Format("Smart NoHousing Active"));
            childNode.Tag = new RegionTag(r, "smartnohousing");
            parentNode.Nodes.Add(childNode);
        }

        if (r.Type == "QuestOfferRegion" || r.Type == "CancelQuestRegion") {
            childNode = new TreeNode(String.Format("Quest Type : \"{0}\"", r.QuestType));
            childNode.Tag = new RegionTag(r, "questtype");
            parentNode.Nodes.Add(childNode);
        }

        if (r.Type == "QuestNoEntryRegion") {
            childNode = new TreeNode(String.Format("Quest Type : \"{0}\", Objective = \"{1}\", Message = {2}", r.QuestType, r.QuestMin, r.QuestMessage));
            childNode.Tag = new RegionTag(r, "questnoentry");
            parentNode.Nodes.Add(childNode);
        }

        if (r.Type == "QuestCompleteObjectiveRegion") {
            childNode = new TreeNode(String.Format("Quest Type : \"{0}\", Objective = \"{1}\"", r.QuestType, r.QuestComplete));
            childNode.Tag = new RegionTag(r, "questcomplete");
            parentNode.Nodes.Add(childNode);
        }

        if (r.Area.Count > 0) {
            childNode = BuildAreasNode(r);
            parentNode.Nodes.Add(childNode);
            for (int x = 0; x < r.Area.Count; x++) {

                childNode.Nodes.Add(BuildAreaNode(r, r.Area[x]));
            }
        }

        if (r.Spawns.Count > 0) {
            childNode = BuildSpawnsNode(r);
            parentNode.Nodes.Add(childNode);
            for (int x = 0; x < r.Spawns.Count; x++) {
                Spawn s = r.Spawns[x];
                childNode.Nodes.Add(BuildSpawnNode(r, s));
            }
        }

        childNode = new TreeNode("Regions");
        childNode.Tag = new RegionTag(r, "regions");

        for (int x = 0; x < r.Regions.Count; x++) {
            Region region = r.Regions[x];

            TreeNode regionNode = new TreeNode(String.Format("{0}{1}{2}", (region.Name != null ? region.Name : "(Unnamed Region)"),
                (region.Priority != 9999 ? String.Format(", Priority : {0}", region.Priority) : ""),
                (region.Type != null ? String.Format(", [{0}]", region.Type) : "")));
            regionNode.Tag = new RegionTag(r, "regionnode", x, region);

            BuildRegionNode2(region, ref regionNode);

            childNode.Nodes.Add(regionNode);
        }

        if (childNode.Nodes.Count > 0)
            parentNode.Nodes.Add(childNode);
    }
    */
    #endregion




    void setId(ushort idl, ushort idh) {
      Console.WriteLine("setid {0} {1}", idl, idh);
      var v1 = String.Format("0x{0:X}", idl);
      var v2 = String.Format("0x{0:X}", idh);
      idL.Text = v1;
      idH.Text = v2;
      Console.WriteLine("{0} {1} {2} {3}", idL.Text, idH.Text, v1, v2);
      Cache cache = new Cache(Scaling.ScaleP30);
      idlTile.Image = cache.GetTile(idl);
      idhTile.Image = cache.GetTile(idh);

      idL.Invalidate();
      idH.Invalidate();
      idlTile.Invalidate();
      idhTile.Invalidate();

    }


    private void copyTile_Click(object sender, EventArgs e) {
      if (Parameters.CurrentMap == null) return;
      TileMatrix matrix = Parameters.CurrentMap.Tiles;
      var r = mapDisplay.HighlightedArea;
      if (r.Height == 0) { setId(0, 0); return; }
      if (r.Width == 0) { setId(0, 0); return; }
      ushort idl = matrix.GetLandTile(r.X, r.Y).ID;
      ushort idh = idl;
      for (int i = r.Left; i < r.Right; i++) for (int j = r.Top; j < r.Bottom; j++) {
          ushort p = matrix.GetLandTile(i, j).ID;
          if (p < idl) idl = p;
          if (p > idh) idh = p;
        }
      setId(idl, idh);
    }
    private void fillTile_Click(object sender, EventArgs e) {
      if (Parameters.CurrentMap == null) return;
      TileMatrix matrix = Parameters.CurrentMap.Tiles;
      var r = mapDisplay.HighlightedArea;
      if (r.Height == 0) return;
      if (r.Width == 0) return;
      ushort idl;
      ushort idh;
      if (!toUShort(idL.Text, out idl)) return;
      if (!toUShort(idH.Text, out idh)) return;
      UndoRect bb = new UndoRect(r);

      Random rand = new Random();
      for (int i = r.Left; i < r.Right; i++) for (int j = r.Top; j < r.Bottom; j++) {
          var t = matrix.GetLandTile(i, j);
          bb.Add(t);

          var z = t.Z;
          var id = rand.Next(idl, idh + 1);
          matrix.SetLandTile(i, j, new Tile((ushort)id, (sbyte)z));
        }
      undoBuffer.Add(bb);
      if (undoBuffer.Count > undoMax) undoBuffer.RemoveAt(0);
      mapDisplay.Invalidate();

    }



    private void heightH_validating(object sender, CancelEventArgs e) {
      short idh;
      if (toShort(heightH.Text, out idh)) {
        if (idh > 127 || idh < -128) {
          e.Cancel = true;
        } else {
          short idl;
          toShort(heightL.Text, out idl);
          if (idh < idl) {
            heightL.Text = heightH.Text;
            heightL.Invalidate();

          }
        }
      } else {
        e.Cancel = true;
      }
      if (e.Cancel == true) {
        heightH.Select(0, heightH.Text.Length);
      }
    }
    private void heightL_validating(object sender, CancelEventArgs e) {
      short idl;
      if (toShort(heightL.Text, out idl)) {
        if (idl > 127 || idl < -128) {
          e.Cancel = true;
        } else {
          short idh;
          toShort(heightH.Text, out idh);
          if (idl > idh) {
            heightH.Text = heightL.Text;
            heightH.Invalidate();
          }
        }
      } else {
        e.Cancel = true;
      }
      if (e.Cancel == true) {
        heightL.Select(0, heightL.Text.Length);
      }
    }
    private void heightS_validating(object sender, CancelEventArgs e) {
      short ids;
      if (toShort(heightS.Text, out ids)) {
        if (ids > 256 || ids < 0) {
          e.Cancel = true;
        }
      } else {
        e.Cancel = true;
      }
      if (e.Cancel == true) {
        heightS.Select(0, heightS.Text.Length);
      } else {
        mapDisplay.Step = ids;
        mapDisplay.Invalidate();
      }
    }

    private void copyHeight_Click(object sender, EventArgs e) {
      if (Parameters.CurrentMap == null) return;
      TileMatrix matrix = Parameters.CurrentMap.Tiles;
      var r = mapDisplay.HighlightedArea;
      if (r.Height == 0) { setId(0, 0); return; }
      if (r.Width == 0) { setId(0, 0); return; }
      int idl = matrix.GetLandTile(r.X, r.Y).Z;
      int idh = idl;
      int ids = 0;
      for (int i = r.Left; i < r.Right; i++) for (int j = r.Top; j < r.Bottom; j++) {
          int p = matrix.GetLandTile(i, j).Z;

          if (p < idl) idl = p;
          if (p > idh) idh = p;
          for (int x = 0; x < 3; x++) for (int y = 0; y < 3; y++) {
              int tx = i + x - 1;
              int ty = j + y - 1;
              if (tx < 0) continue;
              if (ty < 0) continue;
              if (tx >= matrix.Width) continue;
              if (ty >= matrix.Height) continue;
              int q = matrix.GetLandTile(tx, ty).Z;
              if (p - q > ids) ids = p - q;
              if (q - p > ids) ids = q - p;
            }
        }
      setHeight(idl, idh, ids);
    }

    void setHeight(int idl, int idh, int ids) {
      Console.WriteLine("setHeight {0} {1} {2}", idl, idh, ids);
      var v1 = String.Format("{0}", idl);
      var v2 = String.Format("{0}", idh);
      var v3 = String.Format("{0}", ids);
      heightL.Text = v1;
      heightH.Text = v2;
      heightS.Text = v3;
      heightL.Invalidate();
      heightH.Invalidate();
      heightL.Invalidate();
      mapDisplay.Step = (short)ids;
      mapDisplay.Invalidate();

    }

    private void fillHeight_Click(object sender, EventArgs e) {
      if (Parameters.CurrentMap == null) return;
      TileMatrix matrix = Parameters.CurrentMap.Tiles;
      var r = mapDisplay.HighlightedArea;
      if (r.Height == 0) return;
      if (r.Width == 0) return;
      if (!toShort(heightL.Text, out short idl)) return;
      if (!toShort(heightH.Text, out short idh)) return;
      if (!toShort(heightS.Text, out short ids)) return;
      UndoRect ur = new UndoRect(r);

      Random rand = new Random();
      //randomize
      for (int i = r.Left; i < r.Right; i++) for (int j = r.Top; j < r.Bottom; j++) {
          var t = matrix.GetLandTile(i, j);
          ur.Add(t);
        }

      for (int k = 0; k < 5; k++) //5 times
        for (int i = r.Left; i < r.Right; i++) for (int j = r.Top; j < r.Bottom; j++) {
            var t = matrix.GetLandTile(i, j);
            var t0 = i - 1 > 0 ? matrix.GetLandTile(i - 1, j).Z : t.Z;
            var t1 = i + 1 < matrix.Width ? matrix.GetLandTile(i + 1, j).Z : t.Z;
            var t2 = j - 1 > 0 ? matrix.GetLandTile(i, j - 1).Z : t.Z;
            var t3 = j + 1 < matrix.Height ? matrix.GetLandTile(i, j + 1).Z : t.Z;
            var ll = idl;
            var lh = idh;
            if (t0 - ids > ll) ll = (short)(t0 - ids);
            if (t1 - ids > ll) ll = (short)(t1 - ids);
            if (t2 - ids > ll) ll = (short)(t2 - ids);
            if (t3 - ids > ll) ll = (short)(t3 - ids);
            if (t0 + ids < lh) lh = (short)(t0 + ids);
            if (t1 + ids < lh) lh = (short)(t1 + ids);
            if (t2 + ids < lh) lh = (short)(t2 + ids);
            if (t3 + ids < lh) lh = (short)(t3 + ids);
            Console.WriteLine("{9} {10} {11} # {0} {1} {2} # {3} {4} {5} {6} # {7} {8}", idl, idh, ids, t0, t1, t2, t3, ll, lh, k, i, j);
            if (lh < ll) ll = lh = (short)((ll + lh) / 2);
            var z = rand.Next(ll, lh + 1);
            matrix.SetLandTile(i, j, new Tile(t.ID, (sbyte)z));
          }


      undoBuffer.Add(ur);
      if (undoBuffer.Count > undoMax) undoBuffer.RemoveAt(0);
      mapDisplay.Invalidate();

    }

    /*
    private void fillHeight_Click2(object sender, EventArgs e)
    {
      if (Parameters.CurrentMap == null) return;
      TileMatrix matrix = Parameters.CurrentMap.Tiles;
      var r = mapDisplay.HighlightedArea;
      if (r.Height == 0) return;
      if (r.Width == 0) return;
      if (!toShort(heightL.Text, out short idl)) return;
      if (!toShort(heightH.Text, out short idh)) return;
      if (!toShort(heightS.Text, out short ids)) return;
      UndoRect ur = new UndoRect(r);

      Random rand = new Random();
      //randomize
      for (int i = r.Left; i < r.Right; i++) for (int j = r.Top; j < r.Bottom; j++)
        {
          var t = matrix.GetLandTile(i, j);
          ur.Add(t);

          var z = rand.Next(idl, idh + 1);
          var id = t.ID;
          matrix.SetLandTile(i, j, new Tile((ushort)id, (sbyte)z));
        }
      //fix step
      int tb = r.Top;
      int bb = r.Bottom - 1;
      for (int j = r.Top; j < r.Bottom; j++) //top down 
      {
        for (int i = r.Left; i < r.Right; i++)
        {
          if (tb - 1 > 0)
          {
            var t = matrix.GetLandTile(i, tb);
            var w = t.Z;
            var z = matrix.GetLandTile(i, tb - 1).Z;
            if (w - z > ids) { w = z + ids; }
            if (z - w > ids) { w = z - ids; }
            if (w != t.Z) matrix.SetLandTile(i, tb, new Tile(t.ID, (sbyte)w));
          }
          if (bb + 1 < matrix.Height)
          {
            var t = matrix.GetLandTile(i, bb);
            var w = t.Z;
            var z = matrix.GetLandTile(i, bb + 1).Z;
            if (w - z > ids) { w = z + ids; }
            if (z - w > ids) { w = z - ids; }
            if (w != t.Z) matrix.SetLandTile(i, bb, new Tile(t.ID, (sbyte)w));
          }
        }
        tb++;
        bb--;
      }
      int lb = r.Left;
      int rb = r.Right - 1;
      for (int j = r.Left; j < r.Right; j++) {
        for (int i = r.Top; i < r.Bottom; i++)
        {
          if (lb - 1 > 0)
          {
            var t = matrix.GetLandTile(lb, i);
            var w = t.Z;
            var z = matrix.GetLandTile(lb - 1, i).Z;
            if (w - z > ids) { w = z + ids; }
            if (z - w > ids) { w = z - ids; }
            if (w != t.Z) matrix.SetLandTile(lb, i, new Tile(t.ID, (sbyte)w));
          }
          if (rb + 1 < matrix.Width) // 8+1<    10
          {
            var t = matrix.GetLandTile(rb, i);
            var w = t.Z;
            var z = matrix.GetLandTile(rb + 1, i).Z;
            if (w - z > ids) { w = z + ids; }
            if (z - w > ids) { w = z - ids; }
            if (w != t.Z) matrix.SetLandTile(rb, i, new Tile(t.ID, (sbyte)w));
          }
        }
        lb++;
        rb--;
      }
    

      undoBuffer.Add(ur);
      if (undoBuffer.Count > undoMax) undoBuffer.RemoveAt(0);
      mapDisplay.Invalidate();

    }
    */
    bool toUShort(string str, out ushort val) {
      Console.Write("toushort {0} ", str);
      try {
        val = Convert.ToUInt16(str);
      } catch {
        try {
          val = Convert.ToUInt16(str, 16);
        } catch {
          val = 0;
          Console.WriteLine("na");
          return false;
        }
      }
      Console.WriteLine(val);
      return true;
    }
    bool toShort(string str, out short val) {
      Console.Write("toshort {0} ", str);
      try {
        val = Convert.ToInt16(str);
      } catch {
        try {
          val = Convert.ToInt16(str, 16);
        } catch {
          val = 0;
          Console.WriteLine("na");
          return false;
        }
      }
      Console.WriteLine(val);
      return true;
    }

    private void idL_validating(object sender, CancelEventArgs e) {
      ushort idl;
      if (toUShort(idL.Text, out idl)) {
        if (idl >= 0x4000) {
          e.Cancel = true;
        } else {
          Cache cache = new Cache(Scaling.ScaleP30);
          idlTile.Image = cache.GetTile(idl);
          idlTile.Invalidate();
          ushort idh;
          toUShort(idH.Text, out idh);
          if (idl > idh) {
            idH.Text = idL.Text;
            idhTile.Image = idlTile.Image;
            idhTile.Invalidate();
          }
        }
      } else {
        e.Cancel = true;
      }
      if (e.Cancel == true) {
        idL.Select(0, idL.Text.Length);
      }
    }
    private void idH_validating(object sender, CancelEventArgs e) {
      ushort idh;
      if (toUShort(idH.Text, out idh)) {
        if (idh >= 0x4000) {
          e.Cancel = true;
        } else {
          Cache cache = new Cache(Scaling.ScaleP30);
          idhTile.Image = cache.GetTile(idh);
          idhTile.Invalidate();
          ushort idl;
          toUShort(idL.Text, out idl);
          if (idh < idl) {
            idL.Text = idH.Text;
            idlTile.Image = idhTile.Image;
            idlTile.Invalidate();
          }
        }
      } else {
        e.Cancel = true;
      }
      if (e.Cancel == true) {
        idH.Select(0, idH.Text.Length);
      }
    }


    List<Tile> copyBuffer;
    Rectangle copyRect;
    List<UndoRect> undoBuffer = new List<UndoRect>();
    int undoMax = 25;

    public bool ShowRegions { get => showRegions.Checked; }
    public bool ShowHeigth { get => heightView.Checked; }
    public bool HeightLines { get => heightLines.Checked; }
    public bool FoldLines { get => foldLines.Checked; }

    private void copyArea_Click(object sender, EventArgs e) {

      if (Parameters.CurrentMap == null) return;
      TileMatrix matrix = Parameters.CurrentMap.Tiles;
      var r = mapDisplay.HighlightedArea;
      if (r.Height == 0) return;
      if (r.Width == 0) return;
      copyRect = r;
      copyBuffer = new List<Tile>();
      for (int i = r.Left; i < r.Right; i++) for (int j = r.Top; j < r.Bottom; j++) {
          var p = matrix.GetLandTile(i, j);
          copyBuffer.Add(p);
        }
    }
    private void pasteArea_Click(object sender, EventArgs e) {

      if (Parameters.CurrentMap == null) return;
      TileMatrix matrix = Parameters.CurrentMap.Tiles;
      var r = mapDisplay.HighlightedArea;
      r.Height = copyRect.Height;
      r.Width = copyRect.Width;
      if (r.Height == 0) return;
      if (r.Width == 0) return;
      UndoRect bb = new UndoRect(r);
      int k = 0;
      for (int i = r.Left; i < r.Right; i++) for (int j = r.Top; j < r.Bottom; j++) {
          var p = matrix.GetLandTile(i, j);
          bb.Add(p);
          matrix.SetLandTile(i, j, copyBuffer[k]);
          k++;
        }
      undoBuffer.Add(bb);
      if (undoBuffer.Count > undoMax) undoBuffer.RemoveAt(0);

      mapDisplay.Invalidate();
    }

    private void genSea_Click(object sender, EventArgs e) {

      if (Parameters.CurrentMap == null) return;
      TileMatrix matrix = Parameters.CurrentMap.Tiles;
      var r = mapDisplay.HighlightedArea;
      if (r.Height == 0) return;
      if (r.Width == 0) return;

      UndoRect bb = new UndoRect(r);

      for (int i = r.Left; i < r.Right; i++) for (int j = r.Top; j < r.Bottom; j++) {
          var p = matrix.GetLandTile(i, j);
          bb.Add(p);
        }
      undoBuffer.Add(bb);
      if (undoBuffer.Count > undoMax) undoBuffer.RemoveAt(0);
      for (int k = 0; k < 4; k++) {
        for (int i = r.Left; i < r.Right; i++) for (int j = r.Top; j < r.Bottom; j++) {
            switch (k) {
            case 0: FixSea(i, j, 1, 0, r); break;
            case 1: FixSea(i, j, -1, 0, r); break;
            case 2: FixSea(i, j, 0, 1, r); break;
            case 3: FixSea(i, j, 0, -1, r); break;
            }
          }
      }
      mapDisplay.Invalidate();
    }
    private bool IsSea(int id) {
      if (id >= 0xa8 && id <= 0xab) return true;
      if (id >= 0x136 && id <= 0x137) return true;
      return false;
    }

    //0x64 -15 d3
    //0x5f -15 d2->d3
    //0x53  -15 d1->d2
    //d0 -8
    private void FixSea(int i, int j, int dx, int dy, Rectangle r) {
      int W = 9;
      ushort ID = 0x66;
      TileMatrix matrix = Parameters.CurrentMap.Tiles;
      var p = matrix.GetLandTile(i, j);
      if (!IsSea(p.ID)) return; //starting at sea
      int seaz = p.Z;
      int tx = dx + i;
      int ty = dy + j;
      if (!r.Contains(tx, ty)) return; //not inside
      p = matrix.GetLandTile(tx, ty);
      if (IsSea(p.ID)) return; //tracking back
      int cnt = 0;
      while (true) {
        tx += dx;
        ty += dy;
        if (!r.Contains(tx, ty)) return; //not inside
        p = matrix.GetLandTile(tx, ty);
        if (IsSea(p.ID)) return; //sea..sea part
        if (p.Z > seaz) break; //found border
        cnt++;
      }
      if (cnt > W) return; //distance good enough

      for (int k = -W; k <= W; k++) {
        for (int l = -W; l <= W; l++) {
          if (k * k + l * l > W * W) continue;
          int ix = tx + k;
          int iy = ty + l;
          if (!r.Contains(ix, iy)) continue; //not inside
          p = matrix.GetLandTile(ix, iy);
          if (!IsSea(p.ID)) continue;
          if (p.Z > seaz) continue;
          Tile t = new Tile(ID, (sbyte)(seaz - 10));
          matrix.SetLandTile(ix, iy, t);
        }
      }
    
    }

    private void undoArea_Click(object sender, EventArgs e)
    {
      if (undoBuffer.Count == 0) return;
      if (Parameters.CurrentMap == null) return;
      TileMatrix matrix = Parameters.CurrentMap.Tiles;
      var k = 0;
      var ur = undoBuffer[undoBuffer.Count - 1];
      var r = ur.Rect;
      for (int i = r.Left; i < r.Right; i++) for (int j = r.Top; j < r.Bottom; j++)
        {
          matrix.SetLandTile(i, j, ur.tiles[k]);
          k++;
        }
      mapDisplay.Invalidate();
      undoBuffer.Remove(ur);
    }

        private void step_validating(object sender, CancelEventArgs e) {
            ushort stp;
            if (!toUShort(step.Text, out stp)) {
                e.Cancel = true;
                idH.Select(0, step.Text.Length);
            }
        }


    void do_updown(int stp)
    {
      if (Parameters.CurrentMap == null) return;
      TileMatrix matrix = Parameters.CurrentMap.Tiles;
      var r = mapDisplay.HighlightedArea;
      if (r.Height == 0) return;
      if (r.Width == 0) return;

      UndoRect bb = new UndoRect(r);
      for (int i = r.Left; i < r.Right; i++) for (int j = r.Top; j < r.Bottom; j++)
        {
          var p = matrix.GetLandTile(i, j);
          bb.Add(p);
          p.Z += stp;
          matrix.SetLandTile(i, j, p);

        }
      undoBuffer.Add(bb);
      if (undoBuffer.Count > undoMax) undoBuffer.RemoveAt(0);
      mapDisplay.Invalidate();

    }

        private void up_Click(object sender, EventArgs e) {
            ushort stp;
            if (!toUShort(step.Text, out stp)) return;
            do_updown(stp);
        }
        private void down_Click(object sender, EventArgs e) {
            ushort stp;
            if (!toUShort(step.Text, out stp)) return;
            do_updown(-stp);
        }

    private void flatten_Click(object sender, EventArgs e)
    {
      if (Parameters.CurrentMap == null) return;
      TileMatrix matrix = Parameters.CurrentMap.Tiles;
      var r = mapDisplay.HighlightedArea;
      if (r.Height == 0) return;
      if (r.Width == 0) return;
      UndoRect bb = new UndoRect(r);
      var k = matrix.GetLandTile(r.Left, r.Top);

      for (int i = r.Left; i < r.Right; i++) for (int j = r.Top; j < r.Bottom; j++)
        {
          var p = matrix.GetLandTile(i, j);
          bb.Add(p);
          p.Z = k.Z;
          matrix.SetLandTile(i, j, p);
        }
      undoBuffer.Add(bb);
      if (undoBuffer.Count > undoMax) undoBuffer.RemoveAt(0);
      mapDisplay.Invalidate();
    }

    private void invalidate_map(object sender, EventArgs e) {
      mapDisplay.Invalidate();
    }

    private void savemap_Click(object sender, EventArgs e) {
            Parameters.CurrentMap.Save(String.Format("map{0}LegacyMUL.uop", Parameters.CurrentMap.MapID));
        }
    /*
    private void Handle_KeyDown(object sender, KeyEventArgs e)
    {
      Console.WriteLine("dwn {0} {1} {2} {3} {4}", sender, e,e.Handled,e.SuppressKeyPress,KeyPreview);
      //e.SuppressKeyPress = true; handled?

      var v1 = MousePosition;
      var v3 = PointToClient(v1);
      var v2 = this.GetChildAtPoint(v3);
      //Console.WriteLine("re kp {0} {1}", v1, v2);
      if (v2 == this.mapDisplay) e.SuppressKeyPress = true;

    }

    private void Handle_KeyUp(object sender, KeyEventArgs e)
    {
      Console.WriteLine("up {0} {1} {2} {3}", sender, e, e.Handled, e.SuppressKeyPress);
      //e.SuppressKeyPress = true; handled?
      var v1 = MousePosition;
      var v3 = PointToClient(v1);
      var v2 = this.GetChildAtPoint(v3);
      //Console.WriteLine("re kp {0} {1}", v1, v2);
      if (v2 == this.mapDisplay) e.Handled = true;
    }
    private void Handle_KeyPress(object sender, KeyPressEventArgs e)
    {
      //Console.WriteLine("re kp {0} {1} {2}", sender, e, e.Handled);
      var v1 = MousePosition;
      var v3 = PointToClient(v1);
      var v2=   this.GetChildAtPoint(v3);
      //Console.WriteLine("re kp {0} {1}", v1, v2);
      if (v2==this.mapDisplay)
      {
        Console.WriteLine("{0}", e.KeyChar);
        switch (e.KeyChar)
        {
          case 't': { copyTile_Click(null,null);break;}
          case 'f': {fillTile_Click(null, null);break; }
          case 'c': { copyArea_Click(null, null); break; }
          case 'p': {pasteArea_Click(null, null);break;}
          case 'z': {undoArea_Click(null, null);break;}
          case 'u':{up_Click(null, null);break;}
          case 'd': {  down_Click(null, null);break;}
          case 'v': {heightView_Click(null, null);break;}
          default:
            DialogResult x1 = MessageBox.Show(
            "copy (t)ile\n"+ 
            "(f)ill tile\n" +
            "(c)opy area\n" +
            "(p)aste area\n" +
            "undo area(z)\n"+
            "(u)p\n" +
            "(d)own\n"+
            "(v)iew\n"+
            "scroll -> horizontal\n"+
            "scroll+shift -> vertical\n"+
            "scroll+ctrl -> zoom\n"+
            "dbl click -> goto\n"+
            "drag -> select\n"+
            "click-> deselect\n"+
            ""
            );
            break;
        }
        e.Handled = true;

      }
         
    }*/
  }
}
