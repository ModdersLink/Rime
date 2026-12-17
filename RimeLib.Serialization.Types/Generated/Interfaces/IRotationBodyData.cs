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

/// <summary>RotationBodyData, in Havana, Venice, Warsaw.</summary>
public interface IRotationBodyData : IMovingBodyData
{
	float AngularConstraintMax { get; set; }
	float AngularConstraintMin { get; set; }
	float AngularMomentumDamping { get; set; }
	float AngularMomentumDampingAcc { get; set; }
	float AngularMomentumDampingDeacc { get; set; }
	float AngularMomentumMultiplier { get; set; }
	float AngularMomentumThreshold { get; set; }
	CtrRef<IExtendedConstraintsData> ExtendedConstraints { get; set; }
	int RotationAxis { get; set; }
	bool UseAngularConstraint { get; set; }
	bool UseAngularMomentumDamping { get; set; }
	bool UseAngularMomentumThreshold { get; set; }
	bool UsePostSatisfyConstraints { get; set; }
}
