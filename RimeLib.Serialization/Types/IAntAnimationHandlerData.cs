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
	/// AntAnimationHandlerData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IAntAnimationHandlerData
	{
		/// <summary>
		/// The type of AntAnimationHandlerData.AntPackageData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// IList&lt;IAntPackageAsset?&gt;: 'AntPackageAsset[]' from NFS12, Venice.<br/>
		/// </remarks>
		public union AntPackageDataUnion(IList<IDataContainer?>, IList<IAntPackageAsset?>);

		/// <remarks>
		/// Animatable: 'AntAnimatableData' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { SubSkeletons: null, MasterSkeleton: null, Actor: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RightHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, SceneOpMatrix: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CollisionWorld: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, LeftHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Beyond, Excalibur, { Actor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SceneOpMatrix: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CollisionWorld: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MasterSkeletonAsset: null } in Casablanca, Contact, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, { _field_0x32813459: { AssetRef: null }, Skeleton: null, _field_0x547a8374: { AssetRef: null }, SceneOpMatrix: { AssetRef: null }, Actor: { AssetRef: null }, _field_0x671d7f9a: { AssetRef: null }, SubSkeletons: null } in Dingo, { CollisionWorld: { AssetRef: null }, RightHandEffectorDisableOverride: { AssetRef: null }, LeftHandEffectorDisableOverride: { AssetRef: null }, Actor: { AssetRef: null }, Skeleton: null, SceneOpMatrix: { AssetRef: null }, SubSkeletons: null } in Dingo_1.0.32.5, { SubSkeletons: null, Actor: { AssetRef: null }, Skeleton: null, RightHandEffectorDisableOverride: { AssetRef: null }, SceneOpMatrix: { AssetRef: null }, CollisionWorld: { AssetRef: null }, LeftHandEffectorDisableOverride: { AssetRef: null } } in FC25, FC26, Madden25, Madden26, { Actor: { AssetRef: null }, SubSkeletons: null, CollisionWorld: { AssetRef: null }, Skeleton: null, LeftHandEffectorDisableOverride: { AssetRef: null }, SceneOpMatrix: { AssetRef: null }, RightHandEffectorDisableOverride: { AssetRef: null } } in Glacier, { Actor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SceneOpMatrix: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ProceduralAwareness: null, RightHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MasterSkeletonAsset: null } in Havana, Jupiter, PVZGW1, Warsaw, { MasterSkeletonAsset: null, Actor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SceneOpMatrix: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CollisionWorld: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus, { MasterSkeletonAsset: null, LeftHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CollisionWorld: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Actor: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, SceneOpMatrix: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RightHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Kingston, Talladega, { MasterSkeleton: null, CollisionWorld: { AssetRef: null }, LeftHandEffectorDisableOverride: { AssetRef: null }, SubSkeletons: null, SceneOpMatrix: { AssetRef: null }, RightHandEffectorDisableOverride: { AssetRef: null }, Actor: { AssetRef: null }, ForceTrajectoryYawRotationOnly: false } in Morrison, { Actor: { AssetId: -1 }, ProceduralAwareness: null, RightHandEffectorDisableOverride: { AssetId: -1 }, LeftHandEffectorDisableOverride: { AssetId: -1 }, MasterSkeletonAsset: null } in NFS12, Venice, { MasterSkeletonAsset: null, Actor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SceneOpMatrix: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CollisionWorld: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW3, { MasterSkeletonAsset: null, RightHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SceneOpMatrix: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CollisionWorld: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Actor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Roboto.<br/>
		/// </remarks>
		IAntAnimatableData Animatable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JointOutputFieldHashes: 'Int32[]' in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<int> JointOutputFieldHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JointEnabledFieldHashes: 'Int32[]' in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<int> JointEnabledFieldHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LodBinding: 'LodBinding' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Casablanca, Contact, Excalibur, Incom, Kingston, Talladega, Walrus, none in DAI, Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Havana, Jupiter, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DisableControllerUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, PixelSize: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DisablePoseUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, HadVisualUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Beyond, Excalibur, Kingston, Talladega, { DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HadVisualUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WasUnCulledThisFrame: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, { ShouldBeCulled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PixelSize: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimatableCount: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableControllerUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisablePoseUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HadVisualUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact, { DisableControllerUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisablePoseUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in DAI, Genesis, Jupiter, PVZGW1, PVZGW2, Warsaw, { PixelSize: { AssetRef: null }, _field_0xb87fe3cb: { AssetRef: null }, _field_0xd38a49e7: { AssetRef: null }, _field_0xc38980ff: { AssetRef: null }, _field_0xf80c4bc8: { AssetRef: null }, _field_0x61202345: { AssetRef: null }, ResetController: { AssetRef: null } } in Dingo, { DistanceFromCamera: { AssetRef: null }, PixelSize: { AssetRef: null }, HadVisualUpdate: { AssetRef: null }, DisableControllerUpdate: { AssetRef: null }, AnimatableInstanceId: { AssetRef: null }, DisablePoseUpdate: { AssetRef: null }, ResetController: { AssetRef: null } } in Dingo_1.0.32.5, { ResetController: { AssetRef: null }, DisableControllerUpdate: { AssetRef: null }, AnimatableInstanceId: { AssetRef: null }, PixelSize: { AssetRef: null }, DisablePoseUpdate: { AssetRef: null }, DistanceFromCamera: { AssetRef: null }, HadVisualUpdate: { AssetRef: null } } in FC25, FC26, Madden25, Madden26, { DisableControllerUpdate: { AssetRef: null }, ResetController: { AssetRef: null }, DistanceFromCamera: { AssetRef: null }, AnimatableInstanceId: { AssetRef: null }, HadVisualUpdate: { AssetRef: null }, DisablePoseUpdate: { AssetRef: null }, PixelSize: { AssetRef: null } } in Glacier, { DisableControllerUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisablePoseUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableInterpolation_Bool: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, { DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PixelSize: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HadVisualUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus, { AnimatableInstanceId: { AssetRef: null }, DistanceFromCamera: { AssetRef: null }, Server: { AssetRef: null }, ResetController: { AssetRef: null }, WasJustUnculled: { AssetRef: null }, DisablePoseUpdate: { AssetRef: null }, HadVisualUpdate: { AssetRef: null }, DisableControllerUpdate: { AssetRef: null } } in Morrison, { DisableControllerUpdate: { AssetId: -1 }, DisablePoseUpdate: { AssetId: -1 }, DistanceFromCamera: { AssetId: -1 } } in NFS12, Venice, { DisablePoseUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableControllerUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HadVisualUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PixelSize: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW3, { DisableControllerUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisablePoseUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HadVisualUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExternallyCalculatedDistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona, { DisablePoseUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PixelSize: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HadVisualUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableControllerUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Roboto, { DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HadVisualUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Tunguska, { DisableControllerUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisablePoseUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExternallyCalculatedDistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Whiteshark.<br/>
		/// </remarks>
		ILodBinding LodBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootController: 'AntRef' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, MOHW, Madden25, Madden26, Morrison, NFS12, Venice, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Kingston, Talladega, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef RootController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationControlBinding: 'AnimationControlBinding' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Casablanca, Contact, Excalibur, Incom, Kingston, Talladega, Walrus, none in DAI, Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Madden25, Madden26, Morrison, PVZGW2, Pamplona, Tunguska, Whiteshark, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { AnimationVelocityToPhysics: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Beyond, Excalibur, Kingston, Talladega, { AnimationVelocityToPhysics: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, DAI, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark, { AnimationVelocityToPhysics: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimationControlled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact, { AnimationVelocityToPhysics: { AssetRef: null } } in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IAnimationControlBinding AnimationControlBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LodDistanceScale: 'Float32' in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float LodDistanceScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReportBackFromAnt: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ReportBackFromAnt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsProp: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool IsProp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceClientAuthoritative: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool ForceClientAuthoritative
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableCrossRealmCopy: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool EnableCrossRealmCopy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReducedInterpolationDistance: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float ReducedInterpolationDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrajectoryInterpolationDistance: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float TrajectoryInterpolationDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableReducedInterpolationDistance: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: true in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool EnableReducedInterpolationDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableMasterSlaveCopy: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool EnableMasterSlaveCopy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceServerAsSlave: 'Boolean' in Casablanca, Incom, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Incom, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool ForceServerAsSlave
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSceneOpForReset: 'Boolean' in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool UseSceneOpForReset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllerComplexity: 'AntControllerComplexity' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: 0 in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		AntControllerComplexity ControllerComplexity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JointFieldHashes: 'JointFieldHashes[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IJointFieldHashes> JointFieldHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe58aebb2: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0xe58aebb2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x563a5d1b: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0x563a5d1b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbe0d9178: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0xbe0d9178
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CinematicBinding: 'CinematicBinding' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		ICinematicBinding CinematicBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntPackageData: 'DataContainer[]' in MOHW, 'AntPackageAsset[]' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		AntPackageDataUnion AntPackageData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BonesToMirror: 'GameplayBone[]' in MOHW, NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		IList<IGameplayBone> BonesToMirror
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CulledPoseRootController: 'AntRef' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { AssetRef: null } in Morrison.<br/>
		/// </remarks>
		IAntRef CulledPoseRootController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullingSettings: 'AntAnimationCullingSettings' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { ScreenSizeCulling: 0.005, MinimumWorldCullingDistance: 0.0, OffCameraCullingTolerance: 2.0 } in Morrison.<br/>
		/// </remarks>
		IAntAnimationCullingSettings CullingSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
