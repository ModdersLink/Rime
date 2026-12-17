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

/// <summary>CameraLeapData, in Venice, Warsaw.</summary>
public interface ICameraLeapData : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	float FovModifier { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Time { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	LinearTransform Transform { get; set; }
}
