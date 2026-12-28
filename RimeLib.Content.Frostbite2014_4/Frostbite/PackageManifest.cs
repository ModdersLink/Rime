using System.Text;
using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Frostbite2014_4.Frostbite;

public class PackageManifest
{
    public string Path { get; set; }

    public bool Authoritative { get; set; }

    public bool HasContent { get; set; }

    public string Name 
    { 
        get => m_Name ?? string.Empty;
        set { m_Name = value; } 
    }

    public int Version 
    {
        get => m_Version ?? 0;
        set { m_Version = value; } 
    }

    public int MountOrder 
    {
        get => m_MountOrder ?? 0;
        set { m_MountOrder = value; } 
    }

    public int RequireVersion 
    {
        get => m_RequireVersion ?? 0;
        set { m_RequireVersion = value; } 
    }

    public int PackageVersion
    {
        get => m_PackageVersion ?? 0;
        set { m_PackageVersion = value; }
    }
    
    public GUID InstallPackage
    {
        get => m_InstallPackage ?? GUID.Empty;
        set { m_InstallPackage = value; }
    }
    public string License 
    { 
        get => m_License ?? string.Empty;
        set { m_License = value; } 
    }

    private string? m_Name = null;
    
    private int? m_Version = null;
    private int? m_MountOrder = null;
    private int? m_RequireVersion = null;

    private int? m_PackageVersion = null;

    private GUID? m_InstallPackage = null;
    private string? m_License = null;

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

        var s_Entries = new Dictionary<string, string>();

        foreach (var s_Line in s_Lines)
        {
            // Changed to accomodate Battlefield 4, and DAI (thx dawnless sky)
            var s_Index = s_Line.LastIndexOf(" ", StringComparison.Ordinal);

            if (s_Index == -1)
            {
                s_Entries.Add(s_Line, "");
                continue;
            }

            var s_Key = s_Line.Substring(0, s_Index).Trim();
            var s_Value = s_Line.Substring(s_Index).Trim();

            if (s_Key == "License")
                continue;

            s_Entries.Add(s_Key, s_Value);
        }

        var s_Keys = new string[s_Entries.Keys.Count];
        s_Entries.Keys.CopyTo(s_Keys, 0);

        foreach (var s_Key in s_Keys)
        {
            var s_Value = s_Entries[s_Key];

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
                
                
                case "PackageVersion":
                    PackageVersion = int.Parse(s_Value);
                    break;
                
                
                case "InstallPackage":
                    InstallPackage = new GUID(s_Value);
                    break;
                case "License":
                    License = s_Value;
                    break;
                default:
                    throw new Exception($"Tried to load a package with unknown attribute '{s_Key}'.");
            }

            s_Entries.Remove(s_Key);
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

            if (m_Name != null)
                s_Writer.WriteLine("Name " + Name);

            if (m_Version != null)
                s_Writer.WriteLine("Version " + Version);

            if (m_MountOrder != null)
                s_Writer.WriteLine("MountOrder " + MountOrder);

            
            if (m_RequireVersion != null)
                s_Writer.WriteLine("RequireVersion " + RequireVersion);
            
            
            if (m_PackageVersion != null)
                s_Writer.WriteLine("PackageVersion " + PackageVersion);
            
            
            
            if (m_InstallPackage != null)
                s_Writer.WriteLine("InstallPackage " + InstallPackage.ToString());
            if (m_License != null)
                s_Writer.WriteLine("License " + License);


            s_Writer.Flush();

            return s_Writer.ToString();
        }
    }
}
