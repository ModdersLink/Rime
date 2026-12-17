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

/// <summary>AttachedANTControlTrackData, in Havana.</summary>
public interface IAttachedANTControlTrackData : IANTControlTrackData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> AttachEntity { get; set; }
	/// <summary>In Havana.</summary>
	LinearTransform AttachOffset { get; set; }
}
