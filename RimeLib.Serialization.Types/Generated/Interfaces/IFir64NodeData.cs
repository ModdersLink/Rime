///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>Fir64NodeData, in Havana.</summary>
public interface IFir64NodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> DefaultAsset { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Fir64Asset { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Out { get; set; }
	/// <summary>In Havana.</summary>
	ISoundGraphPluginRef Plugin { get; set; }
}
