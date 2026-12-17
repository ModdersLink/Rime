using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimeLib.Serialization.Types;

namespace RimeLib.Serialization.Frostbite2_0.Extensions
{
    public static class AntRefExtension
    {
        public static bool Valid(this IAntRef p_Val) => p_Val.AssetId != -1; // p_Val.AssetId != 0xFFFFFFFF;

        public static uint PackageId(this IAntRef p_Val) => ((uint)p_Val.AssetId >> 20) & 0x3FF;

        // this uses a reference used like a guid in ant
        public static uint ReferenceId(this IAntRef p_Val) => (uint)p_Val.AssetId & 0xFFFFF;

    }
}
