using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Ultima;

namespace Region_Editor
{
    public class Parameters
    {
        private static string _MulPath = "";
        public static string MulPath { get { return _MulPath; } set { _MulPath = value; SetMulPath(); } }

        private static string _RegionsFile = "";
        public static string RegionsFile { get { return _RegionsFile; } set { _RegionsFile = value; } }

        public static Map MyFelucca = new Map(0, 0, 7168, 4096);
        public static Map MyTrammel = new Map(1, 1, 7168, 4096);
        public static Map CurrentMap = MyTrammel;
    public static Facet CurrentFacet = null;

        private static bool _Compatibility = false;
        public static bool Compatibility { get { return _Compatibility; } set { _Compatibility = value; ResetMaps(); } }
    public static List<string> RegionTypes = new List<string>();
    public static List<string> Music = new List<string>();
    static string paramPath;


        private static void SetMulPath()
        {
            Ultima.Files.SetMulPath(_MulPath);
            Ultima.Files.ReLoadDirectory();
            Ultima.Art.Reload();

            ResetMaps();
        }

        private static void ResetMaps()
        {
            if (Compatibility)
            {
                MyFelucca = Map.Felucca;
                MyTrammel = Map.Trammel;
            }
            else
            {
                MyFelucca = new Map(0, 0, 7168, 4096);
                MyTrammel = new Map(1, 1, 7168, 4096);
            }

            Ultima.Map.Reload();
        }

        public static void LoadParameters()
        {
      var xx = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().CodeBase);
      xx = Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location);
      paramPath = Path.Combine(xx, "params.xml");
     
      if (!System.IO.File.Exists(paramPath)) {
        Console.WriteLine("not found: {0} {1}", paramPath,xx);
                return;
            }

      try {
        XmlDocument doc = new XmlDocument();
        doc.Load(paramPath);
       
        XmlElement root = doc["RegionEditor"];
        Console.WriteLine("params: {0} {1}", paramPath, xx);
        if (root == null) return;

        MulPath = Regions.ReadString(root["mulpath"], "path");
        RegionsFile = Regions.ReadString(root["script"], "file");
        Compatibility = Regions.ReadBoolean(root["client"], "compatibilitymode", false);
        XmlNodeList nodes = doc.SelectNodes("/RegionEditor/Music/Item");

        if (nodes != null) {
          foreach (XmlNode node in nodes) {
            Music.Add(node.InnerText);
          }
        }
        nodes = doc.SelectNodes("/RegionEditor/Type/Item");

        if (nodes != null) {
          foreach (XmlNode node in nodes) {
            RegionTypes.Add(node.InnerText);
          }
        }

        if (Music.Count == 0) Music.Add("test");
        if (RegionTypes.Count == 0) RegionTypes.Add("test");
      } catch (Exception e) {
        Console.WriteLine("{0}", e);
      }
        }

        public static void SaveParameters()
        {
            try
            {
                XmlTextWriter writer = new XmlTextWriter(paramPath, System.Text.Encoding.UTF8);

                writer.Formatting = Formatting.Indented;
                writer.WriteStartDocument();

                writer.WriteStartElement("RegionEditor");

                if (MulPath != "")
                {
                    writer.WriteStartElement("mulpath");

                    writer.WriteStartAttribute("path");
                    writer.WriteValue(_MulPath);
                    writer.WriteEndAttribute();

                    writer.WriteEndElement();
                }

                if (RegionsFile != "")
                {
                    writer.WriteStartElement("script");

                    writer.WriteStartAttribute("file");
                    writer.WriteValue(_RegionsFile);
                    writer.WriteEndAttribute();

                    writer.WriteEndElement();
                }

                if (Compatibility)
                {
                    writer.WriteStartElement("client");

                    writer.WriteStartAttribute("compatibilitymode");
                    writer.WriteValue(Compatibility);
                    writer.WriteEndAttribute();

                    writer.WriteEndElement();
                }


        writer.WriteStartElement("Music"); // Root element

        foreach (string it in Music) {
          writer.WriteStartElement("Item");
          writer.WriteString(it);
          writer.WriteEndElement();
        }

        writer.WriteEndElement(); // Close Music
        writer.WriteStartElement("Type"); // Root element

        foreach (string it in RegionTypes) {
          writer.WriteStartElement("Item");
          writer.WriteString(it);
          writer.WriteEndElement();
        }

        writer.WriteEndElement(); // Close Type
        writer.WriteEndElement(); //close regioneditor
        writer.WriteEndDocument();

                writer.Close();
            }
            catch { }
        }
    }
}
