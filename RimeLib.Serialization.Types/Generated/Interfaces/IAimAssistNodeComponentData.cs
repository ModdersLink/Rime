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

/// <summary>AimAssistNodeComponentData, in Warsaw.</summary>
public interface IAimAssistNodeComponentData : IGameComponentData
{
	/// <summary>In Warsaw.</summary>
	bool ColorPlayerReticle { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Warsaw.</summary>
	bool GetTeamFromOwner { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 StickyCenterOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	TeamId Team { get; set; }
}
