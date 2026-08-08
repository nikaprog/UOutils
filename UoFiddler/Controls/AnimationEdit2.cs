// //
// // 4/24/2023
// // by Nika
// //
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Ultima;

namespace FiddlerControls {
  public class AnimationEdit2 :Form {
    // --- GDI Resources: Defined once for performance and resource disposal ---
    private readonly Pen _penRed = new Pen(Color.Red);
    private readonly Pen _penYellow = new Pen(Color.Yellow) { Color = Color.FromArgb(100, Color.Yellow) };
    private readonly Pen _penGreen = new Pen(Color.GreenYellow);
    private readonly Font _standardFont = new Font("Microsoft Sans Serif", 8.25f);
    private readonly Brush _redBrush = Brushes.Red;

    Panel framestrip;
    Button stepButtonup;
    Button stepButtondown;
    Button moveButton;
    Label mpos;
    int step;
    enum eMove {FRAME,DIRECTION,ACTION } ;
    eMove move; //0frame,1 direction,2 action
    List<Button> but = new List<Button>();
    private AnimInfo.Storage storage;

    public int zoom { get; private set; } = 2;

    private AnimInfo ai;
    private int action;

    public Frames frames { get; internal set; }
    //public Point mousePos { get; private set; }

    const int WIDTH = 90;
    public AnimationEdit2(Frames frames, string str, AnimInfo ai, int action) {
      this.ai = ai;
      this.frames=frames;
      this.action = action;
      this.Icon = Options.GetFiddlerIcon();
      //SuspendLayout();
      Text = str;
      AutoScroll = true;
      //HScroll = true;


      framestrip = new Panel();
      mpos = new Label();
      mpos.Size = new Size(80, 20);
      mpos.Text = "x,x";
      mpos.Location = new Point(WIDTH, 0);
      framestrip.MouseMove += TrackMouse;

      framestrip.Controls.Add(mpos);
      framestrip.Location= new System.Drawing.Point(0, 0);
      framestrip.AutoScroll = false;
      framestrip.Dock = DockStyle.Fill;

      framestrip.Paint += Framestrip_Paint;
      Relayout();
      Controls.Add(framestrip);
      step = 1;
      move = 0;
      stepButtonup = new cButton("step 1 +",0, StepButtonUp_Click, new Point(0, 0),new Size(WIDTH - 20, 20));
      framestrip.Controls.Add(stepButtonup);
      stepButtondown = new cButton("-", 0, StepButtonDown_Click, new Point(WIDTH - 20, 0), new Size(20, 20));
      framestrip.Controls.Add(stepButtondown);
      moveButton = new cButton("move frame", 0, MoveButton_Click, new Point(WIDTH+80, 0), new Size(120, 20)); //after mpos
      framestrip.Controls.Add(moveButton);
      storage = ai.filetype;

      Invalidate();
      //ResumeLayout(false);
      //PerformLayout();
    }

    // --- Resource Disposal: Mandatory for GDI+ objects ---
    protected override void Dispose(bool disposing) {
      if (disposing) {
        _penRed.Dispose();
        _penYellow.Dispose();
        _penGreen.Dispose();
        _standardFont.Dispose();
      }
      base.Dispose(disposing);
    }


    private void TrackMouse(object sender, MouseEventArgs e) {
      int x = ((e.Location.X - x_ofs) % (frameWidth*zoom))-frameCenter.X*zoom;
      int y = e.Location.Y-y_ofs-frameCenter.Y*zoom;
      mpos.Text = string.Format("{0}x{1}", x/zoom, y/zoom) ;
    }

    private void StepButtonDown_Click(object sender, EventArgs e) {
      switch (step) {
      case 1: step = 50; break;
      case 2: step = 1; break;
      case 5: step = 2; break;
      case 10: step = 5; break;
      case 50: step = 10; break;
      }
      stepButtonup.Text = string.Format("step {0} +", step);
      stepButtonup.Invalidate();
    }
    private void StepButtonUp_Click(object sender, EventArgs e) {
      switch (step) {
      case 1: step = 2; break;
      case 2: step = 5; break;
      case 5: step = 10; break;
      case 10: step = 50; break;
      case 50: step = 1; break;
      }
      stepButtonup.Text = string.Format("step {0} +", step);
      stepButtonup.Invalidate();
    }
    private void MoveButton_Click(object sender, EventArgs e) {

      switch (move) {
      case eMove.FRAME: moveButton.Text="move direction"; move = eMove.DIRECTION;  break;
      case eMove.DIRECTION: moveButton.Text = "move action"; move = eMove.ACTION; break;
      case eMove.ACTION: moveButton.Text = "move frame"; move = eMove.FRAME; break;
      }

      moveButton.Invalidate();
    }

