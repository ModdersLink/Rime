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

/// <summary>ANTBlendKeyframe, in Havana, Warsaw.</summary>
public interface IANTBlendKeyframe : ITimelineKeyframeData
{
	/// <summary>In Havana, Warsaw.</summary>
	ANTBlendCurveType BlendCurveType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BlendScale { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> CurveData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Length { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Time { get; set; }
}
