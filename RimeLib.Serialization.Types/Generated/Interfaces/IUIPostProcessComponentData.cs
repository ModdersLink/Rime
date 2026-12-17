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

/// <summary>UIPostProcessComponentData, in Havana, Venice, Warsaw.</summary>
public interface IUIPostProcessComponentData : IUIComponentData
{
	float BShift { get; set; }
	/// <summary>In Venice.</summary>
	float Distort { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	float GShift { get; set; }
	/// <summary>In Venice.</summary>
	float Highlight { get; set; }
	/// <summary>In Venice.</summary>
	float HighlightThreshold { get; set; }
	CtrRef<ITextureAsset> NoiseTexture { get; set; }
	float RShift { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ITextureAsset> ScanlinesTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScanlinesVerticalWrap { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Slices { get; set; }
	float TimeScale { get; set; }
	/// <summary>In Venice.</summary>
	bool TweakMode { get; set; }
	float XPower { get; set; }
	float YPower { get; set; }
}
