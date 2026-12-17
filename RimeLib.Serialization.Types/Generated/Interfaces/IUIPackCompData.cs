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

/// <summary>UIPackCompData, in Havana, Warsaw.</summary>
public interface IUIPackCompData : IUIComponentData
{
	/// <summary>In Havana.</summary>
	IInventoryCategory AllCategoryDesc { get; set; }
	/// <summary>In Havana.</summary>
	List<IInventoryCategory> CategoryNamesList { get; set; }
}
