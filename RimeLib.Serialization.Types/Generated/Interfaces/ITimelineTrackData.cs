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

/// <summary>TimelineTrackData, in Havana, Warsaw.</summary>
public interface ITimelineTrackData : IGameObjectData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<ITimelineTrackDataConditionsBase> Conditions { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DependsOnAnimation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ExposePins { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsDisabled { get; set; }
}
