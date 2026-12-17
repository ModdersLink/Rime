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

/// <summary>HavokAsset, in Havana, Venice, Warsaw.</summary>
public interface IHavokAsset : IAsset
{
	RefArray<IDataContainer> ExternalAssets { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<int> NumShapeKeysInContactPointProperties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ResourceRef Resource { get; set; }
	/// <summary>In Venice.</summary>
	float Scale { get; set; }
}
