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

/// <summary>UIScannerNameplatesWidgetData, in Havana.</summary>
public interface IUIScannerNameplatesWidgetData : IUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	float CalloutHeight { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 CalloutOffset { get; set; }
	/// <summary>In Havana.</summary>
	string CalloutTextureId { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor CalloutTopColor { get; set; }
	/// <summary>In Havana.</summary>
	float CalloutTopOffset { get; set; }
	/// <summary>In Havana.</summary>
	float CalloutWidth { get; set; }
	/// <summary>In Havana.</summary>
	float MaxDistance { get; set; }
	/// <summary>In Havana.</summary>
	float MaxDistanceAlpha { get; set; }
	/// <summary>In Havana.</summary>
	float MinDistance { get; set; }
	/// <summary>In Havana.</summary>
	float MinDistanceAlpha { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> NameplateNoBountyTemplate { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> NameplateTemplate { get; set; }
}
