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

/// <summary>UIConsumableDescription, in Havana.</summary>
public interface IUIConsumableDescription : IUIItemWithRarenessDescription
{
	/// <summary>In Havana.</summary>
	string Category { get; set; }
	/// <summary>In Havana.</summary>
	string Description { get; set; }
	/// <summary>In Havana.</summary>
	string ImageName { get; set; }
	/// <summary>In Havana.</summary>
	string Label { get; set; }
	/// <summary>In Havana.</summary>
	int SellPrice { get; set; }
	/// <summary>In Havana.</summary>
	int SortValue { get; set; }
}
