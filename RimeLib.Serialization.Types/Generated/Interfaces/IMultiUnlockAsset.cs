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

/// <summary>MultiUnlockAsset, in Warsaw.</summary>
public interface IMultiUnlockAsset : IUnlockAssetBase, IDataContainerPolicyAsset
{
	/// <summary>In Warsaw.</summary>
	RefArray<IUnlockAssetBase> Unlocks { get; set; }
}
