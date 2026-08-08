using System;
using System.Collections.Generic;
using System.IO;

namespace Ultima {
  class UOPfd {
    internal short group = 0;
    internal short frameid = 0;
    internal short startx = 0; //image offsets?
    internal short starty = 0;
    internal short endx = 0;
    internal short endy = 0;
    internal uint pixeloffset = 0;

    internal long start = 0;

    public override string ToString() {
      return string.Format("g:{0} f:{1}, s:{2},{3},{4},{5} p:{6} s:{7}",group,frameid,startx,starty,endx,endy,pixeloffset,start);
    }
  }

  public class AnimAction {
    bool trace = true;

    public List<Frames> directions = new List<Frames>();
    internal uint uop_tag = 0x554f4d41; //UOAM
    internal uint uop_version = 1; //??
    internal uint uop_length = 0x7be6; //?
    internal uint uop_animid = 143; //animation not action
    internal short uop_startx = -47; //? image offsets?
    internal short uop_starty = -79; //?
    internal short uop_endx = 47; //?? -unk4
    internal short uop_endy =-13; //?

    public AnimAction() {
      for (int i = 0; i < 5; i++) directions.Add(new Frames());
    }


    public Frames LoadFramesMUL(int direction, BinaryReader bin, byte[] extra) {
      directions[direction] = Frames.ReadMUL(bin, extra);
      return directions[direction];
    }




    internal void LoadFramesUOP(BinaryReader bin, int action, MobTypes.MobType mt) {

      var start = bin.BaseStream.Position;
      uop_tag = bin.ReadUInt32();
      if (trace) Console.WriteLine("tag {0}", uop_tag);

      uop_version = bin.ReadUInt32(); if (trace) Console.WriteLine("1 {0}", uop_version);     //version?
      uop_length = bin.ReadUInt32(); if (trace) Console.WriteLine("d20c {0:X}", uop_length); //length?
      uop_animid = bin.ReadUInt32(); if (trace) Console.WriteLine("82 {0:X}", uop_animid); //anim id?

      uop_startx = bin.ReadInt16(); if (trace) Console.WriteLine("? {0}", uop_startx); //startx?
      uop_starty = bin.ReadInt16(); if (trace) Console.WriteLine("? {0}", uop_starty); //starty?
      uop_endx = bin.ReadInt16(); if (trace) Console.WriteLine("? {0}", uop_endx); //endx?
      uop_endy = bin.ReadInt16(); if (trace) Console.WriteLine("? {0}", uop_endy); //endy?
      var colorcount = bin.ReadUInt32(); if (trace) Console.WriteLine("colorcount {0:X}", colorcount);
      var colorstart = bin.ReadUInt32(); if (trace) Console.WriteLine("colorstart 0x28 {0:X}", colorstart);
      //prev. skipped by classic uo

      var framecount = bin.ReadUInt32(); if (trace) Console.WriteLine("framecount {0}", framecount);
      var datastart = bin.ReadUInt32(); if (trace) Console.WriteLine("datastart {0:X}", datastart); //used by classic uo !

      //skip rgba palette
      for (int i = 0; i < colorcount; i++) bin.ReadUInt32();

      var tt = bin.BaseStream.Position;
      if (trace) Console.WriteLine("pos {0}={1}+{2}", tt, start, datastart); //correct?

      //   wrong see AnimationsLoader.cs ....
      //     get confused about structure (first group/frameid/pallete/PixelFormat offset) en dan actual frames?
      //     but that would allow to hop through those to the right frames (based on the framecount/5 thing)

      //each set is framecount/5,  5--> size SE(towards), S,SW,W,NW(away), the others are mirrored...

      //this is where datastart is supposed to point to
      //uint num = framecount / 5;
      //int idx = (int)(offset * num);
      //long[] fstart = new long[num];

      UOPfd[] fdi = new UOPfd[framecount];

      int idx=0;
      while (idx < framecount) {
        //fdi[i] = new UOPfd();
        var rstart = bin.BaseStream.Position;
        short group = bin.ReadInt16(); //action
        if (group != action) {
          Console.WriteLine("anim {0} action {1} mismatch", uop_animid, action);
          break;
        }
        short fid = bin.ReadInt16();
        fdi[idx] = new UOPfd();
        fdi[idx].group = group;
        fdi[idx].frameid = fid;
        fdi[idx].startx = bin.ReadInt16();
        fdi[idx].starty = bin.ReadInt16();
        fdi[idx].endx = bin.ReadInt16();
        fdi[idx].endy = bin.ReadInt16();
        var pixeloffset = bin.ReadUInt32();
        fdi[idx].pixeloffset = pixeloffset;
        fdi[idx].start = rstart;
        Console.WriteLine(fdi[idx]);
        idx++;
      }

      List<Frame> frames = new List<Frame>();
      Frames ffs = new Frames();
      directions[0] = ffs;

      uint fpd = (uint)Math.Ceiling((framecount * 1.0) / 5.0); //round up
      if (mt == MobTypes.MobType.EQUIPMENT) fpd = 10; //classic uo
      int frameid = 0;
      int ixx = 0;
      for (int d = 0; d < 5; d++) {
        for (int f = 0; f < fpd; f++) {
          frameid = (int)(d * fpd +f+ 1);
          if (ixx >= framecount) {
            Console.WriteLine("LoadFramesUOP filling tail {0}.{1} {2}.{3} {4} ", uop_animid, action,d,f, frameid);
            frames.Add(null);
            continue;
          }
          if (fdi[ixx].frameid<frameid) {
            //empty frame
            Console.WriteLine("LoadFramesUOP empty frame {0}.{1} {2}.{3} {4} @ {5}", uop_animid, action,  d,f, frameid, fdi[ixx].start + fdi[ixx].pixeloffset);
            if (ixx + 1 < framecount) Console.WriteLine("LoadFramesUOP next @ {0} ", fdi[ixx + 1].start + fdi[ixx + 1].pixeloffset);
            frames.Add(null);
            ixx++;
            continue;
          }
          if (fdi[ixx].frameid>frameid) {
            //fill gap
            Console.WriteLine("LoadFramesUOP skipping ahead {0}.{1} {2}.{3} {4} -> {5}", uop_animid, action, d, f, frameid, fdi[ixx].frameid);
            frames.Add(null);
            continue;
          }
          //frame
          bin.BaseStream.Seek(fdi[ixx].start + fdi[ixx].pixeloffset, SeekOrigin.Begin);
          Frame fr = Frame.ReadUOP(bin, false);
          frames.Add(fr);
          fr.uopd = fdi[ixx];
          ixx++;
        }
        directions[d] = new Frames(frames.ToArray());
        frames.Clear();
      }

    }

