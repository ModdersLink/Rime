///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// RagdollComponentData, declared in Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IRagdollComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <summary>
		/// The type of RagdollComponentData.SkeletonAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISkeletonAsset?: 'SkeletonAsset' from Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union SkeletonAssetUnion(ISkeletonAsset?, IDataContainer?);

		/// <summary>
		/// The type of RagdollComponentData.RagdollAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRagdollAsset?: 'RagdollAsset' from Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union RagdollAssetUnion(IRagdollAsset?, IDataContainer?);

		/// <summary>
		/// The type of RagdollComponentData.SkeletonCollisionData, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISkeletonCollisionData?: 'SkeletonCollisionData' from Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union SkeletonCollisionDataUnion(ISkeletonCollisionData?, IDataContainer?);

		/// <remarks>
		/// Realm: 'Realm' in Contact, Genesis, Incom, PVZGW2, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, Incom, PVZGW2, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 2 in Contact, Genesis, Incom, PVZGW2, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkeletonAsset: 'SkeletonAsset' in Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		SkeletonAssetUnion SkeletonAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RagdollAsset: 'RagdollAsset' in Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		RagdollAssetUnion RagdollAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkeletonCollisionData: 'SkeletonCollisionData' in Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		SkeletonCollisionDataUnion SkeletonCollisionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding: 'RagdollBinding' in Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Incom, Walrus, none in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { RagdollOnBack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RagdollBlend: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RagdollBlendEarly: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RagdollForceBlendDisabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RagdollActiveTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RagdollFullyBlendedIn: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, { RagdollOnBack: { AssetId: -1 }, RagdollBlend: { AssetId: -1 } } in NFS12, { RagdollOnBack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RagdollBlend: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RagdollBlendEarly: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RagdollDisableBlendOnCollision: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RagdollEnableGroundDetection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RagdollActiveTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RagdollFullyBlendedIn: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW2, { RagdollOnBack: { AssetId: -1 }, RagdollBlend: { AssetId: -1 }, RagdollForceBlendDisabled: { AssetId: -1 }, RagdollActiveTime: { AssetId: -1 }, RagdollFullyBlendedIn: { AssetId: -1 } } in Venice.<br/>
		/// </remarks>
		IRagdollBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftLegBoneName: 'CString' in Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: "" in Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string LeftLegBoneName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightLegBoneName: 'CString' in Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: "" in Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string RightLegBoneName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneMaterials: 'MaterialDecl[]' in Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IMaterialDecl> BoneMaterials
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BuoyantParts: 'BuoyantPartsData[]' in Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IBuoyantPartsData> BuoyantParts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RagdollModel: 'ObjectBlueprint' in Contact, Genesis, Incom, PVZGW2, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Contact, Genesis, Incom, PVZGW2, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IObjectBlueprint? RagdollModel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseServerRagdoll: 'Boolean' in Contact, Genesis, Incom, PVZGW2, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, Incom, PVZGW2, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Contact, Genesis, Incom, PVZGW2, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool UseServerRagdoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowClientTriggerOnBlend: 'Boolean' in Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool AllowClientTriggerOnBlend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RagdollImpactCoolDownArms: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float RagdollImpactCoolDownArms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RagdollImpactCoolDownHead: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float RagdollImpactCoolDownHead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RagdollImpactCoolDownLegs: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float RagdollImpactCoolDownLegs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RagdollImpactCoolDownTorso: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float RagdollImpactCoolDownTorso
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtraLegBoneNames: 'CString[]' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IList<string> ExtraLegBoneNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BonesIgnoredOnCollision: 'RagdollBoneEntry[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<IRagdollBoneEntry> BonesIgnoredOnCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionPhysicsBodyIndex: 'UInt32' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 0 in PVZGW2.<br/>
		/// </remarks>
		uint PositionPhysicsBodyIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceSetAnimTrajectory: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		bool ForceSetAnimTrajectory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceSettleOnWorldCollision: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		bool ForceSettleOnWorldCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLinearAnimationSpeed: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 100.0 in Tunguska.<br/>
		/// </remarks>
		float MaxLinearAnimationSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAngularAnimationSpeed: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 20.0 in Tunguska.<br/>
		/// </remarks>
		float MaxAngularAnimationSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
