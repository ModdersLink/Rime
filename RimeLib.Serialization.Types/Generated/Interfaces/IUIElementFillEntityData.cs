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

/// <summary>UIElementFillEntityData, in Havana, Warsaw.</summary>
public interface IUIElementFillEntityData : IUIElementEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool DrawBackground { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DrawOutline { get; set; }
	/// <summary>In Havana.</summary>
	float DynamicWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> Style { get; set; }
	/// <summary>In Havana.</summary>
	bool UseDynamicWidth { get; set; }
}
