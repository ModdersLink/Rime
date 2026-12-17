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

/// <summary>AntRef, in Havana, Venice, Warsaw.</summary>
public interface IAntRef : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	GUID AssetGuid { get; set; }
	/// <summary>In Venice.</summary>
	int AssetId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ProjectId { get; set; }
}
