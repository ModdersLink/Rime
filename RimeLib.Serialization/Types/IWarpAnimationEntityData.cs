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
	/// WarpAnimationEntityData, declared in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWarpAnimationEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 2 in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConnectTransform: 'LinearTransform' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ILinearTransform ConnectTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WarpBinding: 'WarpAnimationBinding' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Incom, Talladega, Walrus, none in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { ConnectJointGroup: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ConnectJointWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableAlign: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableCulling: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TranslationYWarpTolerance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AttachToAnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, JoinAttachment: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, { ConnectJointGroup: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ConnectJointWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableAlign: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableCulling: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TranslationYWarpTolerance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus, { ConnectJointGroup: { AssetId: -1 }, ConnectJointWeight: { AssetId: -1 }, DisableCulling: { AssetId: -1 } } in NFS12, { ConnectJointWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ConnectJointGroup: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableAlign: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TranslationYWarpTolerance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableCulling: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AttachToAnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, JoinAttachment: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW3, { ConnectJointWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableCulling: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TranslationYWarpTolerance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, JoinAttachment: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableAlign: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AttachToAnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ConnectJointGroup: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Roboto, { TranslationYWarpTolerance: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DisableCulling: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ConnectJointGroup: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ConnectJointWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EnableAlign: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Talladega, { ConnectJointGroup: { AssetId: -1 }, ConnectJointWeight: { AssetId: -1 }, EnableAlign: { AssetId: -1 }, DisableCulling: { AssetId: -1 }, TranslationYWarpTolerance: { AssetId: -1 } } in Venice.<br/>
		/// </remarks>
		IWarpAnimationBinding WarpBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationEntitySpacePriority: 'Int32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 2 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int AnimationEntitySpacePriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneToAlign: 'GameplayBones' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: 2 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark, 5 in NFS12, Venice, -1773624643 in Talladega.<br/>
		/// </remarks>
		GameplayBones BoneToAlign
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequireAnimationWeight: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool RequireAnimationWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAnimationTransform: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ForceAnimationTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalConnectTransform: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ExternalConnectTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
