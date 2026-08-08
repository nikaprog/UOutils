#region References
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;

using Microsoft.Win32;
#endregion

namespace Ultima
{
    public sealed class Files
    {
        public delegate void FileSaveHandler();

        public static event FileSaveHandler FileSaveEvent;

        public static void FireFileSaveEvent()
        {
            if (FileSaveEvent != null)
			{
                FileSaveEvent();
        }
		}

        private static bool m_CacheData = true;
        private static Dictionary<string, string> m_MulPath;
        private static string m_Directory;
        private static string m_RootDir;

        /// <summary>
        /// Should loaded Data be cached
        /// </summary>
        public static bool CacheData { get { return m_CacheData; } set { m_CacheData = value; } }

        /// <summary>
        /// Should a Hashfile be used to speed up loading
        /// </summary>
		//public static bool UseHashFile { get; set; }
        public static bool UseHashFile { get { return false; } set { } }

        /// <summary>
        /// Contains the path infos
        /// </summary>
        private static Dictionary<string, string> MulPath { get {
                if (m_MulPath == null) LoadMulPath();
                return m_MulPath; } set { m_MulPath = value; } 
        }

        public static string GetMulPath(string idx) {
      Console.WriteLine("looking for mulpath {0}", idx);
      if (idx == null) return null;
            if (MulPath.ContainsKey(idx)) return MulPath[idx];
            return null;
        }

        /// <summary>
        /// Gets a list of paths to the Client's data files.
        /// </summary>
        public static string Directory { get { return m_Directory; } set { m_Directory = value; } }

        /// <summary>
        /// Contains the rootDir (so relative values are possible for <see cref="MulPath"/>
        /// </summary>
        public static string RootDir { get { return m_RootDir; } set { m_RootDir = value; } }
//MS caps?
		public static readonly string[] FileKeys = new[]
		{
            "Anim1024.bin",
            "Anim256.bin",
            "anim.idx",
			"anim.mul",
			"anim2.idx",
			"anim2.mul",
			"anim3.idx",
			"anim3.mul",
			"anim4.idx",
			"anim4.mul",
            "anim5.idx",
			"anim5.mul",
            "anim6.idx",
      "anim6.mul",
            "animdata.mul",
            "animinfo.mul", //no content?
            "Art.mul",
            "Artidx.mul",
            "artLegacyMUL.uop",
			"Body.def",
			"Bodyconv.def",
			"client.exe",
            "cliloc.custom1",
            "cliloc.custom2",
            "Cliloc.deu",
            "Cliloc.enu",
            "Equipconv.def",
            "facet00.mul",
            "facet01.mul",
            "facet02.mul",
            "facet03.mul",
            "facet04.mul",
            "facet05.mul",
            "fonts.mul",
            "gump.def",
			"gumpart.mul",
			"gumpidx.mul",
			"gumpartLegacyMUL.uop",
			"hues.mul",
            "light.mul",
            "lightidx.mul",
			"map0.mul",
            "map1.mul",
			"map2.mul",
			"map3.mul",
			"map4.mul",
            "map5.mul",
			"map0LegacyMUL.uop", //unix/Mono fs is case sensitive
			"map1LegacyMUL.uop",
			"map2LegacyMUL.uop",
			"map3LegacyMUL.uop",
			"map4LegacyMUL.uop",
			"map5LegacyMUL.uop",
			"mapdif0.mul",
			"mapdif1.mul",
			"mapdif2.mul",
			"mapdif3.mul",
			"mapdif4.mul",
			"mapdifl0.mul",
			"mapdifl1.mul",
			"mapdifl2.mul",
			"mapdifl3.mul",
			"mapdifl4.mul",
            "mobtypes.txt",
            "Multi.idx",
            "Multi.mul",
            "Multimap.rle",
			"radarcol.mul",
            "skillgrp.mul",
            "Skills.idx",
            "skills.mul",
            "Sound.def",
            "sound.mul",
            "soundidx.mul",
			"soundLegacyMUL.uop",
            "speech.mul",
			"stadif0.mul",
			"stadif1.mul",
			"stadif2.mul",
			"stadif3.mul",
			"stadif4.mul",
			"stadifi0.mul",
			"stadifi1.mul",
			"stadifi2.mul",
			"stadifi3.mul",
			"stadifi4.mul",
			"stadifl0.mul",
			"stadifl1.mul",
			"stadifl2.mul",
			"stadifl3.mul",
			"stadifl4.mul",
			"staidx0.mul",
            "staidx1.mul",
			"staidx2.mul",
			"staidx3.mul",
			"staidx4.mul",
            "staidx5.mul",
			"statics0.mul",
            "statics1.mul",
			"statics2.mul",
			"statics3.mul",
			"statics4.mul",
            "statics5.mul",
            "texidx.mul",
            "texmaps.mul",
            "tiledata.mul",
            "unifont.mul",
            "unifont1.mul",
            "unifont2.mul",
            "unifont3.mul",
            "unifont4.mul",
            "unifont5.mul",
            "unifont6.mul",
            "unifont7.mul",
            "unifont8.mul",
            "unifont9.mul",
            "unifont10.mul",
            "unifont11.mul",
            "unifont12.mul",
			"uotd.exe",
			"verdata.mul",
            "string_dictionary.uop",   //lists of files/names tileArt...
            "AnimationSequence.uop",
            "AnimationFrame1.uop",
            "AnimationFrame2.uop",
            "AnimationFrame3.uop",
            "AnimationFrame4.uop",       //animation frames (replace anim[2..5] it seems) 
            "AnimationFrame5.uop",      
            "AnimationFrame6.uop",      
            "MainMisc.uop",              //assetmap.xml,speech.csv,wearables.xml,+some table
            "mft.myp",                   //patching info?
            "MultiCollection.uop"
                    };

