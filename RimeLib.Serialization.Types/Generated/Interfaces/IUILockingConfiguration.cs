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

/// <summary>UILockingConfiguration, in Havana, Warsaw.</summary>
public interface IUILockingConfiguration : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	string DefaultChevronIcon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string DefaultTargetIcon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DistanceMaxScaleMod { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DistanceScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int DistanceTextOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> Font { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int LockTextOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string LockedGuidingText { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int LockedQuadSpacing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string LockedText { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LockingBlinkRate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int LockingQuadSpacingStart { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string NotLockedGuidingText { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PulseDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int PulseTargetChevronSpacing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor TextColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TextOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TextScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float UnavalibleAlpha { get; set; }
}
