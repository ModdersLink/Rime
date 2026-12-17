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

/// <summary>AISoundComponentData, in Havana.</summary>
public interface IAISoundComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	float ActiveSoundTime { get; set; }
	/// <summary>In Havana.</summary>
	float MinVolumeAlpha { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PingIconBehavior { get; set; }
	/// <summary>In Havana.</summary>
	string PingIconName { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 PingIconOffset { get; set; }
	/// <summary>In Havana.</summary>
	float RadiusMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float SpottingTime { get; set; }
}
