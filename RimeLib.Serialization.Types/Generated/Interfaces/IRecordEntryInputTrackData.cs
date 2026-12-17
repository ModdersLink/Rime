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

/// <summary>RecordEntryInputTrackData, in Warsaw.</summary>
public interface IRecordEntryInputTrackData : IRecordTrackChildrenData
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IFloatTrackData> AimingPitch { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IFloatTrackData> AimingYaw { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IFloatTrackData> DigitalBitFlagsInput { get; set; }
	/// <summary>In Warsaw.</summary>
	uint EntryId { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IFloatTrackData> FireInput { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IFloatTrackData> PitchInput { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IFloatTrackData> RollInput { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IFloatTrackData> ThrottleInput { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IFloatTrackData> YawInput { get; set; }
}
