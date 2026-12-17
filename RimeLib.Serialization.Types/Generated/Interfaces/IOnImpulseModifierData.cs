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

/// <summary>OnImpulseModifierData, in Havana, Warsaw.</summary>
public interface IOnImpulseModifierData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float MagnitudeScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IMaterialDecl MaterialPair { get; set; }
}
