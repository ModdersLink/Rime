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

/// <summary>GroupHavokAsset, in Havana, Venice, Warsaw.</summary>
public interface IGroupHavokAsset : IHavokAsset
{
	List<IAssetAabbs> Aabb { get; set; }
	/// <summary>In Venice.</summary>
	List<ushort> ExternalAssetScaleIndex { get; set; }
}
