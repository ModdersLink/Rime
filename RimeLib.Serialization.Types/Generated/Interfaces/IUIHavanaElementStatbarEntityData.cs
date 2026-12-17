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

/// <summary>UIHavanaElementStatbarEntityData, in Havana.</summary>
public interface IUIHavanaElementStatbarEntityData : IUIElementEntityData
{
	/// <summary>In Havana.</summary>
	float StatbarCurrent { get; set; }
	/// <summary>In Havana.</summary>
	float StatbarMax { get; set; }
	/// <summary>In Havana.</summary>
	float StatbarMin { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> StatbarStyle { get; set; }
}
