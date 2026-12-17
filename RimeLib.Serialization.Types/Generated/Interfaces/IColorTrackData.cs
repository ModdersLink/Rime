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

/// <summary>ColorTrackData, in Havana, Warsaw.</summary>
public interface IColorTrackData : IPropertyTrackBaseData
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IColorKeyframe> Keyframes { get; set; }
}
