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

/// <summary>AssetStatusNodeData, in Havana.</summary>
public interface IAssetStatusNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	bool AddToDebug { get; set; }
	/// <summary>In Havana.</summary>
	string DebugName { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Input { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort IsAsset { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort IsNewAsset { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort IsNewPrevious { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort IsNull { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Previous { get; set; }
}
