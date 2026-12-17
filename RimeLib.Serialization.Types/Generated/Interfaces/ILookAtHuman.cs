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

/// <summary>LookAtHuman, in Havana, Warsaw.</summary>
public interface ILookAtHuman : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float DelayMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DelayMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LengthMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LengthMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	AntSpeedLevel SpeedLevel { get; set; }
}
