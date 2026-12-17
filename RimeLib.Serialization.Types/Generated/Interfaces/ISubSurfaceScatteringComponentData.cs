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

/// <summary>SubSurfaceScatteringComponentData, in Havana, Warsaw.</summary>
public interface ISubSurfaceScatteringComponentData : IVisualEnvironmentComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AdvancedSssEnable { get; set; }
	/// <summary>In Havana.</summary>
	float AdvancedSssMat0Blend { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 AdvancedSssMat0EdgeShadow { get; set; }
	/// <summary>In Havana.</summary>
	float AdvancedSssMat0SpecularShadow { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 AdvancedSssMat0Width { get; set; }
	/// <summary>In Havana.</summary>
	float AdvancedSssMat1Blend { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 AdvancedSssMat1EdgeShadow { get; set; }
	/// <summary>In Havana.</summary>
	float AdvancedSssMat1SpecularShadow { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 AdvancedSssMat1Width { get; set; }
	/// <summary>In Havana.</summary>
	float AdvancedSssMat2Blend { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 AdvancedSssMat2EdgeShadow { get; set; }
	/// <summary>In Havana.</summary>
	float AdvancedSssMat2SpecularShadow { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 AdvancedSssMat2Width { get; set; }
	/// <summary>In Havana.</summary>
	float AdvancedSssMat3Blend { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 AdvancedSssMat3EdgeShadow { get; set; }
	/// <summary>In Havana.</summary>
	float AdvancedSssMat3SpecularShadow { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 AdvancedSssMat3Width { get; set; }
	/// <summary>In Havana.</summary>
	float AdvancedSssMat4Blend { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 AdvancedSssMat4EdgeShadow { get; set; }
	/// <summary>In Havana.</summary>
	float AdvancedSssMat4SpecularShadow { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 AdvancedSssMat4Width { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 SimpleSssColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SimpleSssRolloffKeyLight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SimpleSssRolloffLocalLight { get; set; }
}