    Button MakeButton(int i,string txt,int x ,int y) {
      Button b = new cButton(txt,i,Pushme, new Point(x, y),new Size(WIDTH / 2, 20));

      return b;
    }

    Point frameCenter;
    int frameWidth;
    int frameHeight;
    void Relayout() {
      foreach (var v in but) framestrip.Controls.Remove(v);
      int w = 0;
      int h = 0;
      int l = 0; //space left of center
      int r = 0;
      int t = 0;
      int b = 0;
      for (int i = 0; i < frames.Length; i++) {
        if (frames[i] == null) continue;
        int tw = frames[i].Width;
        if (frames[i].Center.X > l) l = frames[i].Center.X;
        int tr = tw - frames[i].Center.X;
        if (tr > r) r = tr;
        int th = frames[i].Height;
        if (-frames[i].Center.Y > b) b = -frames[i].Center.Y;
        int tt = th + frames[i].Center.Y;
        if (tt > t) t = tt;
        //Console.WriteLine("{0} w{1}h{2} t{3} b{4} l{5} r{6}", frames[i].Center, frames[i].Width, frames[i].Height,t,b,l,r);
      }
      frameCenter = new Point(l, t);
      frameWidth = l + r;
      if (frameWidth < WIDTH) frameWidth = WIDTH;
      w = frameWidth * frames.Length*zoom +x_ofs;
      if (w < WIDTH * 2) w = WIDTH * 2;
      frameHeight = t + b;
      h = frameHeight*zoom+y_ofs;
      framestrip.Size = new Size(w, h);
      AutoScrollMinSize= new Size(w, h);
      Console.WriteLine("fh {0} z {1} o {2} h {3} fcy {4} {5}x{6}",frameHeight,zoom,y_ofs,h,frameCenter.Y,w,h);
      int x = 0;
      for (int i = 0; i < frames.Length; i++) {
        if (frames[i] == null) continue;
        int pw = frames[i].Width;
        if (pw < WIDTH) pw = WIDTH;
        but.Add(MakeButton(i,"up", x , 20));
        but.Add(MakeButton(i+0x100, "down", x, 40));
        but.Add(MakeButton(i+0x200, "left", x+ WIDTH / 2, 20));
        but.Add(MakeButton(i+0x300, "right", x+ WIDTH / 2, 40));
        framestrip.Controls.Add(but[i * 4+0]);
        framestrip.Controls.Add(but[i * 4+1]);
        framestrip.Controls.Add(but[i * 4+2]);
        framestrip.Controls.Add(but[i * 4+3]);
        //x += pw*zoom;
        x += frameWidth * zoom;
      }
      framestrip.Invalidate();
      Invalidate();
    }

