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

/// <summary>StaticModelNetworkInfo, in Havana, Venice, Warsaw.</summary>
public interface IStaticModelNetworkInfo : IEbxSerializable
{
	uint ChildNetworkIdCount { get; set; }
	List<IChildStaticModelNetworkInfo> ChildNetworkInfos { get; set; }
	uint NetworkIdCount { get; set; }
	List<IndexRange> PartNetworkIdRanges { get; set; }
}
