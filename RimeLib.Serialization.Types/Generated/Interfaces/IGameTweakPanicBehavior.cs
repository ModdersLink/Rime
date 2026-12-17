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

/// <summary>GameTweakPanicBehavior, in Havana, Warsaw.</summary>
public interface IGameTweakPanicBehavior : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float PanicBlastRadiusPercentage { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PrePanicTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TotalPanicTime { get; set; }
}