    internal MemoryStream SaveUOP(short action, MobTypes.MobType mt) {
      MemoryStream ms = new MemoryStream();
      BinaryWriter bin = new BinaryWriter(ms);
      Console.WriteLine("saveuop1 {0}",uop_tag);
      var start = bin.BaseStream.Position;
      bin.Write(uop_tag); //"UOAM"

      bin.Write(uop_version);
      bin.Write(uop_length);
      bin.Write(uop_animid); //uop_animid

      bin.Write(uop_startx);
      bin.Write(uop_starty);
      bin.Write(uop_endx);
      bin.Write(uop_endy);

      bin.Write((uint)256); //256 colors 
      bin.Flush();
      var colorstart = bin.BaseStream.Position;

      bin.Write((uint)0);  //color start to be filled in later

      //Console.WriteLine("t0");
      uint framecount = 0;
      for (int i = 0; i < 5; i++) {
        if (framecount < (uint)(directions[i].Length)) framecount = (uint)(directions[i].Length);
      }
      if (mt == MobTypes.MobType.EQUIPMENT) framecount = 10; //classic uo

      bin.Write(framecount*5); //@32?
      bin.Flush();
      var datastart = bin.BaseStream.Position;
      bin.Write((uint)0); //to be filled later

      //Console.WriteLine("t0a");

      //skip rgba palette
      bin.Flush();
      var colorstart_val = bin.BaseStream.Position;
      for (int i = 0; i < 256; i++) bin.Write((uint)0);

      //Console.WriteLine("t0b");

      bin.Flush();
      var datastart_val = bin.BaseStream.Position;

      short frameid = 1;
      Dictionary<short, Frame> frame_entries = new Dictionary<short, Frame>();
      Frame ff = null;
      //Console.WriteLine("t1 {0}",framecount);
      for (int i = 0; i < 5; i++) {
        //if (directions[i] == null) { Console.WriteLine("directions null"); continue; }
        for (int j = 0; j < framecount; j++) {
          //  Console.WriteLine("saveuop5 {0} {1}",i,j);
          bin.Flush();
          var rstart = bin.BaseStream.Position;
          bool empty = false;
          if (j >= directions[i].Length || directions[i][j] == null) { //ok need to create something

            Console.WriteLine("skipping frame {0}.{1} {2} {3} {4}", uop_animid, action, frameid, i, j);
            empty = true;
            ff = new Frame();
          } else {
            ff = directions[i][j];
          }
          frame_entries[frameid] = ff;
          if (ff.uopd == null) {
            Console.WriteLine("uopd {0} {1} null", i, j);
            ff.uopd = new UOPfd();

          }
          ff.uopd.group = action; //fix this always after swapping frames it gets wrong
          ff.uopd.start = rstart;
          ff.uopd.frameid = (short)(empty ? 0:frameid ); //skip...
          Console.WriteLine(ff.uopd);
          bin.Write(ff.uopd.group);
          bin.Write(ff.uopd.frameid);
          bin.Write(ff.uopd.startx);
          bin.Write(ff.uopd.starty);
          bin.Write(ff.uopd.endx);
          bin.Write(ff.uopd.endy);
          bin.Write(ff.uopd.pixeloffset); //rewrite later using start
          frameid++;
        }
      }

      frameid = 1;
      //Console.WriteLine("t2");
      for (int i = 0; i < 5; i++) {
        for (int j = 0; j < framecount; j++) {
          ff = frame_entries[frameid];
          if (ff.uopd.frameid != 0) {
            bin.Flush();
            ff.uopd.pixeloffset = (uint)(bin.BaseStream.Position - ff.uopd.start);
            ff.SaveUOP(bin);
          }
          frameid++;
        }
      }
      frameid = 1;
      //Console.WriteLine("t3");
      for (int i = 0; i < 5; i++) {
        for (int j = 0; j < framecount; j++) {

          ff = frame_entries[frameid];
          if (ff.uopd.frameid != 0) {
            //  Console.WriteLine("saveuop15 {0} {1}", i, j);
            bin.Seek((int)(ff.uopd.start + 12), SeekOrigin.Begin);
            bin.Write(ff.uopd.pixeloffset);
          }
          frameid++;
        }
      }
      //Console.WriteLine("t4");
      bin.Seek((int)colorstart, SeekOrigin.Begin);
      bin.Write((uint)colorstart_val);
      bin.Seek((int)datastart, SeekOrigin.Begin);
      bin.Write((uint)datastart_val);
      bin.Flush();
      ms.Flush();
      ms.Seek(0, SeekOrigin.Begin);
     
      var ret = new MemoryStream(); 
      ms.CopyTo(ret);
      ret.Flush();
      bin.Close();

      return ret;
    }
  }
}




