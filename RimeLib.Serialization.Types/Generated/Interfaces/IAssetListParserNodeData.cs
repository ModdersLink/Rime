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

/// <summary>AssetListParserNodeData, in Havana.</summary>
public interface IAssetListParserNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort AssetList { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> Outputs { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> UnconnectedAsset { get; set; }
}
