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

/// <summary>DebrisSystemAsset, in Venice, Warsaw.</summary>
public interface IDebrisSystemAsset : IAsset
{
	/// <summary>In Venice, Warsaw.</summary>
	int HavokMeshCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<IDebrisHavokInfo> HavokMeshes { get; set; }
}
