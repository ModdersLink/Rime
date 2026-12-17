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

/// <summary>BFServerConfigurationData, in Venice, Warsaw.</summary>
public interface IBFServerConfigurationData : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	string Licenses { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ScoreMultiplier { get; set; }
}