    private void Pushme(object sender, EventArgs e) {
      Button b = (Button)sender;
      if (move == eMove.FRAME) {
        int tag = (int)b.Tag;
        int act = tag >> 8;
        int f = tag & 0xff;
        int x = frames[f].Center.X;
        int y = frames[f].Center.Y;
        if (act == 0) frames[f].Center = new Point(x, y + step);
        if (act == 1) frames[f].Center = new Point(x, y - step);
        if (act == 2) frames[f].Center = new Point(x + step, y);
        if (act == 3) frames[f].Center = new Point(x - step, y);
      } else if (move == eMove.DIRECTION) {
        for (var f=0;f<frames.Length; f++) {
          int tag = (int)b.Tag;
          int act = tag >> 8;
          int x = frames[f].Center.X;
          int y = frames[f].Center.Y;
          if (act == 0) frames[f].Center = new Point(x, y + step);
          if (act == 1) frames[f].Center = new Point(x, y - step);
          if (act == 2) frames[f].Center = new Point(x + step, y);
          if (act == 3) frames[f].Center = new Point(x - step, y);
        }
      } else if (move == eMove.ACTION) {
        AnimAction acts = ai.actions[action];
        foreach (var aframes in acts.directions) {

          for (var f = 0; f < aframes.Length; f++) {
            int tag = (int)b.Tag;
            int act = tag >> 8;
            int x = aframes[f].Center.X;
            int y = aframes[f].Center.Y;
            if (act == 0) aframes[f].Center = new Point(x, y + step);
            if (act == 1) aframes[f].Center = new Point(x, y - step);
            if (act == 2) aframes[f].Center = new Point(x + step, y);
            if (act == 3) aframes[f].Center = new Point(x - step, y);
          }
        }
      }
      Edited();
      framestrip.Invalidate();
    }

    private void Edited() {
      Animationlist.Changed(storage);
      ai.Dirty = true;
    }


    readonly int x_ofs = 10;
    readonly int y_ofs = 100;
    void Framestrip_Paint(object sender, PaintEventArgs e) {
      Console.WriteLine("fpaint");
      int cx = x_ofs;
      int cy = frameCenter.Y * zoom + y_ofs;
      for (int i = 0; i < frames.Length; i++) {
        Frame f = frames[i];
        if (f == null) continue;
        int pw = f.Width;
        pw = frameWidth;
        //if (pw < WIDTH) pw = WIDTH;
        //int px = cx + pw * zoom / 4;
        int px = cx + frameCenter.X * zoom;
        Paintframe(px, cy, f, e);
        e.Graphics.DrawLine(_penRed, new Point(px, 0), new Point(px, framestrip.Height));
        e.Graphics.DrawString(string.Format("{0} {1}x{2}", i, f.Center.X, f.Center.Y), _standardFont, _redBrush, cx, 60);

        for (int j = 2; j < frameCenter.Y; j += 2) {
          if (j % 10 == 0) {
            e.Graphics.DrawLine(_penYellow, new Point(cx, cy + zoom * j), new Point(cx + frameWidth * zoom, cy + zoom * j));
            e.Graphics.DrawLine(_penYellow, new Point(cx, cy - zoom * j), new Point(cx + frameWidth * zoom, cy - zoom * j));
          } else {
            e.Graphics.DrawLine(_penRed, new Point(px - 2, cy - zoom * j), new Point(px + 2, cy - zoom * j));
            e.Graphics.DrawLine(_penRed, new Point(px - 2, cy + zoom * j), new Point(px + 2, cy + zoom * j));
          }
        }
        for (int j = 10; j < frameCenter.X; j += 10) {
          if (frameCenter.X + j * zoom < frameWidth) e.Graphics.DrawLine(_penYellow, new Point(px + j * zoom, y_ofs), new Point(px + j * zoom, y_ofs + frameHeight * zoom));

          e.Graphics.DrawLine(_penYellow, new Point(px - j * zoom, y_ofs), new Point(px - j * zoom, y_ofs + frameHeight * zoom));

        }
        cx += frameWidth * zoom;
      }

      e.Graphics.DrawLine(_penRed, new Point(0, cy), new Point(framestrip.Width, cy));
    }
    void Paintframe(int centerX, int centerY,Frame f,PaintEventArgs e) {
      if (f == null) return;
      var drawX = centerX;
      var drawY = centerY;
      drawX += -f.Center.X * zoom;
      drawY += (-f.Center.Y - f.Height) * zoom;
      e.Graphics.DrawImage(f.Bitmap, drawX, drawY, f.Width * zoom, f.Height * zoom);
    }
  }

  internal class cButton : Button {




    public cButton(string txt, int i, EventHandler pushme, Point pos, Size size) {
      Text = txt;
      Tag = i;
      Click += pushme;
      Location = pos;
      Size = size;
      // somehow without this text does not get drawn
      FlatStyle = FlatStyle.System;
      //ForeColor = Color.Black;
      //BackColor = Color.Gray;
      //Visible = true;
      //Enabled = true;

    }
  }
}
