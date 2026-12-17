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

/// <summary>UINametagCompData, in Venice.</summary>
public interface IUINametagCompData : IUI3dIconCompData
{
	/// <summary>In Venice.</summary>
	Vec4 EnemyTint { get; set; }
	/// <summary>In Venice.</summary>
	Vec4 FriendlyTint { get; set; }
	/// <summary>In Venice.</summary>
	float HealthBarSize { get; set; }
	/// <summary>In Venice.</summary>
	float NameFontSize { get; set; }
	/// <summary>In Venice.</summary>
	float NameGlowSize { get; set; }
	/// <summary>In Venice.</summary>
	int OrderCooldown { get; set; }
	/// <summary>In Venice.</summary>
	Vec4 SquadTint { get; set; }
	/// <summary>In Venice.</summary>
	int TooltipCooldown { get; set; }
}
