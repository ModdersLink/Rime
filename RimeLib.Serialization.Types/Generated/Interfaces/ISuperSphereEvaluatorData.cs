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

/// <summary>SuperSphereEvaluatorData, in Havana, Warsaw.</summary>
public interface ISuperSphereEvaluatorData : IEvaluatorData
{
	/// <summary>In Havana, Warsaw.</summary>
	float EndAzimuthAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EndZenithAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EndZenithAngleBound { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InnerRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InnerRadiusBound { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OuterRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 Pivot { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 Scale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StartAzimuthAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StartZenithAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StartZenithAngleBound { get; set; }
}
