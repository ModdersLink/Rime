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

/// <summary>CounterStatus, in Venice, Warsaw.</summary>
public interface ICounterStatus : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	float CurrentValue { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float OriginalValue { get; set; }
}
