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

/// <summary>UIWeaponSelectorSlotDisplayData, in Havana, Warsaw.</summary>
public interface IUIWeaponSelectorSlotDisplayData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> SlotTemplatePrimary { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> SlotTemplateSecondary { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string WeaponSelectorGridWidgetCAI { get; set; }
}
