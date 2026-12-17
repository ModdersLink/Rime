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

/// <summary>EnlightenDatabaseAsset, in Venice.</summary>
public interface IEnlightenDatabaseAsset : IAsset
{
	/// <summary>In Venice.</summary>
	uint DataVersion { get; set; }
	/// <summary>In Venice.</summary>
	uint DebugMeshDataVersion { get; set; }
	/// <summary>In Venice.</summary>
	List<IEnlightenLightProbeSet> LightProbeSets { get; set; }
	/// <summary>In Venice.</summary>
	uint OutputSizeX { get; set; }
	/// <summary>In Venice.</summary>
	uint OutputSizeY { get; set; }
	/// <summary>In Venice.</summary>
	List<IEnlightenDbSystem> Systems { get; set; }
}
