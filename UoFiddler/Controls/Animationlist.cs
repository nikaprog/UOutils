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
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Ultima;
using WinControls2;
using static Ultima.AnimInfo;

namespace FiddlerControls {
  public partial class Animationlist : UserControl {
    ContextMenuStrip animCtxMenu = new ContextMenuStrip();    
    ContextMenuStrip actionCtxMenu = new ContextMenuStrip();
    ContextMenuStrip actionCtxMenuSeq = new ContextMenuStrip();
    ContextMenuStrip actionCtxMenuActionSeq = new ContextMenuStrip();
    ContextMenuStrip actionCtxMenuAction = new ContextMenuStrip();
    public Animationlist() {
      InitializeComponent();
      SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
      animCtxMenu.AutoSize = true;
      ToolStripMenuItem tsmi, sub;
      tsmi = new ToolStripMenuItem();
      tsmi.Text = "Remove Anim";
      tsmi.Click += OnClickRemoveAnim;
      animCtxMenu.Items.Add(tsmi);
      //--
      sub = new ToolStripMenuItem();
      sub.Text = "Export";
      animCtxMenu.Items.Add(sub);

      tsmi = new ToolStripMenuItem();
      tsmi.Text = "VD";
      tsmi.Click += OnClickExportToVD;
      sub.DropDownItems.Add(tsmi);

      tsmi = new ToolStripMenuItem();
      tsmi.Text = "Folder";
      tsmi.Click += OnClickExportToFolder;
      sub.DropDownItems.Add(tsmi);

      tsmi = new ToolStripMenuItem();
      tsmi.Text = "UOP";
      tsmi.Click += OnClickExportToUOPatch;
      sub.DropDownItems.Add(tsmi);
      //--
      sub = new ToolStripMenuItem();
      sub.Text = "Import";
      animCtxMenu.Items.Add(sub);

      tsmi = new ToolStripMenuItem();
      tsmi.Text = "VD";
      tsmi.Click += OnClickImportFromVD;
      sub.DropDownItems.Add(tsmi);

      tsmi = new ToolStripMenuItem();
      tsmi.Text = "Folder";
      tsmi.Click += OnClickImportFromFolder;
      sub.DropDownItems.Add(tsmi);

      tsmi = new ToolStripMenuItem();
      tsmi.Text = "UOP";
      tsmi.Click += OnClickImportFromUOPatch;
      sub.DropDownItems.Add(tsmi);

      for (int i=0;i<4;i++) {
        ContextMenuStrip mm = null;
        switch (i) {
        case 0: mm = actionCtxMenu; break;
        case 1: mm = actionCtxMenuSeq; break;
        case 2: mm = actionCtxMenuAction; break;
        case 3: mm = actionCtxMenuActionSeq; break;
        }
        //mm.Text = string.Format("menu {0}",i);
        mm.AutoSize = true;

        //always
        tsmi = new ToolStripMenuItem();
        tsmi.Text = "set Action reference";
        tsmi.Click += OnClickSetActionRef;
        mm.Items.Add(tsmi);
        if (i==1||i==3) { // if seq
          tsmi = new ToolStripMenuItem();
          tsmi.Text = "clear Action reference";
          tsmi.Click += OnClickRemoveActionRef;
          mm.Items.Add(tsmi);
          tsmi = new ToolStripMenuItem();
          tsmi.Text = "remove Action Sequence";
          tsmi.Click += OnClickRemoveActionSeq;
          mm.Items.Add(tsmi);
        } else { //if no seq
          tsmi = new ToolStripMenuItem();
          tsmi.Text = "create Action Sequence";
          tsmi.Click += OnClickCreateActionSeq;
          mm.Items.Add(tsmi);
        }
        if (i==3||i==2) { //if action
          tsmi = new ToolStripMenuItem();
          tsmi.Text = "Swap Action";
          tsmi.Click += OnClickSwapAction;
          mm.Items.Add(tsmi);
          tsmi = new ToolStripMenuItem();
          tsmi.Text = "Remove Action";
          tsmi.Click += OnClickRemoveAction;
          mm.Items.Add(tsmi);
        } else { //if no action
          tsmi = new ToolStripMenuItem();
          tsmi.Text = "Add Action";
          tsmi.Click += OnClickAddAction;
          mm.Items.Add(tsmi);
        }
      }     
    }



    public static void Changed(AnimInfo.Storage st,bool val=true) {
      switch (st) {
      case AnimInfo.Storage.ANIM: Options.ChangedUltimaClass["Anim mul1"] = val; break;
      case AnimInfo.Storage.ANIM2: Options.ChangedUltimaClass["Anim mul2"] = val; break;
      case AnimInfo.Storage.ANIM3: Options.ChangedUltimaClass["Anim mul3"] = val; break;
      case AnimInfo.Storage.ANIM4: Options.ChangedUltimaClass["Anim mul4"] = val; break;
      case AnimInfo.Storage.ANIM5: Options.ChangedUltimaClass["Anim mul5"] = val; break;
      case AnimInfo.Storage.ANIM6: Options.ChangedUltimaClass["Anim mul6"] = val; break;
      case AnimInfo.Storage.UOP1: Options.ChangedUltimaClass["Anim uop1"] = val; break;
      case AnimInfo.Storage.UOP2: Options.ChangedUltimaClass["Anim uop2"] = val; break;
      case AnimInfo.Storage.UOP3: Options.ChangedUltimaClass["Anim uop3"] = val; break;
      case AnimInfo.Storage.UOP4: Options.ChangedUltimaClass["Anim uop4"] = val; break;
      case AnimInfo.Storage.UOP5: Options.ChangedUltimaClass["Anim uop5"] = val; break;
      case AnimInfo.Storage.UOP6: Options.ChangedUltimaClass["Anim uop6"] = val; break;
        //case AnimInfo.Storage.UOPS: Options.ChangedUltimaClass["Anim uop5"] = true; break;
      }

    }
    public static void ChangedBody() {
      Options.ChangedUltimaClass["mobtypes.txt/body.def/bodyconv.def"] = true;
    }



    #region AnimNames
    private string[][] AnimNames = {
            new string[]{  //Monster 22
            "Walk","Idle","Die1","Die2","Attack1","Attack2","Attack3","AttackBow","AttackCrossBow", //9
                         "AttackThrow","GetHit","Pillage","Stomp","Cast2","Cast3","BlockRight","BlockLeft","Idle", //9
                         "Fidget","Fly","TakeOff","GetHitInAir", //4
                           "22","23", "24","25","26","27","28", "29",
                           "30","31","32","33","34","35","36","37","38", "39",
                           "40","41","42","43","44","45","46","47","48", "49",
                           "50","51","52","53","54","55","56","57","58", "59",
                           "60","61","62","63","64","65","66","67","68", "69",

                           },
            new string[]{//sea 9
               "Walk","Run","Idle","Idle","Fidget","Attack1","Attack2","GetHit","Die1", //9
               "9",
               "10","11","12","13","14","15","16","17","18", "19",
               "20","21","22","23","24","25","26","27","28", "29",
               "30","31","32","33","34","35","36","37","38", "39",
               "40","41","42","43","44","45","46","47","48", "49",
               "50","51","52","53","54","55","56","57","58", "59",
               "60","61","62","63","64","65","66","67","68", "69",

               },
            new string[]{//animal 13
                "Walk","Run","Idle","Eat","Alert","Attack1","Attack2","GetHit","Die1","Idle","Fidget", //11
                         "LieDown","Die2", //2
                         
               "Attack2","Attack1","Eat","Alert","Idle","Idle", "Run","Walk","GetHit", //remaped by anim1.def to 6,5,3,4,9,9,1,0,7
                 "22","23","24","25","26","27","28", "29",
               "30","31","32","33","34","35","36","37","38", "39",
               "40","41","42","43","44","45","46","47","48", "49",
               "50","51","52","53","54","55","56","57","58", "59",
               "60","61","62","63","64","65","66","67","68", "69",


                         },
            new string[]{//human 35
            "Walk_01","WalkStaff_01","Run_01","RunStaff_01","Idle_01","Idle_01",
                         "Fidget_Yawn_Stretch_01","CombatIdle1H_01","CombatIdle1H_01","AttackSlash1H_01",
                         "AttackPierce1H_01","AttackBash1H_01","AttackBash2H_01","AttackSlash2H_01",
                         "AttackPierce2H_01","CombatAdvance_1H_01","Spell1","Spell2","AttackBow_01",
                         "AttackCrossbow_01","GetHit_Fr_Hi_01","Die_Hard_Fwd_01","Die_Hard_Back_01",
                         "Horse_Walk_01","Horse_Run_01","Horse_Idle_01","Horse_Attack1H_SlashRight_01",
                         "Horse_AttackBow_01","Horse_AttackCrossbow_01","Horse_Attack2H_SlashRight_01",
                         "Block_Shield_Hard_01","Punch_Punch_Jab_01","Bow_Lesser_01","Salute_Armed1h_01",
                         "Ingest_Eat_01",
                         "advance combat","stand combat","stand","sit", "get hit?",
               "get hit?","taunt","sit drink","43","44","45","46","horse idle","horse get hit", "horse ...",
                                        "horse ... ","horse eat","52","53","54","55","56","57","58", "59",
               "60","61","62","63","64","65","66","67","68", "69",
               "70","61","62","63","64","75","66","67","68", "69",
               "80","61","62","63","64","85","66","67","68", "69",

                                                            },
                new string[]{ }, //equipment

            new string[]{//UOP monster/animal
            "Walk warmode","idle warmode","die1","die2","attack1","attack cast",
                         "attack3","attack4","attack5","attack throw",
                         "get hit/stumble","pillage/slapground","stomp/cast","cast2 get hit",
                         "cast3 mis","block right","block left","idle fidget","fidget",
                         "fly","takeof/land","get hit/die inair","walk",
                         "pillage/block?","run","stand","fidget eat",
                         "taunt","jump","mount walk",
                         "mount run","mount stand","32","33",
                         "34",
                         "35","36","37","38", "39",
               "40","41","42","43","44","45","46","47","48", "49",
                                        "50","51","52","53","54","55","56","57","58", "59",
               "60","61","62","63","64","65","66","67","68", "69",
               "70","61","62","63","64","75","66","67","68", "69",
               "80","61","62","63","64","85","66","67","68", "69",

                        

                                                            },
        };
    //public string[][] GetAnimNames { get { return AnimNames; } }
    #endregion

