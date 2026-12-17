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

/// <summary>RecordRootTransformTrackData, in Warsaw.</summary>
public interface IRecordRootTransformTrackData : IRecordTrackChildrenData
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IKeyedTransformLayerData> KeyedTransformTrack { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ILayeredTransformTrackData> LayeredTransformTrack { get; set; }
}
