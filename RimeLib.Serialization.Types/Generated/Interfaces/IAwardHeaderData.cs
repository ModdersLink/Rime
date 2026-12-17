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

/// <summary>AwardHeaderData, in Venice, Warsaw.</summary>
public interface IAwardHeaderData : IAbstractAwardData
{
	/// <summary>In Venice, Warsaw.</summary>
	AwardGroup Group { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	StatsMultiplicity Multiplicity { get; set; }
}
