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

/// <summary>MusicInterfaceAsset, in Havana, Warsaw.</summary>
public interface IMusicInterfaceAsset : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IMusicEventData> Events { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IMusicParameterData> Parameters { get; set; }
}
