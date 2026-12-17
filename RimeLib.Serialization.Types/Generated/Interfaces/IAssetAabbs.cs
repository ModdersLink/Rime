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

/// <summary>AssetAabbs, in Havana, Venice, Warsaw.</summary>
public interface IAssetAabbs : IEbxSerializable
{
	List<AxisAlignedBox> PartAabb { get; set; }
}
