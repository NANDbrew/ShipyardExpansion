using SailwindConsole;
using SailwindConsole.Commands;
using ShipyardExpansion.Scripts;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ShipyardExpansion.ConsoleCommands
{
    internal class ExportSailTemplatesCommand : Command
    {
        public override string Name => "ExportSailTemplates";

        //public override string[] Aliases => new string[]{ "GSI" };

        public override string Usage => "";

        public override string Description => "Export sail textures and CSV references";

        public override int MinArgs => 0;

        public override void OnRun(List<string> args)
        {
            Dictionary<string, List<int>> dict = new Dictionary<string, List<int>>();
            Dictionary<string, Texture2D> dict2 = new Dictionary<string, Texture2D>();
            for (int i = 0; i < PrefabsDirectory.instance.sails.Length; i++)
            {
                if (PrefabsDirectory.instance.sails[i] == null) continue;
                var tex = (Texture2D)PrefabsDirectory.instance.sails[i].GetComponent<Sail>().cloth.GetComponent<Renderer>().material.mainTexture;
                var tex2 = tex.GetPixels();
                var tex3 = new Texture2D(tex.width, tex.height);
                tex3.SetPixels(tex2);
                if (!dict.ContainsKey(tex.name))
                {
                    dict[tex.name] = new List<int>();
                    dict2[tex.name] = tex3;
                }
                    
                dict[tex.name].Add(i);
            }
            string path = Path.Combine(Directory.GetParent(Plugin.instance.Info.Location).FullName, "SailTextureTemplates");
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            foreach (var entry in dict)
            {
                try
                {
                    string name = entry.Key;
                    string text = String.Join(",", entry.Value);
                    Texture2D tex = dict2[name];
                    File.WriteAllText(Path.Combine(path, name) + ".csv", text);
                    ModConsoleLog.Log(Plugin.instance.Info, "Wrote file: " + name + ".csv");
                    File.WriteAllBytes(Path.Combine(path, name) + ".png", tex.EncodeToPNG());
                    ModConsoleLog.Log(Plugin.instance.Info, "Wrote file: " + name + ".png");
                }
                catch (Exception e)
                {
                    ModConsoleLog.Error(Plugin.instance.Info, e.Message);
                }
            }



        }

    }
    
}
