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

/// <summary>DebrisSystemSettings, in Venice, Warsaw.</summary>
public interface IDebrisSystemSettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	uint DebrisPoolSize { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DrawStats { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnableJobs { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MeshBatchCountLimit { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MeshCullingDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshDrawBoundingBoxes { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MeshDrawCountLimit { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshDrawCullStats { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshDrawTransforms { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshHavokRenderingEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool MeshRenderingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshShadowEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MeshStreamingPriorityMultiplier { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshViewCullingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TimeScale { get; set; }
}
