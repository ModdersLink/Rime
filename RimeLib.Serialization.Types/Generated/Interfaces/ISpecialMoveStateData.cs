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

/// <summary>SpecialMoveStateData, in Venice, Warsaw.</summary>
public interface ISpecialMoveStateData : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	float ExitAnimationDrivenStateVelocity { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<ISpecialMoveInterpolatedPoint> GravityPoints { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool KeepInitialSoldierDirection { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MaxDistanceScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MaxHeightScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MaxObjectLengthScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MinDistanceScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MinHeightScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MinObjectLengthScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<ISpecialMoveInterpolatedPoint> MotionPoints { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float OptimumDistanceFromObject { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float OptimumHeightOfObject { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float OptimumLengthOfObject { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	SpecialMovesPoseType OverridePose { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	SpecialMovesPoseType ResetPose { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ScaleWithDistanceToObject { get; set; }
}
