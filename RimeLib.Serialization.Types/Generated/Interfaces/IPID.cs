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

/// <summary>PID, in Havana, Warsaw.</summary>
public interface IPID : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float D { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float I { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxError { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxITerm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxPTerm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxSumError { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float P { get; set; }
}
