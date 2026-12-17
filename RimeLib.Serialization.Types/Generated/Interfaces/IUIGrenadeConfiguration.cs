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

/// <summary>UIGrenadeConfiguration, in Havana, Warsaw.</summary>
public interface IUIGrenadeConfiguration : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float DisappearDist { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FadeStartDist { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float IconVerticalOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MagneticEdgeFarDist { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MagneticEdgeNearDist { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MagneticEdgeOffsetMultiplierFar { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MagneticEdgeOffsetMultiplierNear { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxScaleAtDist { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinScaleAtDist { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WarningDisappearDist { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WarningFadeStartDist { get; set; }
}
