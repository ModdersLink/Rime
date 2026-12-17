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

/// <summary>EnlightenBuildRadiositySceneDesc, in Venice.</summary>
public interface IEnlightenBuildRadiositySceneDesc : IDataContainer
{
	/// <summary>In Venice.</summary>
	bool CacheEnable { get; set; }
	/// <summary>In Venice.</summary>
	float ClusterSize { get; set; }
	/// <summary>In Venice.</summary>
	bool DistributedBuild { get; set; }
	/// <summary>In Venice.</summary>
	List<IEnlightenInputInstance> Instances { get; set; }
	/// <summary>In Venice.</summary>
	uint IrBudget { get; set; }
	/// <summary>In Venice.</summary>
	List<IEnlightenLightProbeSet> LightProbeSets { get; set; }
	/// <summary>In Venice.</summary>
	uint SamplesPerCluster { get; set; }
	/// <summary>In Venice.</summary>
	bool SaveDebugData { get; set; }
	/// <summary>In Venice.</summary>
	List<Vec3> StaticLightProbes { get; set; }
	/// <summary>In Venice.</summary>
	float SystemInfluenceRadius { get; set; }
	/// <summary>In Venice.</summary>
	uint SystemSize { get; set; }
	/// <summary>In Venice.</summary>
	string Terrain { get; set; }
}
