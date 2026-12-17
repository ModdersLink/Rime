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

/// <summary>PhysicsDrivenAnimationEntityBinding, in Havana, Venice, Warsaw.</summary>
public interface IPhysicsDrivenAnimationEntityBinding : IEbxSerializable
{
	IAntRef AimLeftRight { get; set; }
	IAntRef AimUpDown { get; set; }
	IAntRef Crouch { get; set; }
	IAntRef CustomizationScreen { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef EyeWaterDepth { get; set; }
	IAntRef FalseSignal { get; set; }
	IAntRef ForceSetTrajectory { get; set; }
	IAntRef GroundAngleFromNormal { get; set; }
	IAntRef GroundAngleX { get; set; }
	IAntRef GroundAngleZ { get; set; }
	IAntRef GroundDistance { get; set; }
	IAntRef GroundNormal { get; set; }
	IAntRef GroundSupported { get; set; }
	IAntRef InAir { get; set; }
	IAntRef InputBackward { get; set; }
	IAntRef InputForward { get; set; }
	IAntRef InputLeft { get; set; }
	IAntRef InputRight { get; set; }
	IAntRef IsClientAnimatable { get; set; }
	IAntRef IsEnemy { get; set; }
	IAntRef Jump { get; set; }
	IAntRef LeanLeftRight { get; set; }
	IAntRef LockArmsToCameraWeight { get; set; }
	IAntRef Minimal3pServer { get; set; }
	IAntRef Parachute { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef PhysicsMotionTarget { get; set; }
	IAntRef Prone { get; set; }
	IAntRef Skydive { get; set; }
	IAntRef Sprint { get; set; }
	IAntRef Swim { get; set; }
	IAntRef VerticalImpact { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef VerticalImpactSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef WaterDepth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef WindDirection { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef WindStrength { get; set; }
}
