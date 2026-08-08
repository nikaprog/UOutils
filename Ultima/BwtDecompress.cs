/*
Copied from Classic UO to get clilocs to work again
Modified to fit my needs

parts copied from later uofiddler (originally from "github krubster")
 */


using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;



namespace ClassicUO.Utility {
  public static class BwtDecompress {
    public static byte[] Decompress(byte[] buffer) {
      using (var reader = new BinaryReader(new MemoryStream(buffer))) {
        return Decompress(reader);
      }
    }

    public static byte[] Decompress(BinaryReader reader) {
      byte[] output = null;
      Ultima.IProfile lp=new Ultima.NoProfile();

      var header = reader.ReadUInt32();
      var len = 0u;

      var firstChar = reader.ReadByte();
      ushort[] table = new ushort[256 * 256];
      BuildTable(table, firstChar);
      lp.LWrite("bwt start {0}", reader.BaseStream.Length);
      var list = new byte[reader.BaseStream.Length - 4];
      var i = 0;
      while (reader.BaseStream.Position < reader.BaseStream.Length) {
        var currentValue = firstChar;
        var value = table[currentValue];
        if (currentValue > 0) {
          do {
            table[currentValue] = table[currentValue - 1];
          } while (--currentValue > 0);
        }

        table[0] = value;

        list[i++] = (byte)value;
        len++;
        firstChar = reader.ReadByte();
      }

      output = InternalDecompress(list, len);

      lp.LWrite("bwt done {0}", output.Length);

      return output;
    }

    //256*256*256*2=32M
    static ushort[][] tcache = new ushort[256][];

    static void BuildTable(ushort[] table, byte startValue) {
      if (tcache[startValue]!=null) {
        for (int i = 0; i < table.Length; i++) table[i] = tcache[startValue][i];
        return;
      }
      int index = 0;
      byte firstByte = startValue;
      byte secondByte = 0;
      for (int i = 0; i < 256 * 256; i++) {
        var val = (ushort)(firstByte + (secondByte << 8));
        table[index++] = val;

        firstByte++;
        if (firstByte == 0) {
          secondByte++;
        }
      }

      Ultima.IProfile lp = new Ultima.NoProfile();
      lp.LWrite("sort [");
      ushort[] d = new ushort[table.Length];
      for (int i = 0; i < table.Length; i++) d[i] = table[i];
      Array.Sort(d);
      tcache[startValue] = d;
      for (int i = 0; i < table.Length; i++) table[i] = d[i];
     // table = d;
      //table.Sort();

      /*
      for (int i = 1; i < table.Length; i++) {
        //insert table[i] at the right point before i
        ushort di = table[i];
        int j = i;
        while (j > 0 && table[j - 1] > di) {
          table[j] = table[j - 1];
          j--;
        }
       // Console.WriteLine("s {0} {1} {2}", i, j,di);
        table[j] = di;
      }
      */
      lp.LWrite("sort ]");
    }

    static byte GetByte(byte [] input, uint len, uint idx) {
      if (idx <len) return input[idx];
      return 0;
    }

    static byte[] InternalDecompress(byte [] input, uint len) {
      char[] symbolTable = new char[256];
      byte[] frequency = new byte[256];
      int[] partialInput = new int[256 * 3];
      //Console.WriteLine("len: {0}", len);
      //partialInput.Clear();
      for (var i = 0; i < 256 * 3; i++) partialInput[i] = 0;

      for (var i = 0; i < 256; i++) symbolTable[i] = (char)i;

      //input.Slice(0, 1024).CopyTo(MemoryMarshal.AsBytes(partialInput));
      for (uint i=0;i< 256; i++) {
        int t = 
        GetByte(input,len,i*4) +
        (GetByte(input, len, i * 4+1) << 8) +
        (GetByte(input, len, i * 4+2) << 16) +
        (GetByte(input, len, i * 4+3) << 24);
        partialInput[i ] = t;
      }

      var sum = 0;
      for (var i = 0; i < 256; i++) sum += partialInput[i];



//      if (len == 0) {len = (uint)sum;}
      uint nlen = (uint)sum;
 //     if (sum != len) return Array.Empty<byte>();

      var output = new byte[nlen];
      //Console.WriteLine("dc01 {0} {1}", len, nlen);

      var count = 0;
      var nonZeroCount = 0;

      for (var i = 0; i < 256; i++) {
        if (partialInput[i] != 0)
          nonZeroCount++;
      }

      Frequency(partialInput, frequency);

      for (int i = 0, m = 0; i < nonZeroCount; ++i) {
        var freq = (byte)frequency[i];
        symbolTable[GetByte(input,len, (uint)(m + 1024))] = (char)freq;
        partialInput[freq + 256] = m + 1;
        m += partialInput[freq];
        partialInput[freq + 512] = m;
      }

      var val = (byte)symbolTable[0];

      if (nlen != 0) {
        do {
          ref var firstValRef = ref partialInput[val + 256];
          output[count] = val;

          if (firstValRef >= partialInput[val + 512]) {
            if (nonZeroCount-- > 0) {
              ShiftLeft(symbolTable, nonZeroCount);
              val = (byte)symbolTable[0];
            }
          } else {
            var idx = (char)GetByte( input,len, (uint)(firstValRef + 1024));
            firstValRef++;

            if (idx != 0) {
              ShiftLeft(symbolTable, idx);
              symbolTable[(byte)idx] = (char)val;
              val = (byte)symbolTable[0];
            }
          }

          count++;
        } while (count < nlen);
      }

      return output;
    }

