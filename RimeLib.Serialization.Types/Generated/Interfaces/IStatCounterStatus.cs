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

/// <summary>StatCounterStatus, in Warsaw.</summary>
public interface IStatCounterStatus : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string Code { get; set; }
	/// <summary>In Warsaw.</summary>
	float CurrentValue { get; set; }
}
