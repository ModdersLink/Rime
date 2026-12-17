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

/// <summary>PropertySortScopeStageData, in Havana, Warsaw.</summary>
public interface IPropertySortScopeStageData : ISoundScopeStageData
{
	/// <summary>In Havana, Warsaw.</summary>
	uint Count { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	PropertySortScopeStageOrder Order { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ScopeStageSortProperty Property { get; set; }
}
