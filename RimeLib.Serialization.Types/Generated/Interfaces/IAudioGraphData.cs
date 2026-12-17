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

/// <summary>AudioGraphData, in Havana, Venice, Warsaw.</summary>
public interface IAudioGraphData : IDataContainer
{
	RefArray<IAudioGraphNodeData> Nodes { get; set; }
	RefArray<IAudioGraphAssetParameter> PublicAssetParameters { get; set; }
	RefArray<IAudioGraphEvent> PublicEvents { get; set; }
	RefArray<IAudioGraphParameter> PublicParameters { get; set; }
	ushort PublicValueCount { get; set; }
	ushort ValueCount { get; set; }
}