    //private Bitmap m_MainPicture;
    private Frame m_MainPicture;
    private Frame m_RiderPicture;
    private int m_CurrentSelect = 0;
    private int m_CurrentSelectAction = 0;
    private bool m_Animate = false;
    private int m_FrameIndex;
    //private Frames m_Animation;
    private bool m_ImageInvalidated = true;
    private Timer m_Timer = null;
    private int customHue = 0;
    private int DefHue = 0;
    private int facing = 1;
    private bool sortalpha = false;
    //private int DisplayType = 0;
    private bool Loaded = false;


    /// <summary>
    /// ReLoads if loaded
    /// </summary>
    private void Reload() {
      if (!Loaded)
        return;
      m_MainPicture = null;
      m_RiderPicture = null;
      m_CurrentSelect = 0;
      m_CurrentSelectAction = 0;
      m_Animate = false;
      m_ImageInvalidated = true;
      StopAnimation();
      Frames = null;
      RiderFrames = null;
      customHue = 0;
      DefHue = 0;
      facing = 1;
      sortalpha = false;
      //DisplayType = 0;
      OnLoad(this, EventArgs.Empty);
    }
    private void OnLoad(object sender, EventArgs e) {
      Cursor.Current = Cursors.WaitCursor;
      Options.LoadedUltimaClass["Animations"] = true;
      Options.LoadedUltimaClass["Hues"] = true;
      TreeViewMobs.TreeViewNodeSorter = new GraphicSorter();
      if (!LoadXml()) {
        Cursor.Current = Cursors.Default;
        return;
      }

      LoadTreeView();

      extractAnimationToolStripMenuItem.Visible = false;
      m_CurrentSelect = 0;
      m_CurrentSelectAction = 0;
      if (TreeViewMobs.Nodes[0].Nodes.Count > 0)
        TreeViewMobs.SelectedNode = TreeViewMobs.Nodes[0].Nodes[0];
      FacingBar.Value = (facing + 3) & 7;
      if (!Loaded)
        FiddlerControls.Events.FilePathChangeEvent += new FiddlerControls.Events.FilePathChangeHandler(OnFilePathChangeEvent);
      Loaded = true;
      Cursor.Current = Cursors.Default;
    }

    private void OnFilePathChangeEvent() {
      Reload();
    }

    /// <summary>
    /// Changes Hue of current Mob
    /// </summary>
    /// <param name="select"></param>
    public void ChangeHue(int select) {
      customHue = select + 1;
      CurrentSelect = CurrentSelect;
    }

    /// <summary>
    /// Is Graphic already in TreeView
    /// </summary>
    /// <param name="graphic"></param>
    /// <returns></returns>
    public bool IsAlreadyDefinied(int graphic) {
      foreach (TreeNode node in TreeViewMobs.Nodes[0].Nodes) {
        if ((int)node.Tag == graphic)
          return true;
      }
      foreach (TreeNode node in TreeViewMobs.Nodes[1].Nodes) {
        if (((int)node.Tag) == graphic)
          return true;
      }
      foreach (TreeNode node in TreeViewMobs.Nodes[2].Nodes) {
        if (((int)node.Tag) == graphic)
          return true;
      }
      return false;
    }

    /// <summary>
    /// Adds Graphic with type and name to List
    /// </summary>
    /// <param name="graphic"></param>
    /// <param name="type"></param>
    /// <param name="name"></param>
    /*
    public void AddGraphic(int graphic, int type, string name) {
      TreeViewMobs.BeginUpdate();
      TreeViewMobs.TreeViewNodeSorter = null;
      TreeNode nodeparent = new TreeNode(name);
      nodeparent.Tag =graphic;
      nodeparent.ToolTipText = Animations.GetFileName(graphic);
      if (type == 4) {
        TreeViewMobs.Nodes[1].Nodes.Add(nodeparent);
        type = 3;
      } else
        TreeViewMobs.Nodes[0].Nodes.Add(nodeparent);


      TreeNode node;
      for (int i = 0; i < AnimNames[type].GetLength(0); ++i) {
        if (Animations.IsActionDefined(graphic, i, 0)) {
          node = new TreeNode(i.ToString() + " " + AnimNames[type][i]);
          node.Tag = i;
          nodeparent.Nodes.Add(node);
        }
      }
      if (!sortalpha)
        TreeViewMobs.TreeViewNodeSorter = new GraphicSorter();
      else
        TreeViewMobs.TreeViewNodeSorter = new AlphaSorter();
      TreeViewMobs.Sort();
      TreeViewMobs.EndUpdate();
      LoadTreeView();
      TreeViewMobs.SelectedNode = nodeparent;
      nodeparent.EnsureVisible();
    }
    */
    private void OnTabRightSelected(object sender, TabControlEventArgs e) {
      Console.WriteLine("tab select {0} {1}", e, tabRight.SelectedTab);
      TabPage tb = tabRight.SelectedTab;
    }


    private bool Animate {
      get { return m_Animate; }
      set {
        if (m_Animate != value) {
          m_Animate = value;
          extractAnimationToolStripMenuItem.Visible = m_Animate;
          StopAnimation();
          m_ImageInvalidated = true;
          MainPictureBox.Invalidate();
        }
      }
    }

    private void StopAnimation() {
      if (m_Timer != null) {
        if (m_Timer.Enabled)
          m_Timer.Stop();

        m_Timer.Dispose();
        m_Timer = null;
      }

      //if (frames != null) {
      //  for (int i = 0; i < frames.Length; ++i) {
      //    if (m_Animation[i] != null)
      //      m_Animation[i].Dispose();
      //  }
      //}

      Frames = null;
      m_FrameIndex = 0;
    }

    private int CurrentSelect {
      get { return m_CurrentSelect; }
      set {
        m_CurrentSelect = value;
        if (m_Timer != null) {
          if (m_Timer.Enabled)
            m_Timer.Stop();

          m_Timer.Dispose();
          m_Timer = null;
        }
        SetPicture();
        SetInfo();
        MainPictureBox.Invalidate();
      }
    }

    bool SetInfoUpdate = false; //used to avoid triggering updates while filling in the fields
    private void SetInfo() {
      if (CurrentSelect == 0) {
        //disable/clear
        ClrBodyButton.Enabled = false;
        BodyRef.Enabled = false; BodyRef.Text = ""; 
        BodyHue.Enabled = false; BodyHue.Text = "";
        return;
      }
      SetInfoUpdate = true;
     var ai = Animations.GetAnimInfo(CurrentSelect);
      if (ai.body == null) {
        ClrBodyButton.Enabled = false;
        BodyRef.Enabled = true; BodyRef.Text = "";
        BodyHue.Enabled = true; BodyHue.Text = "";
      } else {
        ClrBodyButton.Enabled = true;

        BodyRef.Enabled = true; BodyRef.Text = string.Join(",", ai.body.alias);
        BodyHue.Enabled = true; BodyHue.Text = string.Format("{0}", ai.body.hue);
      }
      if (ai.bodyConv!=null) {
        BodyConvIdx2.Text = ai.bodyConv.anim2.ToString();
        BodyConvIdx3.Text = ai.bodyConv.anim3.ToString();
        BodyConvIdx4.Text = ai.bodyConv.anim4.ToString();
        BodyConvIdx5.Text = ai.bodyConv.anim5.ToString();
        BodyConvIdx6.Text = ai.bodyConv.anim6.ToString();
        BodyConvCmnt.Text = ai.bodyConv.comment;
        ClrBodyConvButton.Enabled = true;
      } else {
        BodyConvIdx2.Text= "";
        BodyConvIdx3.Text = "";
        BodyConvIdx4.Text = "";
        BodyConvIdx5.Text = "";
        BodyConvIdx6.Text = "";
        BodyConvCmnt.Text = "";
        ClrBodyConvButton.Enabled = false;
      }
      if (ai.mobTypes != null) {
        MobTypeType.Text = ai.mobTypes.type.ToString();
        for (int i = 0; i < 32; i++) {
          if (((uint)ai.mobTypes.flags & (1u << i)) == 0) {
            MobTypeFlagChk[i].Checked = false;
          } else {
            MobTypeFlagChk[i].Checked = true;
          }
        }
        MobTypeFlagTxt.Text = ai.mobTypes.flags.ToString();
        MobTypeCmnt.Text = ai.mobTypes.comment;
        if (ai.mobTypes.hasXtra) MobTypeXtra.Text = string.Format("{0:X}", ai.mobTypes.xtra);
        else MobTypeXtra.Text = "";
      } else {
        MobTypeType.Text = MobTypes.MobType.UNKNOWN.ToString();
        for (int i = 0; i < 32; i++) MobTypeFlagChk[i].Checked = false;
        MobTypeFlagTxt.Text = "";
        MobTypeCmnt.Text = "";
        MobTypeXtra.Text = "";
      }
      // --- file ---
      FileTypeCB.Text = ai.filetype.ToString();


      // --- warning text ---
      infoLbl1.Text = "";
      if (ai.mobTypes!=null && ai.bodyConv!=null ) {
        bool uop = false;
        bool anim2345 = false;
        if (ai.mobTypes.flags.HasFlag(MobTypes.MobTypeFlags.UOP)) {
          infoLbl1.Text = "UOP flag set with bodyconv";
          uop = true;
        } else if (ai.bodyConv!=null) {
          int cnt = 0;
          if (ai.bodyConv.anim2 != -1) { cnt++;  }
            if (ai.bodyConv.anim3 != -1) { cnt++;  }
              if (ai.bodyConv.anim4 != -1) { cnt++;  }
          if (ai.bodyConv.anim5 != -1) { cnt++;}
          if (ai.bodyConv.anim6 != -1) { cnt++; }
          if (cnt==0) { infoLbl1.Text = "bodyconv present but no anim selected"; }
          if (cnt >1 ) { infoLbl1.Text = "bodyconv selects multiple anim"; }
          if (cnt == 1) anim2345 = true;
        }
        infoLbl2.Text = "";
        switch (ai.filetype) {
        case AnimInfo.Storage.ANIM:
          if (uop) infoLbl2.Text = "uop flag set with anim file type";
          if (anim2345) infoLbl2.Text = "bodyconv set with anim file type"; 
          break;
        case AnimInfo.Storage.ANIM2:
        case AnimInfo.Storage.ANIM3:
        case AnimInfo.Storage.ANIM4:
        case AnimInfo.Storage.ANIM5:
        case AnimInfo.Storage.ANIM6:
          if (uop)  infoLbl2.Text = "uop flag set with animX file type"; 
          if (!anim2345) infoLbl2.Text = "bodyconv not set with animX file type"; 
          break;
        case AnimInfo.Storage.UOP1:
        case AnimInfo.Storage.UOP2:
        case AnimInfo.Storage.UOP3:
        case AnimInfo.Storage.UOP4:
        case AnimInfo.Storage.UOP5:
        case AnimInfo.Storage.UOP6:
          if (!uop) infoLbl2.Text = "uop flag not set with uopX file type";
          if (anim2345) infoLbl2.Text = "bodyconv set with uopX file type";
          break;
        }
      }
      string ss="";
      for (int i = 0; i < TileData.ItemTable.Length; i++) {
        var k = TileData.ItemTable[i];
        if (!k.Wearable) continue;
        if (k.Animation != CurrentSelect) continue;
        ss += string.Format("item {0} layer {1}, ", i, k.Layer);
      }
      infoLbl3.Text = ss;

      SetInfoUpdate = false;
    }
    private void OnClrBody(object sender, EventArgs e) {
      if (SetInfoUpdate) return;
      var ai = Animations.GetAnimInfo(CurrentSelect);
      if (ai == null) return;
      ChangedBody();
      ai.body = null;
      SetInfo();
    }

