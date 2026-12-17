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

/// <summary>MapRotationConfig, in Havana, Venice, Warsaw.</summary>
public interface IMapRotationConfig : IEbxSerializable
{
	string DescSid { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Experience { get; set; }
	/// <summary>In Venice.</summary>
	string GameMode { get; set; }
	/// <summary>In Warsaw.</summary>
	string Key { get; set; }
	/// <summary>In Warsaw.</summary>
	List<IMapRotationEntry> MapRotation { get; set; }
	int MapRotationId { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string Mod { get; set; }
	string NameSid { get; set; }
	/// <summary>In Warsaw.</summary>
	IList<GamePlatform> Platforms { get; set; }
	/// <summary>In Venice.</summary>
	bool RandomizeStartingMap { get; set; }
}
