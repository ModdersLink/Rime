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

/// <summary>RagdollAsset, in Havana, Venice, Warsaw.</summary>
public interface IRagdollAsset : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	ResourceRef Resource { get; set; }
	bool UseServerRagdoll { get; set; }
}
