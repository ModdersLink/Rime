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

/// <summary>BattlelogConfigData, in Havana, Warsaw.</summary>
public interface IBattlelogConfigData : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	IOnlineEnvironmentConsoleUrl BattlelogClientApiUrl { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IOnlineEnvironmentConsoleUrl BattlelogReportUrl { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IOnlineEnvironmentConsoleUrl BattlelogServerApiUrl { get; set; }
}
