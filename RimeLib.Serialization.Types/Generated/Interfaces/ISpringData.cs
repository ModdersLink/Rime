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

/// <summary>SpringData, in Havana, Venice, Warsaw.</summary>
public interface ISpringData : IEbxSerializable
{
	float AttachOffsetY { get; set; }
	float Damping { get; set; }
	float DisabledStrenghModifier { get; set; }
	float Length { get; set; }
	/// <summary>In Venice.</summary>
	float MaxSpringForce { get; set; }
	float ProgressiveExponent { get; set; }
	float ProgressiveStartRatio { get; set; }
	float Stiffness { get; set; }
	float VisualClipOffset { get; set; }
}
