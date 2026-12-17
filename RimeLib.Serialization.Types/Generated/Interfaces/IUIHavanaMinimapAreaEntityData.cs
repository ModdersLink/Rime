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

/// <summary>UIHavanaMinimapAreaEntityData, in Havana.</summary>
public interface IUIHavanaMinimapAreaEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	IUIElementColor AreaColor { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> AreaColorClass { get; set; }
	/// <summary>In Havana.</summary>
	float BlinkDuration { get; set; }
	/// <summary>In Havana.</summary>
	bool BlinkOnShow { get; set; }
	/// <summary>In Havana.</summary>
	float BlinkPeriod { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	bool HideIconWhenAreaInView { get; set; }
	/// <summary>In Havana.</summary>
	string IconName { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 IconOffset { get; set; }
	/// <summary>In Havana.</summary>
	UIIconState IconState { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor LineColor { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LineColorClass { get; set; }
	/// <summary>In Havana.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana.</summary>
	TeamId ShowForTeam { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowOnInit { get; set; }
}
