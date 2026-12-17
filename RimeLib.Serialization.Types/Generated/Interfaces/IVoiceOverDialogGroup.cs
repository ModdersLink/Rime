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

/// <summary>VoiceOverDialogGroup, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverDialogGroup : IDataContainer
{
	CtrRef<ISoundAsset> Sound { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte TrackCount { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IVoiceOverDialogTrack> Tracks { get; set; }
}
