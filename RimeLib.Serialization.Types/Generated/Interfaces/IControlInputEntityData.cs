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

/// <summary>ControlInputEntityData, in Warsaw.</summary>
public interface IControlInputEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	float RotationPitch { get; set; }
	/// <summary>In Warsaw.</summary>
	float RotationRoll { get; set; }
	/// <summary>In Warsaw.</summary>
	float RotationYaw { get; set; }
	/// <summary>In Warsaw.</summary>
	int TakeControlEntryIndex { get; set; }
	/// <summary>In Warsaw.</summary>
	float Throttle { get; set; }
}
