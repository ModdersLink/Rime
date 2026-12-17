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

/// <summary>LinearTime, in Havana, Warsaw.</summary>
public interface ILinearTime : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float Distance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Time { get; set; }
}
