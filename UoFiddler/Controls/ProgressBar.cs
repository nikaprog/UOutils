using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FiddlerControls
{
  public partial class ProgressBar : Form {
    public ProgressBar() {
      InitializeComponent();
    }

    public ProgressBar(int max, string desc, bool useFileSaveEvent = true) {
      InitializeComponent();
      this.Text = desc;
      progressBar1.Maximum = max;
      progressBar1.Minimum = 0;
      progressBar1.Value = 0;
      progressBar1.Step = 1;
      if (useFileSaveEvent)
        Ultima.Files.FileSaveEvent += onChangeEvent1;
      else
        FiddlerControls.Events.ProgressChangeEvent += onChangeEvent2;
      this.Show();
    }

    private void onChangeEvent1() {
      progressBar1.PerformStep();

    }

    private void onChangeEvent2(int procent) {
      progressBar1.Value=procent;
    }
  }
}
