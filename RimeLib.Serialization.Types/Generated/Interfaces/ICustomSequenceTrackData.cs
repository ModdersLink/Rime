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

/// <summary>CustomSequenceTrackData, in Venice, Warsaw.</summary>
public interface ICustomSequenceTrackData : IEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<ICustomSequenceTrackEventMapping> EventMap { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<ICustomSequenceTrackLinkMapping> InputLinkMap { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<ICustomSequenceTrackLinkMapping> OutputLinkMap { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<ICustomSequenceTrackPropertyMapping> SourceAndTargetPropertyMap { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<ICustomSequenceTrackPropertyMapping> SourcePropertyMap { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<ICustomSequenceTrackPropertyMapping> TargetPropertyMap { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string TrackName { get; set; }
}