    private void OnBodyRefChanged(object sender, EventArgs e) {
      if (SetInfoUpdate) return;
      var ai = Animations.GetAnimInfo(CurrentSelect);
      if (ai == null) return;
      if (ai.body == null) { 
        ai.body = new Body(); 
        ChangedBody();
      }

      if (BodyRef.Text == string.Join(",", ai.body.alias)) return;
      Regex r = new Regex(@"\s*(\d+)(\s*,\s*(\d+)?)*\s*");
      Match m = r.Match(BodyRef.Text);
      if (m.Success) {
        ai.body.alias.Clear();
        int num;
        if (int.TryParse(m.Groups[1].Value, out num)) ai.body.alias.Add(num);
        if (m.Groups[3].Success) {
          for (int i = 0; i < m.Groups[3].Captures.Count; i++) {
            if (int.TryParse(m.Groups[3].Captures[i].Value, out num)) ai.body.alias.Add(num);
          }
        }
        BodyRef.ForeColor = Color.Black;
        SetInfo();
      } else {
        BodyRef.ForeColor = Color.Red;
      }
    }
    bool Decode(string v,out int i) {
      Regex r = new Regex(@"\s*(-)?(\d+)*\s*");
      Match m = r.Match(v);
      i = -1;
      if (!m.Success) return false;
      if (int.TryParse(m.Groups[1].Value+m.Groups[2].Value, out  i)) return true;
      return false;
    }
    private void OnBodyHueChanged(object sender, EventArgs e) {
      if (SetInfoUpdate) return;
      var ai = Animations.GetAnimInfo(CurrentSelect);
      if (ai == null) return;
      if (ai.body == null) { 
        ai.body = new Body(); 
      ChangedBody();
      }
      if (BodyRef.Text == ai.body.hue.ToString()) return;
      ChangedBody();
      if (Decode(BodyHue.Text, out int val)){
        ai.body.hue = val; SetInfo();
        BodyHue.ForeColor = Color.Black;
      } else {
        BodyHue.ForeColor = Color.Red;
      }
    }

    private void OnClrBodyConv(object sender, EventArgs e) {
      if (SetInfoUpdate) return;
      var ai = Animations.GetAnimInfo(CurrentSelect);
      if (ai == null) return;
      ChangedBody();
      ai.bodyConv = null;
      SetInfo();
    }

    private void OnBodyConvIDx2Changed(object sender, EventArgs e) {
      Console.WriteLine("idx2 changed");
      if (SetInfoUpdate) return;
      var ai = Animations.GetAnimInfo(CurrentSelect);
      if (ai == null) return;
      if (BodyConvIdx2.Text == "" && ai.bodyConv == null) return;
      if (ai.bodyConv == null) {        
        ai.bodyConv = new BodyConv(); 
        ChangedBody();
      }
      if (Decode(BodyConvIdx2.Text, out int val)) {
        if (ai.bodyConv.anim2 != val) ChangedBody();
        ai.bodyConv.anim2 = val;
        SetInfo();
        BodyConvIdx2.ForeColor = Color.Black;
      } else {
        BodyConvIdx2.ForeColor = Color.Red;
      }
    }
    private void OnBodyConvIDx3Changed(object sender, EventArgs e) {
      if (SetInfoUpdate) return;
      var ai = Animations.GetAnimInfo(CurrentSelect);
      if (ai == null) return;
      if (BodyConvIdx3.Text == "" && ai.bodyConv == null) return;
      if (ai.bodyConv == null) { 
        ai.bodyConv = new BodyConv(); 
        ChangedBody();
      }
      if (Decode(BodyConvIdx3.Text, out int val)) {
        if (ai.bodyConv.anim3 != val) ChangedBody();
        ai.bodyConv.anim3 = val;
        SetInfo();
        BodyConvIdx3.ForeColor = Color.Black;
      } else {
        BodyConvIdx3.ForeColor = Color.Red;
      }
    }
    private void OnBodyConvIDx4Changed(object sender, EventArgs e) {
      if (SetInfoUpdate) return;
      var ai = Animations.GetAnimInfo(CurrentSelect);
      if (ai == null) return;
      if (BodyConvIdx4.Text == "" && ai.bodyConv == null) return;
      if (ai.bodyConv == null) { 
        ai.bodyConv = new BodyConv(); 
        ChangedBody();
      }
      if (Decode(BodyConvIdx4.Text, out int val)) {
        if (ai.bodyConv.anim4 != val) ChangedBody();
        ai.bodyConv.anim4 = val;
      SetInfo();
        BodyConvIdx4.ForeColor = Color.Black;
    } else {
        BodyConvIdx4.ForeColor = Color.Red;
      }
    }
    private void OnBodyConvIDx5Changed(object sender, EventArgs e) {
      if (SetInfoUpdate) return;
      var ai = Animations.GetAnimInfo(CurrentSelect);
      if (ai == null) return;
      if (BodyConvIdx5.Text == "" && ai.bodyConv == null) return;
      if (ai.bodyConv == null) { 
        ai.bodyConv = new BodyConv(); 
        ChangedBody();
      }
      if (Decode(BodyConvIdx5.Text, out int val)) {
        if (ai.bodyConv.anim5 != val) ChangedBody();
        ai.bodyConv.anim5 = val;
      SetInfo();
        BodyConvIdx5.ForeColor = Color.Black;
    } else {
        BodyConvIdx5.ForeColor = Color.Red;
      }
    }
    private void OnBodyConvIDx6Changed(object sender, EventArgs e) {
      if (SetInfoUpdate) return;
      var ai = Animations.GetAnimInfo(CurrentSelect);
      if (ai == null) return;
      if (BodyConvIdx6.Text == "" && ai.bodyConv == null) return;
      if (ai.bodyConv == null) { 
        ai.bodyConv = new BodyConv(); 
        ChangedBody();
      }
      if (Decode(BodyConvIdx6.Text, out int val)) {
        if (ai.bodyConv.anim6 != val) ChangedBody();
        ai.bodyConv.anim6 = val;
        SetInfo();
        BodyConvIdx6.ForeColor = Color.Black;
      } else {
        BodyConvIdx6.ForeColor = Color.Red;
      }
    }



    private void OnBodyConvCmntChanged(object sender, EventArgs e) {
      if (SetInfoUpdate) return;
      var ai = Animations.GetAnimInfo(CurrentSelect);
      if (ai == null) return;
      if (BodyConvCmnt.Text == "" && ai.bodyConv == null) return;
      if (ai.bodyConv == null) { ai.bodyConv = new BodyConv(); }
      if (ai.bodyConv.comment != BodyConvCmnt.Text) ChangedBody();
      ai.bodyConv.comment = BodyConvCmnt.Text;
      SetInfo();
      TreeNode node = TreeViewMobs.SelectedNode;
      if (node is ActionTreeNode) node = node.Parent;
      GenTreeActions((int)node.Tag, node, ai);
    }
    //--
    private void MobTypeTypeChanged(object sender, EventArgs e) {
      
      if (SetInfoUpdate) return;
      AnimInfo ai = Animations.GetAnimInfo(CurrentSelect);
      if (ai == null) return;
      if (ai.mobTypes == null && MobTypeType.Text == MobTypes.MobType.UNKNOWN.ToString()) return;
      if (ai.mobTypes == null) { 
        ai.mobTypes = new MobTypes();
        ChangedBody();
      }
      ai.Load();
      var org=ai.mobTypes.type;
      Enum.TryParse(MobTypeType.Text, out ai.mobTypes.type);
      if (org != ai.mobTypes.type) ChangedBody();
      SetInfo();
      TreeNode node = TreeViewMobs.SelectedNode;
      if (node is ActionTreeNode) node = node.Parent;
      GenTreeActions((int)node.Tag, node, ai);
    }

    //int Get

    private void MobTypeFlagChanged(object sender, EventArgs e) {

      if (SetInfoUpdate) return;
      var ai = Animations.GetAnimInfo(CurrentSelect);
      if (ai == null) return;
      uint val = 0;
      for (int i=0;i<32;i++) if (MobTypeFlagChk[i].Checked) val |= 1u << i;
      if (val == 0 && ai.mobTypes.flags == 0) return;
      if (ai.mobTypes == null) { 
        ai.mobTypes = new MobTypes();
        ChangedBody();
      }
      if (ai.mobTypes.flags != (Ultima.MobTypes.MobTypeFlags)val)       ChangedBody();
      ai.mobTypes.flags = (Ultima.MobTypes.MobTypeFlags)val;
      MobTypeFlagTxt.Text = ai.mobTypes.flags.ToString();
      SetInfo();
    }

