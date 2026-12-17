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

/// <summary>UIElementColor, in Havana, Warsaw.</summary>
public interface IUIElementColor : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float Alpha { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string PropertyName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 Rgb { get; set; }
}
