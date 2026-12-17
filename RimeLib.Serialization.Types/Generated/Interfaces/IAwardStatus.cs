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

/// <summary>AwardStatus, in Venice, Warsaw.</summary>
public interface IAwardStatus : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	string Code { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<ICounterStatus> Counters { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint CurrentValue { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool IsCounting { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint OriginalValue { get; set; }
}
