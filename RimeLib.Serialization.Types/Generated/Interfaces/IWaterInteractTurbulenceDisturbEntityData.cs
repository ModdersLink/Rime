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

/// <summary>WaterInteractTurbulenceDisturbEntityData, in Warsaw.</summary>
public interface IWaterInteractTurbulenceDisturbEntityData : ISpatialEntityData, IDataBusPeer
{
	/// <summary>In Warsaw.</summary>
	float AreaSizeX { get; set; }
	/// <summary>In Warsaw.</summary>
	float AreaSizeZ { get; set; }
	/// <summary>In Warsaw.</summary>
	float DisturbFreq { get; set; }
	/// <summary>In Warsaw.</summary>
	float DisturbSize { get; set; }
	/// <summary>In Warsaw.</summary>
	float DisturbVel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
}
