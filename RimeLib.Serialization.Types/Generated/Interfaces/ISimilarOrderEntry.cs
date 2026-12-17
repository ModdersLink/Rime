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

/// <summary>SimilarOrderEntry, in Havana.</summary>
public interface ISimilarOrderEntry : IAudioGraphNodePortGroup
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Asset { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort AssetIn { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort New { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Out { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Value { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort ValueIn { get; set; }
}
