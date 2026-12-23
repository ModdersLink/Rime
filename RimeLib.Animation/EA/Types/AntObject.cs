using RimeLib.Animation.EA.Attributes;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace RimeLib.Animation.EA.Types
{
    public abstract class AntObject
    {



        public AntGuid InstanceId { get; set; } = new();

        public string ObjectName { get; set; } = string.Empty;

        /// <summary>Whether the parsed blob carried a __base Data chain. The base pointer is left null
        /// when the base instance holds no data, as with DeltaTrajLayoutAsset's empty LayoutAsset base,
        /// and a writer has to mirror that to stay byte-faithful.</summary>
        public bool HasBaseData { get; set; } = false;


        private static readonly ConcurrentDictionary<Type, HashSet<uint>> c_Hashes = new();

        public bool ContainsHash(uint p_Hash) => c_Hashes.GetOrAdd(GetType(), Hashes).Contains(p_Hash);

        /// <summary>The hashes of a class and its base classes. A class can carry a binding per schema it appears in.</summary>
        private static HashSet<uint> Hashes(Type p_Type)
        {
            var s_Hashes = new HashSet<uint>();

            for (var s_Type = p_Type; s_Type != null && s_Type != typeof(AntObject); s_Type = s_Type.BaseType)
                s_Hashes.UnionWith(s_Type.GetCustomAttributes<AntBindingAttribute>(false).Select(p_Binding => p_Binding.Hash));

            return s_Hashes;
        }
    }
}
