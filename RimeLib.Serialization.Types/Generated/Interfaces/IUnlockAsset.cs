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

/// <summary>UnlockAsset, in Havana, Venice, Warsaw.</summary>
public interface IUnlockAsset : IUnlockAssetBase
{
	/// <summary>In Venice.</summary>
	RefArray<IAsset> LinkedTo { get; set; }
}
