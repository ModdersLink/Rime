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

/// <summary>ColorKeyframe, in Havana, Warsaw.</summary>
public interface IColorKeyframe : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 RGBColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Time { get; set; }
}
