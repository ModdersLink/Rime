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

/// <summary>MusicFadeData, in Havana, Warsaw.</summary>
public interface IMusicFadeData : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	bool EqualPower { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FadeInLength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	MusicFadeType FadeInType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FadeOutLength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	MusicFadeType FadeOutType { get; set; }
	/// <summary>In Warsaw.</summary>
	MusicSyncType SyncType { get; set; }
}