    static void Frequency(int[] input, byte [] output) {
      int [] tmp = new int[256];
      for (int i = 0; i < 256; i++) tmp[i] = input[i];

      for (var i = 0; i < 256; i++) {
        uint value = 0;
        byte index = 0;

        for (var j = 0; j < 256; j++) {
          if (tmp[j] > value) {
            index = (byte)j;
            value = (uint)tmp[j];
          }
        }

        if (value == 0)
          break;

        output[i] = index;
        tmp[index] = 0;
      }
    }

    static void ShiftLeft(char [] input, int max) {
      for (var i = 0; i < max; ++i)
        input[i] = input[i + 1];
    }


    //GEMINI proveded while trying to get a compress 
    const char STX = (char)0x02;
    const char ETX = (char)0x03;

    static string GeminiBwt(string s) { //compress
      if (s.Any(c => c == STX || c == ETX))
        throw new ArgumentException("Input can't contain STX or ETX");

      char[] ss = (STX + s + ETX).ToCharArray();
      var table = new List<string>();

      for (int i = 0; i < ss.Length; i++) {
        table.Add(new string(ss));
        char t = ss[ss.Length - 1];
        Array.Copy(ss, 0, ss, 1, ss.Length - 1);
        ss[0] = t;
      }

      table.Sort();
      return new string(table.Select(row => row[row.Length-1]).ToArray());
    }

    static string GeminiIbwt(string r) { //decompress
      int len = r.Length;
      var table = new List<string>(new string[len]);

      for (int i = 0; i < len; i++) {
        for (int j = 0; j < len; j++) table[j] = r[j] + table[j];
        table.Sort();
      }

      return table.First(row => row[row.Length - 1] == ETX).Substring(1, len - 2);
    }

    //copied from UOfiddler
        public static byte[] InternalCompress(byte[] input)
        {
            byte [] symbolTable = new  byte[256];
      byte[] frequency = new byte[256];
      int[] partialInput = new int[256 * 3];

            // counting frequencies
            for (int i = 0; i < input.Length; ++i)
            {
                partialInput[input[i]]++;
            }

            Frequency(partialInput, frequency);

            var nonZeroCount = 0;
            for (var i = 0; i < 256; i++)
            {
                if (partialInput[i] != 0)
                {
                    nonZeroCount++;
                }
            }

            byte[] output = new byte[input.Length + nonZeroCount + 1024];

            for (int i = 0, m = 0; i < nonZeroCount; ++i)
            {
                var freqIndex = frequency[i];
                partialInput[freqIndex + 256] = m + 1;
                m += partialInput[freqIndex];
                partialInput[freqIndex + 512] = m;
            }

            for (int i = 0; i < 256; ++i)
            {
                byte[] bytes = BitConverter.GetBytes(partialInput[i]);
                output[i * 4] = bytes[0];
                output[i * 4 + 1] = bytes[1];
                output[i * 4 + 2] = bytes[2];
                output[i * 4 + 3] = bytes[3];
            }

            int count = input.Length - 1;

            List<byte> addedSymbols = new List<byte>(256); // keeping track for added symbols

            do
            {
                var val = input[count];

                ref var firstValRef = ref partialInput[val + 512];
                var outputAddress = firstValRef + 1024;

                // first add, just put it in symbolTable from the left and assign 0 idx
                if (!addedSymbols.Contains(val))
                {
                    ShiftRight(symbolTable, addedSymbols.Count);
                    symbolTable[0] = val;
                    addedSymbols.Add(val);
                    output[outputAddress] = 0;
                }
                // we're already have symbol in table, so getting it idx and putting it in output stream
                else if (firstValRef >= partialInput[val + 256]) 
                {
                    var idx = GetIdx(symbolTable, val, addedSymbols.Count);
                    ShiftRight(symbolTable, idx);
                    symbolTable[0] = val;
                    output[outputAddress] = idx;
                }
                firstValRef--;

                count--;
            } while (count >= 0);

            for (int i = 0, m = 0; i < nonZeroCount; ++i)
            {
                var freqIndex = frequency[i];
                output[m + 1024] = GetIdx(symbolTable, freqIndex, nonZeroCount);
                m += partialInput[freqIndex];
            }

            return output;
        }

        private static byte GetIdx(byte [] input, byte val, int nonZeroCount)
        {
            for (byte i = 0; i < input.Length && i < nonZeroCount; ++i)
            {
                if (input[i] == val)
                {
                    return i;
                }
            }

            return 0;
        }

        static void ShiftRight(byte [] input, int element)
        {
            for (var i = element; i >= 1; --i)
            {
                input[i] = input[i - 1];
            }
        }
  }
}


/*
org
aabaabacab

sorted rotations
aabaabacab
aabacabaab
abaabaabac
abaabacaba
abacabaaba
acabaabaab
baabaabaca
baabacabaa
bacabaabaa
cabaabaaba

result (last column)
bbcaabaaaa

the first column is the sorted version of the last
and as these represent rotations of the string you now duo's of characters
because of the duo's you now knoow that the 6 a's are followed by 2 a's, 3 b's and a c and due to the sorting
you can fill that in. So you got tripleds, that now get extended again etc.

reverse
create n strings, prepend the respective letter and sort...
this re-creates the sorted rotation table




  */
