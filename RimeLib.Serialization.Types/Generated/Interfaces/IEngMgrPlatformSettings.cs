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

/// <summary>EngMgrPlatformSettings, in Havana.</summary>
public interface IEngMgrPlatformSettings : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	string EngMgrPersonaNameSpace { get; set; }
	/// <summary>In Havana.</summary>
	string EngMgrPlatformName { get; set; }
	/// <summary>In Havana.</summary>
	GamePlatform Platform { get; set; }
}