    private void OnMobTypeCmntChanged(object sender, EventArgs e) {
      if (SetInfoUpdate) return;
      var ai = Animations.GetAnimInfo(CurrentSelect);
      if (ai == null) return;
      if (MobTypeCmnt.Text == "" && ai.mobTypes == null) return;
      if (ai.mobTypes == null) { ai.mobTypes = new MobTypes(); ChangedBody();}
      if (ai.mobTypes.comment != MobTypeCmnt.Text) ChangedBody();
      ai.mobTypes.comment = MobTypeCmnt.Text;
      SetInfo();
      TreeNode node = TreeViewMobs.SelectedNode;
      if (node is ActionTreeNode) node = node.Parent;
      GenTreeActions((int)node.Tag, node, ai);
    }

    private void OnMobTypeXtraChanged(object sender, EventArgs e) {

      if (SetInfoUpdate) return;
      var ai = Animations.GetAnimInfo(CurrentSelect);
      if (ai == null) return;
      if (MobTypeXtra.Text == "" && ai.mobTypes == null) return;
      if (ai.mobTypes == null) { ai.mobTypes = new MobTypes(); ChangedBody();}
      if (MobTypeXtra.Text=="") { 
        ChangedBody();
        ai.mobTypes.hasXtra = false;
        SetInfo();
        MobTypeXtra.ForeColor = Color.Black;
        return;  
        }

      if (uint.TryParse(MobTypeXtra.Text, NumberStyles.HexNumber, CultureInfo.CurrentCulture, out uint val)) {
        if (val != ai.mobTypes.xtra) ChangedBody();
        ai.mobTypes.xtra = val;
        ai.mobTypes.hasXtra = true;
        SetInfo();
        MobTypeXtra.ForeColor = Color.Black;
      } else {
        MobTypeXtra.ForeColor = Color.Red;
      }

    }
    //--
    private void FileTypeChanged(object sender, EventArgs e) {
      if (SetInfoUpdate) return;
      var ai = Animations.GetAnimInfo(CurrentSelect);
      if (ai == null) return;
      ai.Load();
      var old = ai.filetype;
      Enum.TryParse(FileTypeCB.Text, out ai.filetype);
      if (old != ai.filetype) {
        Changed(old);
        Changed(ai.filetype);
        ai.Dirty = true;
      }
      SetInfo();
      TreeNode node = TreeViewMobs.SelectedNode;
      if (node is ActionTreeNode) node = node.Parent;
      GenTreeActions((int)node.Tag, node, ai);
    }
    //-END------Info TAB------------------------------------------

    TreeNode m_Category = null;
    public TreeNode Category {
      get => m_Category;
      private set {
        if (value == m_Category) return;
        m_Category = value;
        LoadTreeView();
      }
    }

    bool m_slow = false;
    public bool Slow { 
    get => m_slow;
    
     set {
        m_slow = value;
        if (m_Timer != null) m_Timer.Interval = m_slow ? 500 : 200;

      }
    }

    public Frames Frames { get; set; }
    public Frames RiderFrames { get; set; }

    Frames GetFrames(int body,int action,int face,int hue) {
      Frames r = null;
      var ai = Animations.GetAnimInfo(body);
      if (ai == null) return null;
      if (hue != 0) {
        r = ai.GetAnimation(action, face, hue);
      } else {
         r = ai.GetAnimation(action, face);
      }
      return r;
    }

    private void SetPicture() {
      if (CurrentSelect != 0) {
        var ai = Animations.GetAnimInfo(CurrentSelect);
        Frames = GetFrames(CurrentSelect, m_CurrentSelectAction,facing, customHue);
        int act = 25;
        switch (m_CurrentSelectAction) {
        case 0: //animal walk
        case 29:
        case 23: //human
          act = 23; //walk
          break;
        case 1: //animal run
        case 30:
        case 24: //human
          act = 24; //run
          break;
        case 2: //animal idle
        case 31:
        case 25: //human
        default:
          act = 25; //idle
          break;
        }
        //Console.WriteLine("sp 3 {0} -> {1}", m_CurrentSelectAction,act);
        RiderFrames = GetFrames(400, act, facing, 0);
        DefHue = customHue;
        if (ai.body != null && ai.body.Alias != -1) {
          BaseGraphicLabel.Text = "BaseGraphic: " + ai.original;
          GraphicLabel.Text = "Graphic: " + ai.body.Alias;
          HueLabel.Text = "Hue: " + ai.body.hue.ToString();
        } else {
          BaseGraphicLabel.Text = "BaseGraphic: " + CurrentSelect.ToString();
          GraphicLabel.Text = "Graphic: " + CurrentSelect.ToString() + String.Format("(0x{0:X})", CurrentSelect);
          HueLabel.Text = "Hue: " + (customHue + 1).ToString();
        }
        if (Animate) {
          //Console.WriteLine("sp 4");
          m_RiderPicture = DoAnimation(RiderFrames,400,0);
          m_MainPicture = DoAnimation(Frames,CurrentSelect,customHue);
        } else {
          //Console.WriteLine("sp 5 {0}",Frames);
          if (Frames != null) {
            //Console.WriteLine("sp 6 ");
            if (Frames[0]!=null && Frames[0].Bitmap != null) {
              //Console.WriteLine("sp 7");
              m_MainPicture = Frames[0];
              //Console.WriteLine("sp 0");
            } else {
              //Console.WriteLine("sp 1");
              m_MainPicture = null;
            }
          } else {
            //Console.WriteLine("sp 2");
            m_MainPicture = null;
          }
          LoadListViewFrames();
        }
      } else {
        Frames = null;
        //Console.WriteLine("sp 3");
        BaseGraphicLabel.Text = "";
        GraphicLabel.Text = "";
        HueLabel.Text = "";
      }
    }



    private Frame DoAnimation(Frames lFrames, int body, int hue) {
      // Frames lFrames = null;
      //Console.WriteLine("da 10");
      //int body = CurrentSelect;

      if (m_Timer == null) {

        //Console.WriteLine("da 11");
        if (lFrames == null) return null;

        int count = lFrames.Length;
        //m_Animation = new Bitmap[count];
        //Console.WriteLine("da 12");

        m_Timer = new Timer();
        Slow = Slow ? true : false; //just to set interval

        m_Timer.Tick += AnimTick;
        m_Timer.Start();

        m_FrameIndex = 0;
        LoadListViewFrames(); // FrameTab neuladen

        if (lFrames[0] != null) {
          //Console.WriteLine("da 14");
          return lFrames[0];
        } else {
          //Console.WriteLine("da 15");
          return null;
        }

      } else {
        //Console.WriteLine("da 20");
        if (lFrames == null) return null;
        //Console.WriteLine("da 21 {0}", m_FrameIndex);
        if (m_FrameIndex >= lFrames.Length) {
          if (lFrames.Length > 0) return lFrames[0];
          //Console.WriteLine("da 22");
          return null;
        }

        if (lFrames[m_FrameIndex] == null) {
          //Console.WriteLine("da 23");
          return null;
        }
        return lFrames[m_FrameIndex];
      }
    }

    private void AnimTick(object sender, EventArgs e) {
      if (Frames == null || Frames.Length == 0) {
        m_Timer.Stop();
        m_Timer.Dispose();
        m_Timer = null;
        m_ImageInvalidated = true;
        return;
      }
      if (tabRight.SelectedTab != animationTab) return;
      ++m_FrameIndex;

      if (m_FrameIndex == Frames.Length) m_FrameIndex = 0;
      m_ImageInvalidated = true;
      MainPictureBox.Invalidate();
    }


    int zoom = 1;
    private void OnClickZoom(object sender, EventArgs e) {
      if (zoom == 1) zoom = 2;
      else if (zoom == 2) zoom = 1;
      else if (zoom == 4) zoom = 1;
      MainPictureBox.Invalidate();
    }

    private void OnClickSlow(object sender, EventArgs e) {
      Slow = !Slow;
      MainPictureBox.Invalidate();
    }

    bool showbox = true;
    private void OnClickShowBox(object sender, EventArgs e) {
      showbox = !showbox;
      MainPictureBox.Invalidate();
    }
    bool showrider = false;
    private void OnClickShowRider(object sender, EventArgs e) {
      showrider = !showrider;
      MainPictureBox.Invalidate();
    }


    void PaintFrame(Graphics newgraph, Frame frame) {
      if (frame == null) return;
      var centerX = MainPictureBox.Width / 4;
      var centerY = MainPictureBox.Height * 3 / 4;
      var drawX = centerX;
      var drawY = centerY;
      drawX += -frame.Center.X * zoom;
      drawY += (-frame.Center.Y - frame.Height) * zoom;
      newgraph.DrawImage(frame.Bitmap, drawX, drawY, frame.Width * zoom, frame.Height * zoom);
    }

    static Pen PenRed = new Pen(Brushes.Red);
    static Pen PenYellow = new Pen(Brushes.Yellow);
    private void OnPaint_Animation(object sender, PaintEventArgs e) {
      Pen pen = PenRed;
      if (m_ImageInvalidated) SetPicture();
      var centerX = MainPictureBox.Width / 4;
      var centerY = MainPictureBox.Height * 3 / 4;
      var drawX = centerX;
      var drawY = centerY;
      if (m_MainPicture != null) {
        drawX += -m_MainPicture.Center.X * zoom;
        drawY += (-m_MainPicture.Center.Y - m_MainPicture.Height) * zoom;
      } else {
        pen = PenYellow;
      }
      pen.Width = zoom;
      if (showbox) {
        e.Graphics.DrawLine(pen, new Point(centerX, centerY - 22 * zoom), new Point(centerX - 22 * zoom, centerY));
        e.Graphics.DrawLine(pen, new Point(centerX, centerY - 22 * zoom), new Point(centerX + 22 * zoom, centerY));
        e.Graphics.DrawLine(pen, new Point(centerX, centerY + 22 * zoom), new Point(centerX - 22 * zoom, centerY));
        e.Graphics.DrawLine(pen, new Point(centerX, centerY + 22 * zoom), new Point(centerX + 22 * zoom, centerY));
      }
      //Console.WriteLine("onpaint {0} {1}", destRect, m_MainPicture.Center);
      string str = string.Format("{0} {1} {2}", facing, m_FrameIndex,m_MainPicture==null?"empty":"");
      e.Graphics.DrawString(str, Font, Brushes.Black, new PointF(0, 0));
      // e.Graphics.DrawImage(m_MainPicture.Bitmap, drawX, drawY, m_MainPicture.Width * zoom, m_MainPicture.Height * zoom);
      if (m_MainPicture!=null) PaintFrame(e.Graphics, m_MainPicture);
      if (showrider && m_RiderPicture!=null) PaintFrame(e.Graphics, m_RiderPicture);
      if (showbox) {
        e.Graphics.DrawLine(pen, new Point(centerX - zoom, centerY - zoom), new Point(centerX + zoom, centerY + zoom));
        e.Graphics.DrawLine(pen, new Point(centerX - zoom, centerY + zoom), new Point(centerX + zoom, centerY - zoom));
      }
    }

