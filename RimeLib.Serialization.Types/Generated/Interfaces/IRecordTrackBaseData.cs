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

/// <summary>RecordTrackBaseData, in Warsaw.</summary>
public interface IRecordTrackBaseData : ILinkTrackData
{
	/// <summary>In Warsaw.</summary>
	int FramesToSkipPerKey { get; set; }
}
