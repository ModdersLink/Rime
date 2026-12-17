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

/// <summary>IconColorTint, in Havana.</summary>
public interface IIconColorTint : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	IUIElementColor Hovered { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor Normal { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor Selected { get; set; }
}
