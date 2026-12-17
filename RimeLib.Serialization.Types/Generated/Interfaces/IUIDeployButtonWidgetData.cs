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

/// <summary>UIDeployButtonWidgetData, in Havana, Warsaw.</summary>
public interface IUIDeployButtonWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	bool DoDeployCountdownRotateAnims { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IAmReady { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Ready { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Ready_TwoTeams { get; set; }
	/// <summary>In Warsaw.</summary>
	int Team1_Ready_Count { get; set; }
	/// <summary>In Warsaw.</summary>
	int Team1_Ready_Need { get; set; }
	/// <summary>In Warsaw.</summary>
	int Team2_Ready_Count { get; set; }
	/// <summary>In Warsaw.</summary>
	int Team2_Ready_Need { get; set; }
	/// <summary>In Warsaw.</summary>
	float Timer { get; set; }
}
