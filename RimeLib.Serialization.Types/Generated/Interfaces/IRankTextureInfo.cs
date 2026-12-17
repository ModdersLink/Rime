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

/// <summary>RankTextureInfo, in Havana.</summary>
public interface IRankTextureInfo : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	uint MinimumRank { get; set; }
	/// <summary>In Havana.</summary>
	string TextureName { get; set; }
}
