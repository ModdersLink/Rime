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

/// <summary>EventTrackData, in Havana, Warsaw.</summary>
public interface IEventTrackData : ISchematicPinTrackData
{
	/// <summary>In Havana.</summary>
	int AntiEventId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool FireEventsUponSkip { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IEventKeyframe> Keyframes { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UpdatePropertiesAtEvents { get; set; }
}