    private void TreeViewMobs_AfterSelect(object sender, TreeViewEventArgs e) {
      string xxx = "";
      int body = -1;
      int action = -1;
      TreeNode l1 = null, l2 = null, l3 = null;
      if (e.Node.Parent != null) {
        if (e.Node.Parent.Parent != null) {
          l3 = e.Node;
          l2 = e.Node.Parent;
          l1 = e.Node.Parent.Parent;
        } else {
          l1 = e.Node.Parent;
          l2 = e.Node;
          body = ((int)e.Node.Tag);
        }
      } else {
        l1 = e.Node;
      }
      xxx = l1.Name;
      if (l2 != null) body = ((int)l2.Tag);
      if (l3 != null) action = (int)l3.Tag;
      Category = l1;
      if (body == -1) {
        //recurse
        TreeViewMobs.SelectedNode = e.Node.Nodes[0];
      } else {
        if (action == -1) {
          action = Animations.bodyInfo.data[body].GetFirstAction();
        }
        m_CurrentSelectAction = action == -1 ? 0 : action;
        CurrentSelect = body;
      }
    }

    private void Animate_Click(object sender, EventArgs e) {
      Animate = !Animate;
    }





    private bool LoadXml() {


      string path = FiddlerControls.Options.AppDataPath;

      //string FileName = Path.Combine(path, "Animationlist.xml");
      //if (!(File.Exists(FileName)))
      //  return false;
      TreeViewMobs.BeginUpdate();
      TreeViewMobs.Nodes.Clear();


      //XmlDocument dom = new XmlDocument();
      //dom.Load(FileName);
      //XmlElement xMobs = dom["Graphics"];
      List<TreeNode> nodes = new List<TreeNode>();

      TreeNode mobs, node;
      mobs = new TreeNode("Mobs");
      mobs.Name = "Mobs";
      mobs.Tag = -1;
      nodes.Add(mobs);

      TreeNode equipment = new TreeNode("Equipment");
      equipment.Name = "Equipment";
      equipment.Tag = -2;
      nodes.Add(equipment);

      TreeNode xtra = new TreeNode("Xtra");
      xtra.Name = "Xtra";
      xtra.Tag = -3;
      nodes.Add(xtra);



      foreach (KeyValuePair<int, AnimInfo> vv in Animations.bodyInfo.data) {
        AnimInfo ai = Animations.GetAnimInfo(vv.Key);
        if (ai == null) ai = vv.Value;
        //Console.WriteLine("anim {0} {1}", vv.Key, ai);

        TreeNode tgt = xtra;
        MobTypes.MobType type = ai.GetAnimType();
        if (ai.IsEmpty()) {
          tgt = mobs;
        } else if (vv.Key >= Animations.NUM_ANIM) {
          tgt = xtra;
        } else         if (type==MobTypes.MobType.EQUIPMENT){
          tgt = equipment;
        } else if (type>=0) {
          tgt = mobs;
        }
        //Console.WriteLine("anim {0}", type);


        node = new AnimTreeNode();
        GenTreeActions(vv.Key,node,ai);
        tgt.Nodes.Add(node);
      }

      TreeViewMobs.Nodes.AddRange(nodes.ToArray());
      nodes.Clear();
      TreeViewMobs.EndUpdate();
      return true;
    }

    void GenTreeActions(int key, TreeNode node,AnimInfo ai) {

      string name = string.Format("anim {0} {1}", key, ai.original);
      if (ai.mobTypes != null && ai.mobTypes.comment != "") name = ai.mobTypes.comment;
      else if (ai.bodyConv != null && ai.bodyConv.comment != "") name = ai.bodyConv.comment;
      node.Text = name;

      var type = ai.GetAnimType();
      node.Tag =  key;
      node.ToolTipText = ai.GetDesc1();
      node.ContextMenuStrip = animCtxMenu;
      node.Nodes.Clear();
      node.ForeColor = Color.Black;
      node.BackColor = Color.White;
      if (ai.IsEmpty()) node.BackColor = Color.LightGray;
      else if (ai.body != null) node.ForeColor = Color.Blue;
      else if (ai.mobTypes==null) node.ForeColor = Color.Red;
      else if (ai.GetFileType() == Storage.UNKNOWN || ai.GetFileType() == Storage.UOPS) node.BackColor = Color.Coral;

      if (type == MobTypes.MobType.EQUIPMENT) type = MobTypes.MobType.HUMAN;
      if (type == MobTypes.MobType.UNKNOWN) type = MobTypes.MobType.HUMAN;
      if (ai.mobTypes != null && ai.mobTypes.IsUOP && type == MobTypes.MobType.ANIMAL) type = MobTypes.MobType.UOP_MONSTER;
      if (ai.mobTypes != null && ai.mobTypes.IsUOP && type == MobTypes.MobType.MONSTER) type = MobTypes.MobType.UOP_MONSTER;


      //Console.WriteLine("type {0} {1} {2}",  ai.original, type);
      for (int i = 0; i < AnimNames[(int)type].GetLength(0); i++) {
        string str= "";
        Color bcol = Color.Cyan;
        int menu = 0;
        if (ai.IsActionDefined(i)) {
          str = "a";
          bcol = Color.LightBlue;
          menu += 1;
        }
        if (ai.animationSequence != null && ai.animationSequence.Defined(i)) {
          str += "s";
          menu += 2;
        }
        ContextMenuStrip ctxm = null;
        switch(menu) {
        case 0: ctxm = actionCtxMenu; break;
        case 1: ctxm = actionCtxMenuAction; break;
        case 2: ctxm = actionCtxMenuSeq; break;
        case 3: ctxm = actionCtxMenuActionSeq; break;
        }
        if (str!="") str="("+str+")";
        if (ai.animationSequence!=null && ai.animationSequence.GetReplacement(i)!=-1) {
          var kk = ai.animationSequence.GetReplacement(i);
          TreeNode typenode = new ActionTreeNode(i.ToString() + "-> " + kk + " " + AnimNames[(int)type][i]+ str);
          typenode.Tag = i;
          typenode.BackColor = bcol;
          typenode.ContextMenuStrip = ctxm;
          typenode.ForeColor = Color.DarkGreen;
          if (!ai.IsActionDefined(kk)) typenode.ForeColor = Color.Orange;
          if (ai.IsActionDefined(i)) typenode.ForeColor = Color.Red;
          node.Nodes.Add(typenode);
        } else if (ai.IsActionDefined(i)) {
          TreeNode typenode = new ActionTreeNode(i.ToString() + " " + AnimNames[(int)type][i] + str);
          typenode.Tag = i;
          typenode.BackColor = bcol;
          typenode.ContextMenuStrip = ctxm;
          if (ai.animationSequence != null && ai.animationSequence.Defined(i)) typenode.ForeColor = Color.DarkGreen;
          node.Nodes.Add(typenode);
        } else {
          TreeNode typenode = new ActionTreeNode(i.ToString() + " " + AnimNames[(int)type][i] + str);
          typenode.Tag = i;
          typenode.BackColor = bcol;
          typenode.ContextMenuStrip = ctxm;
          node.Nodes.Add(typenode);
        }
      }
    }






    private void LoadTreeView() {
      //Console.WriteLine("llv 1");
      thumbs.BeginUpdate();
      thumbs.Clear();
      if (Category == null) {
        thumbs.EndUpdate();
        return;
      }
      //Console.WriteLine("llv 2");
      // ListViewItem item;
      foreach (TreeNode node in Category.Nodes) {
        int tag = ((int)node.Tag);
        //int hue = -1;
        //Console.WriteLine("llv 3 {0}", tag);

        //var act = Animations.bodyInfo.data[tag].GetFirstAction();
        //if (act == -1) act = -1;
        AnimInfo ai = Animations.GetAnimInfo(tag);
        if (ai == null) continue;
        var act=ai.GetFirstAction();
        
        //Console.WriteLine("llv 4 {0}", ai);

        Frames = ai.GetAnimation(act, 1);
        //Console.WriteLine("llv 6");

        if (Frames != null && Frames.Length > 0) {
          //Console.WriteLine("llv 5");
          Bitmap bmp = null;
          if (Frames[0] != null) bmp = Frames[0].Bitmap;
          else bmp = new Bitmap(1,1);
          //Console.WriteLine("#1234 {0} {1}",tag,act);
          //Console.WriteLine("#1235 {0} {1}", bmp.Width, bmp.Height);
          thumbs.Add(bmp, node, "(" + tag + ")");
        }
      }
      thumbs.EndUpdate();
      //Console.WriteLine("llv 10");
    }

    private void thumbs_selectChanged(object sender, EventArgs e) {
      var pictureBox = (PictureBox)sender;
      TreeViewMobs.SelectedNode = (System.Windows.Forms.TreeNode)pictureBox.Tag;
    }

