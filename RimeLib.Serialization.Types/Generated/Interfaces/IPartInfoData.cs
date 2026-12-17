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

/// <summary>PartInfoData, in Venice, Warsaw.</summary>
public interface IPartInfoData : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	AxisAlignedBox Aabb { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 Translation { get; set; }
}
