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

/// <summary>ANTBoneTrackData, in Havana.</summary>
public interface IANTBoneTrackData : ILayeredTransformTrackData
{
	/// <summary>In Havana.</summary>
	bool ApplyLayeredTransform { get; set; }
	/// <summary>In Havana.</summary>
	string BoneName { get; set; }
	/// <summary>In Havana.</summary>
	bool RelativeToParent { get; set; }
	/// <summary>In Havana.</summary>
	bool RelativeToParentConvert { get; set; }
}
