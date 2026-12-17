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

/// <summary>GameTweakSniper, in Havana, Warsaw.</summary>
public interface IGameTweakSniper : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float GlintToShotFiredDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HideAfterShotDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TimeHidden { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TimeUpBeforeScopeGlint { get; set; }
}
