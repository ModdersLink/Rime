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

/// <summary>UIHitIndicatorIcon, in Warsaw.</summary>
public interface IUIHitIndicatorIcon : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	float BaseShowTime { get; set; }
	/// <summary>In Warsaw.</summary>
	float DamageToSecondsFactor { get; set; }
	/// <summary>In Warsaw.</summary>
	float EndOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	UIHitIndicatorIconType IconType { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxShowTime { get; set; }
	/// <summary>In Warsaw.</summary>
	float OffsetDuration { get; set; }
	/// <summary>In Warsaw.</summary>
	float StartOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	string TextureId { get; set; }
	/// <summary>In Warsaw.</summary>
	float TimeBeforeFadeOut { get; set; }
}
