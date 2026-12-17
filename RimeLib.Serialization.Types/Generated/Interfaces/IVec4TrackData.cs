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

/// <summary>Vec4TrackData, in Havana, Warsaw.</summary>
public interface IVec4TrackData : IPropertyTrackBaseData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFloatTrackData> W { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFloatTrackData> X { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFloatTrackData> Y { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFloatTrackData> Z { get; set; }
}
