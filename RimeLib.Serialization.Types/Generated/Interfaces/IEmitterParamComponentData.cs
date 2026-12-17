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

/// <summary>EmitterParamComponentData, in Havana, Warsaw.</summary>
public interface IEmitterParamComponentData : IVisualEnvironmentComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	EmitterParamOverride Parameter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Value { get; set; }
}
