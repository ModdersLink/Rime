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

/// <summary>UIAwardsScreenCompData, in Havana, Venice, Warsaw.</summary>
public interface IUIAwardsScreenCompData : IUIComponentData
{
	RefArray<IStatsCategoryBaseData> TrackableAwardCol { get; set; }
	RefArray<IStatsCategoryBaseData> TrackableAwardRow { get; set; }
}
