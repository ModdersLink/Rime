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

/// <summary>UIMinimapData, in Havana, Venice, Warsaw.</summary>
public interface IUIMinimapData : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	CtrRef<ITextureAsset> AirRadarFadeTexture { get; set; }
	float AirRadarRange { get; set; }
	/// <summary>In Venice.</summary>
	float CombatAreaAlphaThreshold { get; set; }
	/// <summary>In Venice.</summary>
	Vec4 CombatAreaColor { get; set; }
	/// <summary>In Venice.</summary>
	float CombatAreaDistanceScale { get; set; }
	/// <summary>In Venice.</summary>
	float CombatAreaFadeSpeed { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ITextureAsset> CombatAreaMultiplyTexture { get; set; }
	/// <summary>In Venice.</summary>
	Vec2 CombatAreaMultiplyWrapAmount { get; set; }
	/// <summary>In Venice.</summary>
	float CombatAreaScale { get; set; }
	/// <summary>In Venice.</summary>
	IUIMinimapDistanceFieldParams Detail { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ITextureAsset> DetailTexture { get; set; }
	/// <summary>In Venice.</summary>
	Vec4 DetailTextureTint { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ITextureAsset> FadeTexture { get; set; }
	/// <summary>In Venice.</summary>
	float StreamingMinimapDelay { get; set; }
	/// <summary>In Venice.</summary>
	float StreamingMinimapTransitionSpeed { get; set; }
	/// <summary>In Venice.</summary>
	bool UseCombatAreaTexture { get; set; }
	/// <summary>In Venice.</summary>
	bool UseStreamingMinimap { get; set; }
	/// <summary>In Venice.</summary>
	IUIMinimapDistanceFieldParams Vegetation { get; set; }
	/// <summary>In Venice.</summary>
	Vec2 WorldCenter { get; set; }
	/// <summary>In Venice.</summary>
	float WorldRange { get; set; }
	float WorldRotation { get; set; }
	/// <summary>In Venice.</summary>
	float WorldSize { get; set; }
}
