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

/// <summary>UIElementGradient, in Havana, Warsaw.</summary>
public interface IUIElementGradient : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor BottomLeftColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor BottomRightColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor TopLeftColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor TopRightColor { get; set; }
}
