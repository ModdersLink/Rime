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

/// <summary>DecalRibbonEntityData, in Warsaw.</summary>
public interface IDecalRibbonEntityData : IRenderVolumeEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	List<Vec3> Points { get; set; }
	/// <summary>In Warsaw.</summary>
	float RibbonHeight { get; set; }
	/// <summary>In Warsaw.</summary>
	float RibbonOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	float RibbonWidth { get; set; }
}
