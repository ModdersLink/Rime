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

/// <summary>EntityTrackBaseData, in Havana, Warsaw.</summary>
public interface IEntityTrackBaseData : ITimelineTrackData
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<ITimelineTrackData> Children { get; set; }
	/// <summary>In Warsaw.</summary>
	int Identifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool InheritedToChildConversationLines { get; set; }
	/// <summary>In Havana.</summary>
	bool Required { get; set; }
}
