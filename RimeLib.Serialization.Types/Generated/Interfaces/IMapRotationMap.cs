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

/// <summary>MapRotationMap, in Havana.</summary>
public interface IMapRotationMap : IDataContainerPolicyAsset
{
	/// <summary>In Havana.</summary>
	string FullMapName { get; set; }
	/// <summary>In Havana.</summary>
	string MapName { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Mod { get; set; }
}
