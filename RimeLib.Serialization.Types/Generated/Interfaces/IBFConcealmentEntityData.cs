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

/// <summary>BFConcealmentEntityData, in Warsaw.</summary>
public interface IBFConcealmentEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	float RevealDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RevealDistancePermanent { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RevealOnFire { get; set; }
}
