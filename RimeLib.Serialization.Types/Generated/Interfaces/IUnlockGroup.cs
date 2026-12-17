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

/// <summary>UnlockGroup, in Warsaw.</summary>
public interface IUnlockGroup : IAsset
{
	/// <summary>In Warsaw.</summary>
	RefArray<IUnlockAssetBase> Unlocks { get; set; }
	/// <summary>In Warsaw.</summary>
	string groupName { get; set; }
}