   // private void thumbs_DoubleClick(object sender, MouseEventArgs e) {
   //   tabRight.SelectTab(animationTab);
   // }
    /*
        private void thumbs_drawItem(object sender, DrawListViewItemEventArgs e)
        {
            int graphic = (int)e.Item.Tag;
            int hue = 0;
            frames = Animations.GetAnimation(graphic, 0, 1, ref hue, false, true);

            if (frames == null)
                return;
            Bitmap bmp = frames[0].Bitmap;
            int width = bmp.Width;
            int height = bmp.Height;
            if (width > e.Bounds.Width)
                width = e.Bounds.Width;

            if (height > e.Bounds.Height)
                height = e.Bounds.Height;
      Console.WriteLine("thumb {0}: {1} {2} {3} {4}", graphic, bmp.Width, bmp.Height,width,height);

      e.Graphics.DrawImage(bmp, e.Bounds.X, e.Bounds.Y, width, height);
            e.DrawText(TextFormatFlags.Bottom | TextFormatFlags.HorizontalCenter);
            if (thumbs.SelectedItems.Contains(e.Item))
                e.DrawFocusRectangle();
            else
                e.Graphics.DrawRectangle(new Pen(Color.Gray), e.Bounds.X, e.Bounds.Y, e.Bounds.Width, e.Bounds.Height);
        }
        */

    private HuePopUp showform = null;
    private void OnClick_Hue(object sender, EventArgs e) {
      if ((showform == null) || (showform.IsDisposed)) {
        if (customHue == 0)
          showform = new HuePopUp(this, DefHue + 1);
        else
          showform = new HuePopUp(this, customHue - 1);
        showform.TopMost = true;
        showform.Show();
      }
    }

    private void LoadListViewFrames() {
      framesListView.BeginUpdate();
      framesListView.Clear();
      //Console.WriteLine("llvf");
      if (Frames != null) for (int frame = 0; frame < Frames.Length; ++frame) {
          //Console.WriteLine("llvf {0}",frame);
          if (Frames[frame] == null) continue;
          framesListView.Add(Frames[frame].Bitmap, frame, frame.ToString());
        }
      framesListView.EndUpdate();
    }
    /*
        private void Frames_ListView_DrawItem(object sender, DrawListViewItemEventArgs e)
        {
            Bitmap bmp = m_Animation[(int)e.Item.Tag];
            int width = bmp.Width;
            int height = bmp.Height;

            if (width > e.Bounds.Width)
                width = e.Bounds.Width;

            if (height > e.Bounds.Height)
                height = e.Bounds.Height;

            e.Graphics.DrawImage(bmp, e.Bounds.X, e.Bounds.Y, width, height);
            e.DrawText(TextFormatFlags.Bottom | TextFormatFlags.HorizontalCenter);
            e.Graphics.DrawRectangle(new Pen(Color.Gray), e.Bounds.X, e.Bounds.Y, e.Bounds.Width, e.Bounds.Height);
        }
        */
    private void OnScrollFacing(object sender, EventArgs e) {
      facing = (FacingBar.Value - 3) & 7;
      CurrentSelect = CurrentSelect;
    }

    private void OnClick_Sort(object sender, EventArgs e) {
      sortalpha = !sortalpha;
      TreeViewMobs.BeginUpdate();
      if (!sortalpha)
        TreeViewMobs.TreeViewNodeSorter = new GraphicSorter();
      else
        TreeViewMobs.TreeViewNodeSorter = new AlphaSorter();
      TreeViewMobs.Sort();
      TreeViewMobs.EndUpdate();
      LoadTreeView();
    }

    private void OnClickRemoveAnim(object sender, EventArgs e) {
      Console.WriteLine("remove anim");
     // if (TreeViewMobs.SelectedNode != null) {
        TreeNode node = rcn;
        if (node.Parent == null) return;
        if ((node.Parent.Name != "Mobs") && (node.Parent.Name != "Equipment")) node = node.Parent;
        int idx = ((int)node.Tag);
        DialogResult result =
            MessageBox.Show(String.Format("Are you sure to remove 0x{0:X}", idx),
            "Remove",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);
        if (result == DialogResult.Yes) {
          node.Remove();
          AnimInfo ai = Animations.GetAnimInfo(idx);
          Changed(ai.filetype);
          ai.Dirty = true;
          Animations.RemoveAnim(idx);
          LoadTreeView();
        }
    //  }
    }
    private void OnClickExportToVD(object sender, EventArgs e) {
      Console.WriteLine("export vd");
      //if (TreeViewMobs.SelectedNode == null) return;

      TreeNode node = rcn;//TreeViewMobs.SelectedNode;
        int idx = ((int)node.Tag);
        string path = FiddlerControls.Options.OutputPath;
        string FileName = Path.Combine(path, String.Format("anim_0x{0:X}.vd", idx));
        AnimInfo ai = Animations.GetAnimInfo(idx);
        ai.ExportToVD(FileName);
        MessageBox.Show(
        String.Format("Animation saved to {0}", FileName),
        "Export",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information,
        MessageBoxDefaultButton.Button1);

    }
    private void OnClickImportFromVD(object sender, EventArgs e) {
      // if (TreeViewMobs.SelectedNode == null) return;
      TreeNode node = rcn; //TreeViewMobs.SelectedNode;
      int CurrBody = ((int)node.Tag);
      using (OpenFileDialog dialog = new OpenFileDialog()) {
        dialog.Multiselect = false;
        dialog.Title = "Choose vd file";
        dialog.CheckFileExists = true;
        dialog.Filter = "vd files (*.vd)|*.vd";
        if (dialog.ShowDialog() == DialogResult.OK) {
          AnimInfo ai = Animations.GetAnimInfo(CurrBody);
          int animlength = ai.GetActionCount();

          int currtype = animlength == 22 ? 0 :
                         animlength ==  9 ? 0 :
                         animlength == 13 ? 1 : 
                                            2;
          using (FileStream fs = new FileStream(dialog.FileName, FileMode.Open, FileAccess.Read, FileShare.Read)) {
            using (BinaryReader bin = new BinaryReader(fs)) {
              int filetype = bin.ReadInt16();
              if (filetype != 6) {
                MessageBox.Show(
                    "Not an Anim File.",
                    "Import",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button1);
                return;
              }
            }
            Changed(ai.filetype);
            ai.LoadFromVD(dialog.FileName);
            Changed(ai.filetype);
          }
          Animations.bodyInfo.Extend();

          GenTreeActions((int)node.Tag, node, ai);
          SetInfo();
          //Options.ChangedUltimaClass["Animations"] = true;
     
          //AfterSelectTreeView(this, null);
          MessageBox.Show(
                          "Finished",
                          "Import",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Information,
                          MessageBoxDefaultButton.Button1);
        }
      }

    }
    private void OnClickExportToUOPatch(object sender, EventArgs e) {
      Console.WriteLine("export uop");
      //if (TreeViewMobs.SelectedNode == null) return;

      TreeNode node = rcn;//TreeViewMobs.SelectedNode;
      int idx = ((int)node.Tag);
      string path = FiddlerControls.Options.OutputPath;
      string FileName = Path.Combine(path, String.Format("anim_0x{0:X}.uop", idx));
      AnimInfo ai = Animations.GetAnimInfo(idx);
      ai.ExportToUOPatch(FileName);
      MessageBox.Show(
      String.Format("Animation saved to {0}", FileName),
      "Export",
      MessageBoxButtons.OK,
      MessageBoxIcon.Information,
      MessageBoxDefaultButton.Button1);

    }

    private void OnClickImportFromUOPatch(object sender, EventArgs e) {
      //if (TreeViewMobs.SelectedNode == null) return;
      TreeNode node = rcn; //TreeViewMobs.SelectedNode;
      int CurrBody = ((int)node.Tag);
      using (OpenFileDialog dialog = new OpenFileDialog()) {
        dialog.Multiselect = false;
        dialog.Title = "Choose uop file";
        dialog.CheckFileExists = true;
        dialog.Filter = "uop files (*.uop)|*.uop";
        if (dialog.ShowDialog() == DialogResult.OK) {
          AnimInfo ai = Animations.GetAnimInfo(CurrBody);
          int animlength = ai.GetActionCount();

          int currtype = animlength == 22 ? 0 :
                         animlength ==  9 ? 0 :
                         animlength == 13 ? 1 : 
                                            2;
          string res="??";
          using (FileStream fs = new FileStream(dialog.FileName, FileMode.Open, FileAccess.Read, FileShare.Read)) {
            using (BinaryReader bin = new BinaryReader(fs)) {
              char c0 = bin.ReadChar(); //'U'
              char c1 = bin.ReadChar(); //'O'
              char c2 = bin.ReadChar(); //'P'
              byte c3 = bin.ReadByte(); //4
              if (c0 != 'U' || c1 != 'O' || c2 != 'P' || c3 != 4) {
                MessageBox.Show(
                    "Not an Anim File.",
                    "Import",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button1);
                return;
              }
            }
            Changed(ai.filetype);
            res =ai.LoadFromUOPatch(dialog.FileName, Options.OutputPath);
            Changed(ai.filetype);
          }

          GenTreeActions((int)node.Tag, node, ai);
          SetInfo();
          Options.ChangedUltimaClass["Animations"] = true;
          //AfterSelectTreeView(this, null);
          MessageBox.Show(
                          res,
                          "Import",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Information,
                          MessageBoxDefaultButton.Button1);
        }
      }
    }

    private void OnClickImportFromFolder(object sender, EventArgs e) {

      //if (TreeViewMobs.SelectedNode == null) return;
      TreeNode node = rcn; //TreeViewMobs.SelectedNode;
      int CurrBody = ((int)node.Tag);
      using (FolderBrowserDialog dialog = new FolderBrowserDialog()) {

        if (dialog.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.SelectedPath)) {
          AnimInfo ai = Animations.GetAnimInfo(CurrBody);
          Changed(ai.filetype);
          string res=ai.LoadFromFolder(dialog.SelectedPath);
          Changed(ai.filetype);
          GenTreeActions((int)node.Tag, node, ai);
          SetInfo();
          Options.ChangedUltimaClass["Animations"] = true;
          //AfterSelectTreeView(this, null);
          MessageBox.Show(
                          res,
                          "Import",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Information,
                          MessageBoxDefaultButton.Button1);
        }
      }
    }

