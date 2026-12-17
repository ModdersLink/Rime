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

/// <summary>UIHavanaElementButtonEntityData, in Havana.</summary>
public interface IUIHavanaElementButtonEntityData : IUIElementButtonEntityData
{
	/// <summary>In Havana.</summary>
	UIInputAction ButtonCalloutAction { get; set; }
	/// <summary>In Havana.</summary>
	float ButtonCalloutCenterContrib { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor ButtonCalloutDisabledColor { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor ButtonCalloutEnabledColor { get; set; }
	/// <summary>In Havana.</summary>
	float ButtonCalloutScale { get; set; }
}
