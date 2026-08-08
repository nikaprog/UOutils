using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Ultima {
  public class Frames {
    private Frame[] frames;
    public ushort[] mul_palette; //used by mul framesets
    internal byte[] mul_xtra;

    public int Length { get =>  frames.Length; }

    public Frame this[int index] { get => index<Length?frames[index]:null; }

    public void Set(Frame[] f) {
      if (frames == null) {
        var x = new Exception();
        Console.WriteLine(x.StackTrace);
      }

      frames = f; 
    }

    public Frames() {
      frames = new Frame[0];
}

    //uop frames
    public Frames(Frame[] frames) {
      if (frames == null) {
        var x = new Exception();
        Console.WriteLine(x.StackTrace);
          }
      this.frames = frames;
    }

    static public Frames ReadMUL(BinaryReader bin, byte[] extra) {
      Frames fs = new Frames();
      fs.mul_xtra = extra;

      fs.mul_palette = new ushort[0x100];
      for (int i = 0; i < 0x100; ++i) {
        fs.mul_palette[i] = (ushort)(bin.ReadUInt16() | 0x8000);
      }
      //Console.WriteLine("palette {0}", String.Join(",", fs.mul_palette));
      var start = (int)bin.BaseStream.Position;
      int frameCount = bin.ReadInt32();
      //Console.WriteLine("frames {0}", frameCount);

      var lookups = new int[frameCount];

      for (int i = 0; i < frameCount; ++i) {
        lookups[i] = start + bin.ReadInt32();
        //Console.WriteLine("idx {0} {1}", i, lookups[i] - start);
      }

      var ff = new List<Frame>();

      for (int i = 0; i < frameCount; ++i) {
        bin.BaseStream.Seek(lookups[i], SeekOrigin.Begin);
        if (lookups[i] == start) { //somehow sometimes it sets 0 instead of a real offset
          ff.Add(new Frame());
        } else {
          ff.Add(Frame.ReadMUL(fs.mul_palette, bin, false));
        }
      }
      fs.frames = ff.ToArray();
      return fs;
    }

    public void WriteMUL(BinaryWriter bin) {
      //Console.WriteLine("gen mul palette");
      Palette pal = new Palette();
      for (int i = 0; i < frames.Length; i++) {
        if (frames[i] == null) continue;
        pal.bmp.Add(frames[i].Bitmap);
      }
      pal.Convert();
      mul_palette = new ushort[0x100];
      for (int i = 0; i < pal.pal.Count; i++) {
        mul_palette[i] = HueHelper.Color32To16((uint)pal.pal[i].ToArgb());
        bin.Write((short)(mul_palette[i]&(~0x8000)));
      }
      for (int i = pal.pal.Count; i < 0x100; i++) {
        mul_palette[i] = 0;
        bin.Write((short)0);
      }
      long start = bin.BaseStream.Position;
      bin.Write((int)frames.Length);
      long ptr_pos = bin.BaseStream.Position;
      for (int i = 0; i < frames.Length; i++) {
        bin.Write((int)0); //ptrs...
      }
      //Console.WriteLine("write frames");
      for (int i = 0; i < frames.Length; i++) {
        long cur_pos = bin.BaseStream.Position;
        bin.BaseStream.Seek((int)ptr_pos, SeekOrigin.Begin);
        bin.Write((int)(cur_pos - start));
        ptr_pos = bin.BaseStream.Position; //move to next
        bin.BaseStream.Seek((int)cur_pos, SeekOrigin.Begin);
        if (frames[i] == null) {
          Frame f = new Frame();
          f.Width = 0;
          f.Height = 0;
          f.SaveMul(mul_palette, bin);
        } else {
          frames[i].SaveMul(mul_palette, bin);
        }
      }
    }

    internal void Remove(int idx) {
      List<Frame> vv = new List<Frame>(frames);
      vv.RemoveAt(idx);
      frames = vv.ToArray();
    }

  }
}


