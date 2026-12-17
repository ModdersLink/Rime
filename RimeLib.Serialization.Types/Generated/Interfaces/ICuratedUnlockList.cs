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

/// <summary>CuratedUnlockList, in Havana.</summary>
public interface ICuratedUnlockList : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	bool AutoWhitelistAttachments { get; set; }
	/// <summary>In Havana.</summary>
	List<uint> GameModeNames { get; set; }
	/// <summary>In Havana.</summary>
	int Index { get; set; }
	/// <summary>In Havana.</summary>
	string Name { get; set; }
	/// <summary>In Havana.</summary>
	List<GUID> UnlockGuids { get; set; }
	/// <summary>In Havana.</summary>
	bool Whitelist { get; set; }
}
