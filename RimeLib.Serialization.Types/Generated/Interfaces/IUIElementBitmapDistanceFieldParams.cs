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

/// <summary>UIElementBitmapDistanceFieldParams, in Havana, Warsaw.</summary>
public interface IUIElementBitmapDistanceFieldParams : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float AlphaThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DistanceScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor OutlineColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OutlineInner { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OutlineOuter { get; set; }
}
