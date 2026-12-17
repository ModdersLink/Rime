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

/// <summary>UINametag, in Venice.</summary>
public interface IUINametag : IDataContainer
{
	/// <summary>In Venice.</summary>
	float HealthFadeDistance { get; set; }
	/// <summary>In Venice.</summary>
	float HealthMaxDistance { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon Icon { get; set; }
	/// <summary>In Venice.</summary>
	float IconFadeDistance { get; set; }
	/// <summary>In Venice.</summary>
	float IconMaxDistance { get; set; }
	/// <summary>In Venice.</summary>
	float TargetInTimer { get; set; }
	/// <summary>In Venice.</summary>
	float TargetOutTimer { get; set; }
	/// <summary>In Venice.</summary>
	Vec3 TextColor { get; set; }
	/// <summary>In Venice.</summary>
	float TextFadeDistance { get; set; }
	/// <summary>In Venice.</summary>
	float TextMaxDistance { get; set; }
}