        static Files()
        {
            m_Directory = LoadDirectory();
            LoadMulPath();
        }

        /// <summary>
        /// ReReads Registry Client dir
        /// </summary>
        public static void ReLoadDirectory()
        {
            m_Directory = LoadDirectory();
        }

    /// <summary>
    /// Fills <see cref="MulPath"/> with <see cref="Files.Directory"/>
    /// </summary>
    public static void LoadMulPath() {
      m_MulPath = new Dictionary<string, string>();
      m_RootDir = Directory;
      if (m_RootDir == null) {
        m_RootDir = "";
      }
      Console.WriteLine("Load mul path {0}", m_RootDir);
      foreach (string file in FileKeys) {
        string filePath = Path.Combine(m_RootDir, file);
        string str = NCFilePath(filePath);
        if (File.Exists(str)) {
          SetMulPath(file, str);
        } else {
          SetMulPath(file, "");
          Console.WriteLine("file {0} does not exist", filePath);
        }
      }
    }

    static string NCFilePath(string filep) {
      Console.Write("resolving... {0}", filep);
      if (File.Exists(filep)) {
        Console.WriteLine(" as is");
        return filep;
      }
      string d = Path.GetDirectoryName(filep);
      string f = filep;
      if (d == "" || d == null) {
        d = System.IO.Directory.GetCurrentDirectory();
        f = Path.Combine(d, f);
      }
      foreach (string s in System.IO.Directory.GetFiles(d)) {
        //Console.WriteLine("{0}", s);
        if (f.ToLower() == s.ToLower()) {
          Console.WriteLine("as {0}", s);
          return s;
        }
      }
      Console.WriteLine("failed");
      return filep; //sorry...
    }

    /// <summary>
    /// ReSets <see cref="MulPath"/> with given path
    /// </summary>
    /// <param name="path"></param>
    public static void SetMulPath(string path) {
      m_RootDir = path;
      foreach (string file in FileKeys) {
        string filePath;
        /*
        if (!String.IsNullOrEmpty(m_MulPath[file])) //file was set
        {
            if (String.IsNullOrEmpty(Path.GetDirectoryName(m_MulPath[file]))) //and relative
            {
                filePath = Path.Combine(m_RootDir, m_MulPath[file]);
                if (File.Exists(filePath)) // exists in new Root?
                {
                    m_MulPath[file] = filePath;
                    continue;
                }
            } else // absolut dir ignore
              {
                continue;
            }
        }*/
        filePath = Path.Combine(m_RootDir, file); //file was not set, or relative and non existent
        string str = NCFilePath(filePath);
        if (File.Exists(str)) {
          SetMulPath(file, str);
        } else {
          SetMulPath(file, "");
          Console.WriteLine("file {0} does not exist", filePath);
        }
      }
    }

