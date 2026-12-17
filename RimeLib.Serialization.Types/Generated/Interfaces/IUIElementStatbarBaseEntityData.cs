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

/// <summary>UIElementStatbarBaseEntityData, in Havana, Warsaw.</summary>
public interface IUIElementStatbarBaseEntityData : IUIElementEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	int CurrentValueData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int FracDataValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FracDataValueMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string FracProperty { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MaxValueData { get; set; }
}
