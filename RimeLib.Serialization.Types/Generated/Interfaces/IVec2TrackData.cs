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

/// <summary>Vec2TrackData, in Warsaw.</summary>
public interface IVec2TrackData : IPropertyTrackBaseData
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IFloatTrackData> X { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IFloatTrackData> Y { get; set; }
}
