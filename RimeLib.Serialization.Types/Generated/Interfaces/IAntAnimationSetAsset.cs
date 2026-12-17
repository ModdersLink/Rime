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

/// <summary>AntAnimationSetAsset, in Havana, Venice, Warsaw.</summary>
public interface IAntAnimationSetAsset : IAsset
{
	int ActorAssetIndex { get; set; }
	bool AllowAnimationCulling { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ResourceRef AssetBankResource { get; set; }
	List<int> ClipAssetIndices { get; set; }
	List<int> LoopingClipAssetIndices { get; set; }
	int SceneOpMatrixAssetIndex { get; set; }
	CtrRef<ISkeletonAsset> SkeletonAsset { get; set; }
	bool UseTraj2Ref { get; set; }
}
