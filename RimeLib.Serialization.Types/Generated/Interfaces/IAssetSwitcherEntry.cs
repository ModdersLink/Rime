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

/// <summary>AssetSwitcherEntry, in Havana.</summary>
public interface IAssetSwitcherEntry : IAudioGraphNodePortGroup
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Input { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> UnconnectedAsset { get; set; }
}
