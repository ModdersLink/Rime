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

/// <summary>PoissonRadialBlurData, in Venice, Warsaw.</summary>
public interface IPoissonRadialBlurData : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	float BlendFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec2 PoissonDiscScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float RadialExponent { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float RadialScale { get; set; }
}
