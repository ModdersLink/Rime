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

/// <summary>RadiosityMaterialEntityData, in Warsaw.</summary>
public interface IRadiosityMaterialEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IObjectBlueprint> Blueprint { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 Color { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Emissive { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	ulong MaterialId { get; set; }
}
