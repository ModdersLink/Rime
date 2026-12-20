using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Serialization.Generation;

namespace RimeLib.Serialization.Frostbite2_0.Ebx;

public class EbxTypesGenerator : IEbxTypesGenerator
{
    private List<ClassType> m_Classes = [];
    private List<EnumType> m_Enums = [];
    
    public EngineType[] GetSupportedEngines()
    {
        return [EngineType.Frostbite2_0];
    }

    public Game? ParseGame()
    {
        throw new System.NotImplementedException();
    }

    public void ParseEbx(string p_Name, IMountedObject p_EbxVariant)
    {
        // Check to see if this class or enum exists already
        if (m_Classes.Any(p_Class => p_Class.Name == p_Name) ||
            m_Enums.Any(p_Enum => p_Enum.Name == p_Name))
            return;
        
        // Create a parser
        var s_EbxReader = new EbxReader();

        var s_Partition = s_EbxReader.ParsePartition(p_Name, p_EbxVariant.FirstVariant);

        var s_TypeDescriptors = s_EbxReader.TypeDescriptors;
        var s_FieldDescriptors = s_EbxReader.FieldDescriptors;
        
        foreach (var s_Type in s_TypeDescriptors)
        {
            var s_Fields = new List<FieldType>();

            for (var s_FieldIndex = s_Type.LayoutDescriptor;
                 s_FieldIndex < (s_Type.LayoutDescriptor + s_Type.FieldCount);
                 ++s_FieldIndex)
            {
                var s_FieldDescriptor = s_FieldDescriptors[s_FieldIndex];

                if (s_FieldDescriptor.Flags.Type == RimeLib.Frostbite.Core.FieldType.Void)
                {
                    // TODO: Parse Type Instance
                    continue;
                }
            }
        }
    }
}