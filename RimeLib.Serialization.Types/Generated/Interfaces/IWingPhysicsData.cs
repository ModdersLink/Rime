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

/// <summary>WingPhysicsData, in Havana, Venice, Warsaw.</summary>
public interface IWingPhysicsData : IDataContainer
{
	float AngularVelocityLiftModifier { get; set; }
	float BaseAngleOfAttack { get; set; }
	float Drag { get; set; }
	CtrRef<ICurve2D> DragCoefficient { get; set; }
	float DragRotationModifier { get; set; }
	float FlapDrag { get; set; }
	float FlapLift { get; set; }
	float FlapTurnSpeed { get; set; }
	int InputForFlap { get; set; }
	float LandingFlapLift { get; set; }
	CtrRef<ILandingFlapData> LandingFlapLogic { get; set; }
	float Lift { get; set; }
	CtrRef<ICurve2D> LiftCoefficient { get; set; }
	CtrRef<ICurve2D> MaxFlapAngleScaleFactor { get; set; }
	float VisualFlapAngleLimit { get; set; }
	float VisualFlapTurnSpeed { get; set; }
}
