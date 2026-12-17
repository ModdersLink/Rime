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

/// <summary>AntTrackItemData, in Venice, Warsaw.</summary>
public interface IAntTrackItemData : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef Controller { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint NumTicks { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ResumeAtEnd { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int SequenceTrackIndex { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int StartTime { get; set; }
}
