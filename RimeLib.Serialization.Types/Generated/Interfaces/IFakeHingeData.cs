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

/// <summary>FakeHingeData, in Havana, Venice, Warsaw.</summary>
public interface IFakeHingeData : IFakePhysicsData
{
	float AngularDampening { get; set; }
	Vec3 ExtensionAxis { get; set; }
	float InertiaModifier { get; set; }
	float MaxAngle { get; set; }
	float MinAngle { get; set; }
	Vec3 Pivot { get; set; }
	float ProgressiveExponent { get; set; }
	float PullbackAcceleration { get; set; }
	Vec3 RotationAxis { get; set; }
}