        /// <summary>
        /// Sets <see cref="MulPath"/> key to path
        /// </summary>
        /// <param name="path"></param>
        /// <param name="key"></param>
        public static void SetMulPath(string key, string path)
        {
            if (key == null) return;
            string k = key;
            if (!MulPath.ContainsKey(k)) {
                MulPath.Add(k, path);
                return;
            }
            if (path!="") MulPath[k] = path;
            else MulPath[k] = null;
        }

        public static string GetFilePath( string mulfile, string path) {

            string px;
            if (path == null) px = GetFilePath(mulfile);
            else px = Path.Combine(path, mulfile);

            if (String.IsNullOrEmpty(px) || !File.Exists(px)) {
                Console.WriteLine("path {0} exists:{1} {2} {3}", px, File.Exists(px),path,mulfile);
                px = null;
                if (path==null) SetMulPath(mulfile, "");
                return null;
            }
            if (path == null) SetMulPath(mulfile, px);
            Console.WriteLine("get file path {0} {1}",mulfile,px);
            return px;
        }
        public static string GetUOPPath(string uopfile,string mulfile,string path) {

            string px;
            px = GetFilePath(uopfile, path);
            if (px == null) px = GetFilePath(mulfile,path);
            else if (path==null) SetMulPath(mulfile, "");
            return px;
        }

    /// <summary>
    /// Looks up a given <paramref name="file" /> in <see cref="Files.MulPath"/>
    /// </summary>
    /// <returns>
    ///     The absolute path to <paramref name="file" /> -or- <c>null</c> if <paramref name="file" /> was not found.
    /// </returns>
    private static string GetFilePath(string file) {
      if (MulPath.Count > 0) {
        string path = "";
        if (MulPath.ContainsKey(file)) {
          path = MulPath[file];
        }
        if (String.IsNullOrEmpty(path)) {
          return null;
        }
        if (String.IsNullOrEmpty(Path.GetDirectoryName(path))) {
          path = Path.Combine(m_RootDir, path);
        }
        if (File.Exists(path)) {
          return path;
        }
      }

      return null;
    }

        //internal static string GetFilePath(string format, params object[] args)
        //{
        //    return GetFilePath(String.Format(format, args));
       // }

        static readonly string[] knownRegkeys = new string[] { 
            @"Origin Worlds Online\Ultima Online\1.0", 
            @"Origin Worlds Online\Ultima Online Third Dawn\1.0",
            @"EA GAMES\Ultima Online Samurai Empire", 
            @"EA GAMES\Ultima Online Samurai Empire\1.0", 
            @"EA GAMES\Ultima Online Samurai Empire\1.00.0000", 
            @"EA GAMES\Ultima Online: Samurai Empire\1.0", 
            @"EA GAMES\Ultima Online: Samurai Empire\1.00.0000", 
            @"EA Games\Ultima Online: Mondain's Legacy", 
            @"EA Games\Ultima Online: Mondain's Legacy\1.0", 
            @"EA Games\Ultima Online: Mondain's Legacy\1.00.0000", 
            @"Origin Worlds Online\Ultima Online Samurai Empire BETA\2d\1.0", 
            @"Origin Worlds Online\Ultima Online Samurai Empire BETA\3d\1.0", 
            @"Origin Worlds Online\Ultima Online Samurai Empire\2d\1.0", 
            @"Origin Worlds Online\Ultima Online Samurai Empire\3d\1.0",
			@"Origin Worlds Online\Ultima Online\KR Legacy Beta",
            @"Electronic Arts\EA Games\Ultima Online Stygian Abyss Classic",
			@"Electronic Arts\EA Games\Ultima Online Classic",
        };

		private static readonly string[] knownRegPathkeys = new[] {"ExePath", "Install Dir", "InstallDir"};

