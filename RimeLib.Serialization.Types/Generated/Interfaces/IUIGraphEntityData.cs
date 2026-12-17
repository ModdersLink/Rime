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

/// <summary>UIGraphEntityData, in Havana, Venice, Warsaw.</summary>
public interface IUIGraphEntityData : IEntityData
{
	List<IEventSpec> Events { get; set; }
	CtrRef<IUIGraphAsset> GraphAsset { get; set; }
	UIGraphPriority GraphPriority { get; set; }
	bool PopPreviousGraph { get; set; }
	UIState State { get; set; }
}