    private void OnClickExportToFolder(object sender, EventArgs e) {

      Console.WriteLine("export folder");
      //if (TreeViewMobs.SelectedNode == null) return;
     // Console.WriteLine("ocetf 1a");

      TreeNode node = rcn;//TreeViewMobs.SelectedNode;
      //Console.WriteLine("ocetf 1b");
      int idx = ((int)node.Tag);
      //Console.WriteLine("ocetf 1c {0} ",node.Tag);
      string path = FiddlerControls.Options.OutputPath;
      string fname = Path.Combine(path, String.Format("anim{0,0:D5}", idx));
      //Console.WriteLine("ocetf 2 {0}",fname);
      AnimInfo ai = Animations.GetAnimInfo(idx);
      //Console.WriteLine("ocetf 3 {0}",ai==null);
      ai.ExportToFolder(fname);
      //Console.WriteLine("ocetf 4");
      MessageBox.Show(
      String.Format("Animation saved to {0}", fname),
      "Export",
      MessageBoxButtons.OK,
      MessageBoxIcon.Information,
      MessageBoxDefaultButton.Button1);
      //Console.WriteLine("ocetf 5");


    }

    ProgressBar pg;
    private void onClickSave(object sender, EventArgs e) {
      BackgroundWorker work = new BackgroundWorker();
      work.DoWork += SaveWork;
      work.ProgressChanged += SaveProgress;
      work.RunWorkerCompleted += SaveCompleted;
      pg = new ProgressBar(94, "Export Animations", false);
      pg.Show();
      Console.WriteLine("start worker");
      work.WorkerReportsProgress = true;
      work.RunWorkerAsync();
      

      //Animations.SaveBodyDef(str);
      //save bodyconv.def
      //save mobtype.def
      //animationsequence
    }

    private void SaveCompleted(object sender, RunWorkerCompletedEventArgs e) {
      Console.WriteLine("worker completed");
      pg.Dispose();
      MessageBox.Show(
      String.Format("Saved to {0}", Options.OutputPath),
      "Export",
      MessageBoxButtons.OK,
      MessageBoxIcon.Information,
      MessageBoxDefaultButton.Button1);
    }

    private void SaveProgress(object sender, ProgressChangedEventArgs e) {
      Console.WriteLine("worker progress");
      FiddlerControls.Events.FireProgressChangeEvent(e.ProgressPercentage);
      //resultLabel.Text = (e.ProgressPercentage.ToString() + "%");
    }

    private void SaveWork(object sender, DoWorkEventArgs e) {
      Console.WriteLine("worker working");
      try {
        BackgroundWorker worker = sender as BackgroundWorker;

        string str = Options.OutputPath;
        var k = DateTime.Now;
        if (Options.ChangedUltimaClass["Anim uop1"]) Animations.Save(AnimInfo.Storage.UOP1, str);
        Options.ChangedUltimaClass["Anim uop1"] = false;
        worker.ReportProgress(10);
        var l = DateTime.Now;
        Console.WriteLine("save uop2 {0}", l - k);
        k = l;
        if (Options.ChangedUltimaClass["Anim uop2"]) Animations.Save(AnimInfo.Storage.UOP2, str);
        Options.ChangedUltimaClass["Anim uop2"] = false;
        worker.ReportProgress(10);
        l = DateTime.Now;
        Console.WriteLine("save uop3 {0}", l - k);
        k = l;
        if (Options.ChangedUltimaClass["Anim uop3"]) Animations.Save(AnimInfo.Storage.UOP3, str);
        Options.ChangedUltimaClass["Anim uop3"] = false;
        worker.ReportProgress(10);
        l = DateTime.Now;
        Console.WriteLine("save uop4 {0}", l - k);
        k = l;
        if (Options.ChangedUltimaClass["Anim uop4"]) Animations.Save(AnimInfo.Storage.UOP4, str);
        Options.ChangedUltimaClass["Anim uop4"] = false;
        worker.ReportProgress(10);
        l = DateTime.Now;
        Console.WriteLine("save uop5 {0}", l - k);
        k = l;
        if (Options.ChangedUltimaClass["Anim uop5"]) Animations.Save(AnimInfo.Storage.UOP5, str);
        Options.ChangedUltimaClass["Anim uop5"] = false;
        worker.ReportProgress(10);
        l = DateTime.Now;
        Console.WriteLine("save uop6 {0}", l - k);
        k = l;
        if (Options.ChangedUltimaClass["Anim uop6"]) Animations.Save(AnimInfo.Storage.UOP6, str);
        Options.ChangedUltimaClass["Anim uop6"] = false;
        worker.ReportProgress(10);
        l = DateTime.Now;
        Console.WriteLine("save uop7 {0}", l - k);
        k = l;

        if (Options.ChangedUltimaClass["Anim mul1"]) Animations.Save(AnimInfo.Storage.ANIM, str);
        Options.ChangedUltimaClass["Anim mul1"] = false;
        worker.ReportProgress(10);
        l = DateTime.Now;
        Console.WriteLine("save anim {0}", l - k);
        k = l;
        if (Options.ChangedUltimaClass["Anim mul2"]) Animations.Save(AnimInfo.Storage.ANIM2, str);
        Options.ChangedUltimaClass["Anim mul2"] = false;
        worker.ReportProgress(10);
        l = DateTime.Now;
        Console.WriteLine("save anim2 {0}", l - k);
        k = l;
        if (Options.ChangedUltimaClass["Anim mul3"]) Animations.Save(AnimInfo.Storage.ANIM3, str);
        Options.ChangedUltimaClass["Anim mul3"] = false;
        worker.ReportProgress(10);
        l = DateTime.Now;
        Console.WriteLine("save anim3{0}", l - k);
        k = l;
        if (Options.ChangedUltimaClass["Anim mul4"]) Animations.Save(AnimInfo.Storage.ANIM4, str);
        Options.ChangedUltimaClass["Anim mul4"] = false;
        worker.ReportProgress(10);
        l = DateTime.Now;
        Console.WriteLine("save anim4 {0}", l - k);
        k = l;
        if (Options.ChangedUltimaClass["Anim mul5"]) Animations.Save(AnimInfo.Storage.ANIM5, str);
        Options.ChangedUltimaClass["Anim mul5"] = false;
        worker.ReportProgress(10);
        l = DateTime.Now;
        Console.WriteLine("save anim5 {0}", l - k);
        k = l;
        if (Options.ChangedUltimaClass["Anim mul6"]) Animations.Save(AnimInfo.Storage.ANIM6, str);
        Options.ChangedUltimaClass["Anim mul6"] = false;
        worker.ReportProgress(10);
        l = DateTime.Now;
        Console.WriteLine("save anim6 {0}", l - k);
        k = l;
        //save body.def
        BodyInfo.SaveBody(str);
        worker.ReportProgress(1);
        l = DateTime.Now;
        Console.WriteLine("save body {0}", l - k);
        k = l;
        BodyInfo.SaveBodyDef(str);
        worker.ReportProgress(1);
        l = DateTime.Now;
        Console.WriteLine("save bodydef {0}", l - k);
        k = l;
        BodyInfo.SaveMobTypes(str);
        worker.ReportProgress(1);
        l = DateTime.Now;
        Console.WriteLine("save mobtypes {0}", l - k);
        Options.ChangedUltimaClass["mobtypes.txt/body.def/bodyconv.def"]= false;
        k = l;
        BodyInfo.SaveAnimationSequence(str);
        worker.ReportProgress(1);
        l = DateTime.Now;
        Console.WriteLine("save animsequences {0}", l - k);
        k = l;
        Options.ChangedUltimaClass["Animations"] = false;
      } catch(Exception ex) {
        Console.WriteLine("worker... {0}", ex);
      }
    }

    TreeNode rcn = null;
    private void MouseClickTree(object sender, MouseEventArgs e) {
      //Console.WriteLine("click {0} {1}", sender, e);
      if (e is TreeNodeMouseClickEventArgs tnmcea) {
        rcn = tnmcea.Node;
      }
    }


    private void OnClickRemoveAction(object sender, EventArgs e) {
      Console.WriteLine("remove action");
      //if (TreeViewMobs.SelectedNode != null) {
        TreeNode node = rcn;
        int idx= (int)node.Parent.Tag;
        int act = (int)node.Tag;
        AnimInfo ai = Animations.GetAnimInfo(idx);
        if (ai == null) {
          Console.WriteLine("anim {0} {1} not found", idx, act);
          return;
        }
        ai.RemoveAction(act);
        Changed(ai.filetype);
        GenTreeActions(idx, node.Parent, ai);
        Options.ChangedUltimaClass["Animations"] = true;
        //LoadTreeView();
     // }
    }

    private void OnClickSwapAction(object sender, EventArgs e) {
     // if (TreeViewMobs.SelectedNode != null) {
        TreeNode node = rcn;
        int idx = (int)node.Parent.Tag;
        int act = (int)node.Tag;
        string swap = Prompt.ShowDialog("swap with which?", "Swap");
        if (swap != null) {
          if (int.TryParse(swap, out int vv)) {
            //swap idx with act
            AnimInfo ai = Animations.GetAnimInfo(idx);
            if (ai == null) {
              Console.WriteLine("anim {0} {1} not found", idx, act);
              return;
            }
            ai.SwapAction(act, vv);
            Changed(ai.filetype);
            GenTreeActions(idx, node.Parent, ai);
            Options.ChangedUltimaClass["Animations"] = true;
            //LoadTreeView();
          }
        }
     //}
    }

    private void OnClickRemoveActionSeq(object sender, EventArgs e) {
      //if (TreeViewMobs.SelectedNode != null) {
        TreeNode node = rcn;
        int idx = (int)node.Parent.Tag;
        int act = (int)node.Tag;
        AnimInfo ai = Animations.GetAnimInfo(idx);
        if (ai == null) {
          Console.WriteLine("anim {0} {1} not found", idx, act);
          return;
        }
        ai.RemoveAnimSeq(act);
        //Changed(ai.filetype);
        GenTreeActions(idx, node.Parent, ai);
        Options.ChangedUltimaClass["Animations"] = true;
     // }
    }


