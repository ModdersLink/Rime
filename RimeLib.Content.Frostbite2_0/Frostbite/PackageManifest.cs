using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace RimeLib.Content.Frostbite2_0.Frostbite
{
    public class PackageManifest
    {
        public string Path { get; set; }

        public bool Authoritative { get; set; }

        public bool HasContent { get; set; }

        public string Name 
        { 
            get => m_HasName ? m_Name! : "";
            set { m_Name = value; m_HasName = true; } 
        }

        public int Version 
        {
            get => m_Version;
            set { m_Version = value; m_HasVersion = true; } 
        }

        public int MountOrder 
        {
            get => m_MountOrder;
            set { m_MountOrder = value; m_HasMountOrder = true; } 
        }

        public int RequireVersion 
        {
            get => m_RequireVersion;
            set { m_RequireVersion = value; m_HasRequireVersion = true; } 
        }

        // The engine only mounts content from a package that is authoritative or has a mount order.
        public bool HasMountOrder => m_HasMountOrder;

        public List<string> Licenses { get; } = new List<string>();

        // Each entry is one RequireLicense line. Every line needs one of its licenses.
        public List<string[]> RequiredLicenses { get; } = new List<string[]>();

        private string? m_Name;
        private bool m_HasName;

        private int m_Version;
        private bool m_HasVersion;

        private int m_MountOrder;
        private bool m_HasMountOrder;

        private int m_RequireVersion;
        private bool m_HasRequireVersion;

        public PackageManifest(string p_Path)
        {
            Path = p_Path;
            ParseManifest(File.ReadAllText(Path));
        }

        public PackageManifest(byte[] p_Data, string p_Path)
        {
            Path = p_Path;
            ParseManifest(Encoding.UTF8.GetString(p_Data));   
        }

        public PackageManifest(string p_Data, string p_Path)
        {
            Path = p_Path;
            ParseManifest(p_Data);
        }

        private void ParseManifest(string p_Data)
        {
            var s_Lines = p_Data.Split(new[] {'\n'}, StringSplitOptions.RemoveEmptyEntries)
                    .Select(p_Line => p_Line.Replace("\r", "").Trim())
                    .Where(p_Line => !string.IsNullOrWhiteSpace(p_Line));

            // Read like fb::Manifest: the command ends at the first space, '#' starts a comment and
            // commands such as License can repeat.
            foreach (var s_Line in s_Lines)
            {
                if (s_Line.StartsWith('#'))
                    continue;
                }

                var s_Key = s_Line.Substring(0, s_Index).Trim();
                var s_Value = s_Line.Substring(s_Index).Trim();

                // Hack for MOHW, we don't care about licenses
                if (s_Key == "License")
                    continue;

                s_Entries.Add(s_Key, s_Value);
            }

                var s_Index = s_Line.IndexOf(' ');
                var s_Key = s_Index == -1 ? s_Line : s_Line.Substring(0, s_Index);
                var s_Value = s_Index == -1 ? "" : s_Line.Substring(s_Index).Trim();

                switch (s_Key)
                {
                    case "Authoritative":
                        Authoritative = true;
                        break;

                    case "HasContent":
                        HasContent = true;
                        break;

                    case "Name":
                        Name = s_Value;
                        break;

                    case "Version":
                        Version = int.Parse(s_Value);
                        break;

                    case "MountOrder":
                        MountOrder = int.Parse(s_Value);
                        break;

                    case "RequireVersion":
                        RequireVersion = int.Parse(s_Value);
                        break;

                    case "License":
                        Licenses.Add(s_Value);
                        break;

                    case "RequireLicense":
                        RequiredLicenses.Add(s_Value.Split('|'));
                        break;

                    case "Signature":
                    case "RequireBits":
                    case "Executable":
                    case "Location":
                    case "Flag":
                    case "KeyValue":
                        break;

                    default:
                        throw new Exception($"Tried to load a package with unknown attribute '{s_Key}'.");
                }
            }
        }

        public string Serialize()
        {
            using (var s_Writer = new StringWriter())
            {
                if (Authoritative)
                    s_Writer.WriteLine("Authoritative");

                if (HasContent)
                    s_Writer.WriteLine("HasContent");

                if (m_HasName)
                    s_Writer.WriteLine("Name " + Name);

                if (m_HasVersion)
                    s_Writer.WriteLine("Version " + Version);

                if (m_HasMountOrder)
                    s_Writer.WriteLine("MountOrder " + MountOrder);

                if (m_HasRequireVersion)
                    s_Writer.WriteLine("RequireVersion " + RequireVersion);

                s_Writer.Flush();

                return s_Writer.ToString();
            }
        }
    }
}
