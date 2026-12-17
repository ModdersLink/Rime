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

/// <summary>UIMinimapDistanceFieldParams, in Venice, Warsaw.</summary>
public interface IUIMinimapDistanceFieldParams : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	float AlphaThreshold { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec4 ColorTint { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IUIDistanceFieldAsset> DistanceField { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float DistanceScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec4 OutlineColor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float OutlineInner { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float OutlineOuter { get; set; }
}
