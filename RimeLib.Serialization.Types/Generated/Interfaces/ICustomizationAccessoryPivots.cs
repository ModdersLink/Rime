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

/// <summary>CustomizationAccessoryPivots, in Havana, Warsaw.</summary>
public interface ICustomizationAccessoryPivots : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 AccessoryPivotPos { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 BarrelPivotPos { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 BasePivotPos { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 OpticPivotPos { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 UnderBarrelPivotPos { get; set; }
}
