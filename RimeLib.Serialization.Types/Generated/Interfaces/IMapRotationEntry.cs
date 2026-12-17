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

/// <summary>MapRotationEntry, in Havana, Warsaw.</summary>
public interface IMapRotationEntry : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string FullGameModeName { get; set; }
	/// <summary>In Warsaw.</summary>
	string FullMapName { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> GameMode { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Map { get; set; }
	/// <summary>In Warsaw.</summary>
	string MapName { get; set; }
	/// <summary>In Warsaw.</summary>
	string ShortGameModeName { get; set; }
}
