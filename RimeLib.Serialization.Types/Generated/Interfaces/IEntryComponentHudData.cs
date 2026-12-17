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

/// <summary>EntryComponentHudData, in Havana, Venice, Warsaw.</summary>
public interface IEntryComponentHudData : IEbxSerializable
{
	bool Frustum { get; set; }
	int Index { get; set; }
	bool MaximizeMiniMapOnEntry { get; set; }
	EntrySeatType SeatType { get; set; }
	bool Visible { get; set; }
}
