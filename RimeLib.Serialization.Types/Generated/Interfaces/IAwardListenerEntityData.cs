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

/// <summary>AwardListenerEntityData, in Havana, Warsaw.</summary>
public interface IAwardListenerEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> FilteredAwards { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	float PausedRequeueTime { get; set; }
	/// <summary>In Havana.</summary>
	float PausedResumeTime { get; set; }
}