		public static string LoadDirectory()
        {
            string dir = null;
			for (int i = knownRegkeys.Length - 1; i >= 0; i--)
            {
                string exePath;

				if (Environment.Is64BitOperatingSystem)
				{
                    exePath = GetPath(string.Format(@"Wow6432Node\{0}", knownRegkeys[i]));
				}
                else
				{
                    exePath = GetPath(knownRegkeys[i]);
				}

                if (exePath != null)
                {
                    dir = exePath;
                    break;
                }
            }
            return dir;
        }

        private static string GetPath(string regkey)
        {
            try
            {
                RegistryKey key = Registry.LocalMachine.OpenSubKey(string.Format(@"SOFTWARE\{0}", regkey));

                if (key == null)
                {
                    key = Registry.CurrentUser.OpenSubKey(string.Format(@"SOFTWARE\{0}", regkey));

                    if (key == null)
					{
                        return null;
                }
				}

                string path = null;
                foreach (string pathkey in knownRegPathkeys)
                {
                    path = key.GetValue(pathkey) as string;

					if ((path == null) || (path.Length <= 0))
					{
                        continue;
					}

					if (pathkey == "InstallDir")
					{
						path = path + @"\";
					}

					if (!System.IO.Directory.Exists(path) && !File.Exists(path))
					{
						continue;
					}

                    break;
                }

                if (path == null)
				{
                    return null;
				}

                if (!System.IO.Directory.Exists(path))
				{
                    path = Path.GetDirectoryName(path);
				}

                if ((path == null) || (!System.IO.Directory.Exists(path)))
				{
                    return null;
				}

                return path;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Compares given MD5 hash with hash of given file
        /// </summary>
        /// <param name="file"></param>
        /// <param name="hash"></param>
        /// <returns></returns>
        public static bool CompareMD5(string file, string hash)
        {
            if (file == null)
			{
                return false;
			}
			FileStream FileCheck = File.OpenRead(file);
			using (MD5 md5 = new MD5CryptoServiceProvider())
            {
                byte[] md5Hash = md5.ComputeHash(FileCheck);
                FileCheck.Close();
                string md5string = BitConverter.ToString(md5Hash).Replace("-", "").ToLower();
                if (md5string == hash)
				{
                    return true;
				}
                else
				{
                    return false;
            }
        }
		}

        /// <summary>
        /// Returns MD5 hash from given file
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public static byte[] GetMD5(string file)
        {
            if (file == null)
			{
                return null;
			}
			FileStream FileCheck = File.OpenRead(file);
			using (MD5 md5 = new MD5CryptoServiceProvider())
            {
                byte[] md5Hash = md5.ComputeHash(FileCheck);
                FileCheck.Close();
                return md5Hash;
            }
        }

        /// <summary>
        /// Compares MD5 hash from given mul file with hash in responsible hash-file
        /// </summary>
        /// <param name="what"></param>
        /// <returns></returns>
        public static bool CompareHashFile(string what,string path)
        {
            string FileName = Path.Combine(path, String.Format("UOFiddler{0}.hash", what));
            if (File.Exists(FileName))
            {
                try
                {
					using (var bin = new BinaryReader(new FileStream(FileName, FileMode.Open, FileAccess.Read, FileShare.Read)))
                    {
                        int length = bin.ReadInt32();
						var buffer = new byte[length];
                        bin.Read(buffer, 0, length);
                        string hashold = BitConverter.ToString(buffer).Replace("-", "").ToLower();
						return CompareMD5(GetFilePath(String.Format("{0}.mul", what)), hashold);
                    }
                }
                catch
                {
                    return false;
                }
            }
            return false;
        }

        /// <summary>
        /// Checks if map1.mul exists and sets <see cref="Ultima.Map"/>
        /// </summary>
        public static void CheckForNewMapSize()
        {
//MS uop?
			if (GetFilePath("map1.mul") != null || GetFilePath("map1LegacyMUL.uop")!=null)
            {
				if (Map.Trammel.Width == 7168)
				{
					Map.Trammel = new Map(1, 1, 7168, 4096);
				}
                else
				{
					Map.Trammel = new Map(1, 1, 6144, 4096);
				}
            }
            else
            {
				if (Map.Trammel.Width == 7168)
				{
					Map.Trammel = new Map(0, 1, 7168, 4096);
				}
                else
				{
					Map.Trammel = new Map(0, 1, 6144, 4096);
				}
            }
        }
    }
}
