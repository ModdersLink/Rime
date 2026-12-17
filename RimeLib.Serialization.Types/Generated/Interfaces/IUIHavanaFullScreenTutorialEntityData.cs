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

/// <summary>UIHavanaFullScreenTutorialEntityData, in Havana.</summary>
public interface IUIHavanaFullScreenTutorialEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	bool CheckNPXEnabled { get; set; }
	/// <summary>In Havana.</summary>
	IUITooltipLine ContinueButtonOverride { get; set; }
	/// <summary>In Havana.</summary>
	float ContinueButtonOverrideHoldDownTime { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> EmbeddedWidgetTemplate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	string ImageName { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> NPXLines { get; set; }
	/// <summary>In Havana.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana.</summary>
	bool RunOnce { get; set; }
	/// <summary>In Havana.</summary>
	string SaveID { get; set; }
	/// <summary>In Havana.</summary>
	bool SaveWhenClosed { get; set; }
	/// <summary>In Havana.</summary>
	string Title { get; set; }
	/// <summary>In Havana.</summary>
	FullScreenTutorialType TutorialType { get; set; }
}
