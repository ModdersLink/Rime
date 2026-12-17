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

/// <summary>RagdollComponentData, in Havana, Venice, Warsaw.</summary>
public interface IRagdollComponentData : IComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowClientTriggerOnBlend { get; set; }
	IRagdollBinding Binding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IMaterialDecl> BoneMaterials { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IBuoyantPartsData> BuoyantParts { get; set; }
	string LeftLegBoneName { get; set; }
	CtrRef<IRagdollAsset> RagdollAsset { get; set; }
	string RightLegBoneName { get; set; }
	CtrRef<ISkeletonAsset> SkeletonAsset { get; set; }
	CtrRef<ISkeletonCollisionData> SkeletonCollisionData { get; set; }
}
