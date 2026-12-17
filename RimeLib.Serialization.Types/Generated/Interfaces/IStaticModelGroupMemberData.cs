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

/// <summary>StaticModelGroupMemberData, in Havana, Venice, Warsaw.</summary>
public interface IStaticModelGroupMemberData : IEbxSerializable
{
	uint HealthStateEntityManagerId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<bool> InstanceCastReflection { get; set; }
	List<bool> InstanceCastSunShadow { get; set; }
	uint InstanceCount { get; set; }
	List<bool> InstanceEnabled { get; set; }
	/// <summary>In Havana.</summary>
	List<bool> InstanceExcludeFromBatching { get; set; }
	List<uint> InstanceObjectVariation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IList<RadiosityTypeOverride> InstanceRadiosityTypeOverride { get; set; }
	/// <summary>In Venice.</summary>
	List<float> InstanceScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<bool> InstanceTerrainShaderNodesEnable { get; set; }
	List<LinearTransform> InstanceTransforms { get; set; }
	CtrRef<IGamePhysicsEntityData> MemberType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMeshAsset> MeshAsset { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IEntityData> MeshEntityType { get; set; }
	uint NetworkIdCountPerInstance { get; set; }
	IndexRange NetworkIdRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint PartComponentCount { get; set; }
	uint PhysicsPartCountPerInstance { get; set; }
	IndexRange PhysicsPartRange { get; set; }
}
