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

/// <summary>SoldierMovementSequenceData, in Venice, Warsaw.</summary>
public interface ISoldierMovementSequenceData : IMovementActionData
{
	/// <summary>In Venice, Warsaw.</summary>
	bool IgnoreRecordingIndexFilter { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int InputRecordingIndex { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IRecordedInputData> RecordedInput { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ReportWhenFinished { get; set; }
}
