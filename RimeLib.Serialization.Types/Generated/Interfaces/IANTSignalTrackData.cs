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

/// <summary>ANTSignalTrackData, in Havana, Warsaw.</summary>
public interface IANTSignalTrackData : ILinkTrackData
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IPropertyTrackBaseData> SignalTracks { get; set; }
}
