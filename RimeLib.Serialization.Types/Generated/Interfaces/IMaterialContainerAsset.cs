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

/// <summary>MaterialContainerAsset, in Venice.</summary>
public interface IMaterialContainerAsset : IAsset
{
	/// <summary>In Venice.</summary>
	List<string> MaterialNames { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IMaterialContainerPair> MaterialPairs { get; set; }
}
