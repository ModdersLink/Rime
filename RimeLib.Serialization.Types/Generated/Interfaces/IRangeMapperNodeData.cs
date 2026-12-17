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

/// <summary>RangeMapperNodeData, in Havana, Warsaw.</summary>
public interface IRangeMapperNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana, Warsaw.</summary>
	float DefaultOutputValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DefaultOutputValueEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Out { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IRangeMapperEntry> Ranges { get; set; }
}
