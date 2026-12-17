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

/// <summary>EngMgrSettings, in Havana.</summary>
public interface IEngMgrSettings : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	IOnlineEnvironmentUrl EngMgrApiBaseUrls { get; set; }
	/// <summary>In Havana.</summary>
	uint EngMgrClickEventPostInterval { get; set; }
	/// <summary>In Havana.</summary>
	string EngMgrDstIdConsoleNewsCommerce { get; set; }
	/// <summary>In Havana.</summary>
	string EngMgrDstIdConsoleNewsEmergencyTicker { get; set; }
	/// <summary>In Havana.</summary>
	string EngMgrDstIdConsoleNewsTopStory { get; set; }
	/// <summary>In Havana.</summary>
	string EngMgrDstIdConsoleNewsTopStoryExpanded { get; set; }
	/// <summary>In Havana.</summary>
	string EngMgrDstIdConsoleNewsXpEvents { get; set; }
	/// <summary>In Havana.</summary>
	string EngMgrGameClientId { get; set; }
	/// <summary>In Havana.</summary>
	uint EngMgrImpressionEventPostInterval { get; set; }
	/// <summary>In Havana.</summary>
	List<IEngMgrPlatformSettings> PlatformSettings { get; set; }
}