    private void OnClickCreateActionSeq(object sender, EventArgs e) {
     // if (TreeViewMobs.SelectedNode != null) {
        TreeNode node = rcn;
        int idx = (int)node.Parent.Tag;
        int act = (int)node.Tag;
        AnimInfo ai = Animations.GetAnimInfo(idx);
        if (ai == null) {
          Console.WriteLine("anim {0} {1} not found", idx, act);
          return;
        }
        ai.CreateAnimSeq(act);
        //Changed(ai.filetype);
        GenTreeActions(idx, node.Parent, ai);
        Options.ChangedUltimaClass["Animations"] = true;
     // }
    }


    private void OnClickSetActionRef(object sender, EventArgs e) {

      Console.WriteLine("node {0}", rcn);
      //Console.WriteLine("sender {0} {1}", sender,e);
     // if (TreeViewMobs.SelectedNode != null) {
        TreeNode node = rcn;
        int idx = (int)node.Parent.Tag;
        int act = (int)node.Tag;
        string swap = Prompt.ShowDialog("refer to which?", "Refer");
        if (swap != null) {
          if (int.TryParse(swap, out int vv)) {
            //swap idx with act
            AnimInfo ai = Animations.GetAnimInfo(idx);
            if (ai == null) {
              Console.WriteLine("anim {0} {1} not found", idx, act);
              return;
            }
            ai.CreateAnimSeqRef(act, vv);
            //Changed(ai.filetype);
            //LoadTreeView
            GenTreeActions(idx, node.Parent, ai);
            Options.ChangedUltimaClass["Animations"] = true;

          }
        }
     // }
    }
    private void OnClickRemoveActionRef(object sender, EventArgs e) {
     // if (TreeViewMobs.SelectedNode != null) {
        TreeNode node = rcn;
        int idx = (int)node.Parent.Tag;
        int act = (int)node.Tag;
        AnimInfo ai = Animations.GetAnimInfo(idx);
        if (ai == null) {
          Console.WriteLine("anim {0} {1} not found", idx, act);
          return;
        }
        ai.RemoveAnimSeqRef(act);
        //Changed(ai.filetype);
        GenTreeActions(idx, node.Parent, ai);
        Options.ChangedUltimaClass["Animations"] = true;
//      }
    }

    private void OnClickAddAction(object sender, EventArgs e) {

    }


    private AnimationEdit animEditEntry;
    private void onClickAnimationEdit(object sender, EventArgs e) {
      if ((animEditEntry == null) || (animEditEntry.IsDisposed)) {
        animEditEntry = new AnimationEdit();
        //animEditEntry.TopMost = true;
        animEditEntry.Show();
      }
    }

    private void onClickAnimationEdit2(object sender, EventArgs e) {
      AnimationEdit2 animationEdit2;

      int body = CurrentSelect;
      //Animations.Translate(ref body);
      int hue = customHue;
      var ai = Animations.GetAnimInfo(body);

      //if ((animationEdit2 == null) || (animationEdit2.IsDisposed)) {
      //Console.WriteLine(m_CurrentSelect);
      //Console.WriteLine(m_CurrentSelectAction);
      //Console.WriteLine(facing);
      if (facing >= 5) return; //ignore if wrong direction
      if (facing < 0) return;
      string str = String.Format("a={0} f={1} d={2}", m_CurrentSelect, m_CurrentSelectAction, facing);

      animationEdit2 = new AnimationEdit2(Frames, str,ai, m_CurrentSelectAction);
      //animEditEntry.TopMost = true;
      //}
      //set selection
      animationEdit2.Show();
    }


    /*
    private void RewriteXML(object sender, EventArgs e) {
      TreeViewMobs.BeginUpdate();
      TreeViewMobs.TreeViewNodeSorter = new GraphicSorter();
      TreeViewMobs.Sort();
      TreeViewMobs.EndUpdate();

      string filepath = FiddlerControls.Options.AppDataPath;

      string FileName = Path.Combine(filepath, "Animationlist.xml");

      XmlDocument dom = new XmlDocument();
      XmlDeclaration decl = dom.CreateXmlDeclaration("1.0", "utf-8", null);
      dom.AppendChild(decl);
      XmlElement sr = dom.CreateElement("Graphics");
      XmlComment comment = dom.CreateComment("Entries in Mob tab");
      sr.AppendChild(comment);
      comment = dom.CreateComment("Name=Displayed name");
      sr.AppendChild(comment);
      comment = dom.CreateComment("body=Graphic");
      sr.AppendChild(comment);
      comment = dom.CreateComment("type=0:Monster, 1:Sea, 2:Animal, 3:Human/Equipment");
      sr.AppendChild(comment);

      XmlElement elem;
      foreach (TreeNode node in TreeViewMobs.Nodes[0].Nodes) {
        elem = dom.CreateElement("Mob");
        elem.SetAttribute("name", node.Text);
        elem.SetAttribute("body", ((int)node.Tag).ToString());
        elem.SetAttribute("type", ((int[])node.Tag)[1].ToString());

        sr.AppendChild(elem);
      }
      foreach (TreeNode node in TreeViewMobs.Nodes[1].Nodes) {
        elem = dom.CreateElement("Equip");
        elem.SetAttribute("name", node.Text);
        elem.SetAttribute("body", ((int[])node.Tag)[0].ToString());
        elem.SetAttribute("type", ((int[])node.Tag)[1].ToString());
        sr.AppendChild(elem);
      }
      dom.AppendChild(sr);
      dom.Save(FileName);
      MessageBox.Show("XML saved", "Rewrite", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
    }
    */

    private void extract_Image_ClickTiff(object sender, EventArgs e) {
      string path = FiddlerControls.Options.OutputPath;
      string what = Category.Name;

      string FileName = Path.Combine(path, String.Format("{0} {1}.tiff", what, CurrentSelect));

      if (Animate) {
        using (Bitmap newbit = new Bitmap(Frames[0].Bitmap.Width, Frames[0].Bitmap.Height)) {
          Graphics newgraph = Graphics.FromImage(newbit);
          newgraph.FillRectangle(Brushes.White, 0, 0, newbit.Width, newbit.Height);
          newgraph.DrawImage(Frames[0].Bitmap, new System.Drawing.Point(0, 0));
          newgraph.Save();
          newbit.Save(FileName, ImageFormat.Tiff);
        }
      } else {
        using (Bitmap newbit = new Bitmap(m_MainPicture.Width, m_MainPicture.Height)) {
          Graphics newgraph = Graphics.FromImage(newbit);
          newgraph.FillRectangle(Brushes.White, 0, 0, newbit.Width, newbit.Height);
          newgraph.DrawImage(m_MainPicture.Bitmap, new System.Drawing.Point(0, 0));
          newgraph.Save();
          newbit.Save(FileName, ImageFormat.Tiff);
        }
      }
      MessageBox.Show(
          String.Format("{0} saved to {1}", what, FileName),
          "Saved",
          MessageBoxButtons.OK,
          MessageBoxIcon.Information,
          MessageBoxDefaultButton.Button1);
    }

  

    private void OnClickExtractAnimTiff(object sender, EventArgs e) {
      string path = FiddlerControls.Options.OutputPath;
      string what = Category.Name;

      string FileName = Path.Combine(path, String.Format("{0} {1}", what, CurrentSelect));
      if (Animate) {
        for (int i = 0; i < Frames.Length; ++i) {
          if (Frames[i] == null) continue;
          using (Bitmap newbit = new Bitmap(Frames[i].Width, Frames[i].Height)) {
            Graphics newgraph = Graphics.FromImage(newbit);
            newgraph.FillRectangle(Brushes.White, 0, 0, newbit.Width, newbit.Height);
            newgraph.DrawImage(Frames[i].Bitmap, new System.Drawing.Point(0, 0));
            newgraph.Save();
            newbit.Save(String.Format("{0}-{1}.tiff", FileName, i), ImageFormat.Tiff);
          }
        }
        MessageBox.Show(
            String.Format("{0} saved to '{1}-X.tiff'", what, FileName),
            "Saved",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information,
            MessageBoxDefaultButton.Button1);
      }
    }

   

    private void OnClickExportFrameTiff(object sender, EventArgs e) {
      string path = FiddlerControls.Options.OutputPath;
      string what = Category.Name;
      if (framesListView.SelectedItems.Count < 1)
        return;

      string FileName = Path.Combine(path, String.Format("{0} {1}", what, CurrentSelect));
      if (Frames[(int)framesListView.SelectedItems[0]] == null) return;
      Bitmap bit = Frames[(int)framesListView.SelectedItems[0]].Bitmap;
      using (Bitmap newbit = new Bitmap(bit.Width, bit.Height)) {
        Graphics newgraph = Graphics.FromImage(newbit);
        newgraph.FillRectangle(Brushes.White, 0, 0, newbit.Width, newbit.Height);
        newgraph.DrawImage(bit, new System.Drawing.Point(0, 0));
        newgraph.Save();
        newbit.Save(String.Format("{0}-{1}.tiff", FileName, (int)framesListView.SelectedItems[0]), ImageFormat.Tiff);
      }
    }


  }

  public class AlphaSorter : IComparer {
    public int Compare(object x, object y) {
      TreeNode tx = x as TreeNode;
      TreeNode ty = y as TreeNode;
      if (tx.Parent == null)  // dont change Mob and Equipment
      {
        if ((int)tx.Tag == -1) //mob
          return -1;
        else
          return 1;
      }
      if (tx.Parent.Parent != null)
        return (int)tx.Tag - (int)ty.Tag;
      return string.Compare(tx.Text, ty.Text);
    }
  }

  public class GraphicSorter : IComparer {
    public int Compare(object x, object y) {
      TreeNode tx = x as TreeNode;
      TreeNode ty = y as TreeNode;
      if (tx.Parent == null) {
        if ((int)tx.Tag == -1) //mob
          return -1;
        else
          return 1;
      }
      if (tx.Parent.Parent != null)
        return (int)tx.Tag - (int)ty.Tag;

      int ix = (int)tx.Tag;
      int iy = (int)ty.Tag;
      if (ix == iy)
        return 0;
      else if (ix < iy)
        return -1;
      else
        return 1;
    }
  }

  class ActionTreeNode : TreeNode {
    public ActionTreeNode(string text) : base(text) {
    }
  }
  class AnimTreeNode : TreeNode {
  }
}
