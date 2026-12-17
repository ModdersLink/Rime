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

/// <summary>SpartaEorTeamStats, in Warsaw.</summary>
public interface ISpartaEorTeamStats : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Warsaw.</summary>
	float Score { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort TeamId { get; set; }
}
