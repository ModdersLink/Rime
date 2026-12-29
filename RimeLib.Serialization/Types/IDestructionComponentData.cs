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
	/// DestructionComponentData, declared in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IDestructionComponentData :
		IComponentData
	{
		/// <remarks>
		/// DefaultMaterial: 'DestructionMaterial' in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega.<br/>
		/// Default: { Name: "Default", Stiffness: 1.0, Density: 1000.0, ShearLimit: 20000.0, Priority: 0, CompressionLimit: 20000.0, TensionLimit: 20000.0, BendingLimit: 20000.0 } in Beyond, Excalibur, Kingston, { Name: "Default", Stiffness: 1.0, TensionLimit: 20000.0, Density: 1000.0, Priority: 0, ShearLimit: 20000.0, CompressionLimit: 20000.0, BendingLimit: 20000.0 } in Morrison.<br/>
		/// </remarks>
		IDestructionMaterial DefaultMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EdgeModelInfo: 'EdgeModelInfo' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: { EdgeModelsData: null, PhysicsData: null } in Beyond, Excalibur, FC26, Kingston, Madden26, { EdgeModelToPhysicsAsset: null, EdgeModelToScaleFactor: null, EdgeModelsData: null, UniquePhysicsAssets: null, _field_0x054b9d66: 0 } in Dingo, { UniquePhysicsAssets: null, EdgeModelToScaleFactor: null, EdgeModelsData: null, EdgeModelToPhysicsAsset: null, _field_0x0c811cb9: 0 } in Dingo_1.0.32.5, { EdgeModelToScaleFactor: null, UniquePhysicsAssets: null, EdgeModelsData: null, EdgeModelToPhysicsAsset: null } in Glacier, { EdgeModelsData: null, RigidBodies: null } in Incom, Walrus, { PhysicsData: null, EdgeModelsData: null } in Morrison, { EdgeModelsData: null, RigidBodies: null, PhysicsData: null } in PVZGW3, { PhysicsData: null, RigidBodies: null, EdgeModelsData: null } in Roboto.<br/>
		/// </remarks>
		IEdgeModelInfo EdgeModelInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestructibleParts: 'DestructiblePartData[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IDestructiblePartData?> DestructibleParts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NodePartData: 'PartData[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IPartData?> NodePartData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IndestrutiblePartInertia: 'DynamicBodyUpdateInfo[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IDynamicBodyUpdateInfo> IndestrutiblePartInertia
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Asset: 'DestructionAsset' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IDestructionAsset? Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportConstraints: 'SupportConstraint[]' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<ISupportConstraint?> SupportConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FragileParts: 'FragilePartInfo[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IFragilePartInfo?> FragileParts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InertiaComputeInfos: 'InertiaComputeInfo[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IInertiaComputeInfo> InertiaComputeInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 2 in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Incom, Kingston, Madden26, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PredictionMode: 'DestructionPredictionMode' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden26, 2 in Morrison.<br/>
		/// </remarks>
		DestructionPredictionMode PredictionMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Breakoff: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden26, Morrison.<br/>
		/// </remarks>
		bool Breakoff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionForces: 'Boolean' in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		bool CollisionForces
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StructuralIntegrity: 'Boolean' in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		bool StructuralIntegrity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NetworkableEnabled: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Incom, Kingston, Madden26, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		bool NetworkableEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthTransitionSets: 'HealthTransitionSet[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IHealthTransitionSet?> HealthTransitionSets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MacroSimProperties: 'MacroSimProperties' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { MassBias: 0.5, _field_0x5f39579f: 0.0, _field_0x95b6d9d0: 0.0, MaxAngularImpulse: 0.1, MaxImpulse: 0.1, Stiffness: 0.0, CollisionCullingMode: 0, EnablePlasticity: false } in Dingo, { Stiffness: 0.0, MaxLinearDeformation: 0.0, MaxAngularDeformation: 0.0, MaxImpulse: 0.1, CollisionCullingMode: 0, MaxAngularImpulse: 0.1, MassBias: 0.5, EnablePlasticity: false } in Dingo_1.0.32.5, { MassBias: 0.5, MaxImpulse: 0.1, Stiffness: 0.0, MaxLinearDeformation: 0.0, CollisionCullingMode: 0, MaxAngularImpulse: 0.1, MaxAngularDeformation: 0.0, EnablePlasticity: false } in FC26, Madden26, { MassBias: 0.5, MaxImpulse: 0.1, MaxAngularDeformation: 0.0, CollisionCullingMode: 0, Stiffness: 0.0, MaxAngularImpulse: 0.1, MaxLinearDeformation: 0.0, EnablePlasticity: false } in Glacier.<br/>
		/// </remarks>
		IMacroSimProperties MacroSimProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportConnectivityParams: 'SupportConnectivityParams' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { SupportConnectivityFixedNodeSupport: 10.0, SupportConnectivityAreaThreshold: 0.3, SupportConnectivityMinimumUpness: 0.0, Realm: 2 } in Dingo, { SupportConnectivityFixedNodeSupport: 10.0, SupportConnectivityMinimumUpness: 0.0, SupportConnectivityAreaThreshold: 0.3, Realm: 2 } in Dingo_1.0.32.5, { Realm: 2, SupportConnectivityAreaThreshold: 0.3, SupportConnectivityFixedNodeSupport: 10.0, SupportConnectivityMinimumUpness: 0.0 } in FC26, Madden26, { SupportConnectivityMinimumUpness: 0.0, Realm: 2, SupportConnectivityAreaThreshold: 0.3, SupportConnectivityFixedNodeSupport: 10.0 } in Glacier.<br/>
		/// </remarks>
		ISupportConnectivityParams SupportConnectivityParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdfa3c1e8: 'Guid' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Dingo.<br/>
		/// </remarks>
		Guid _field_0xdfa3c1e8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StructuralIntegrityMode: 'StructuralIntegrityMode' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		StructuralIntegrityMode StructuralIntegrityMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb210db10: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0xb210db10
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x85f34118: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x85f34118
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd5b16ec8: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xd5b16ec8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xca254a42: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0xca254a42
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConstrainedBodiesParams: 'ConstrainedBodiesParams' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IConstrainedBodiesParams ConstrainedBodiesParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableMacroSimulation: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		bool EnableMacroSimulation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableInertiaRebuild: 'Boolean' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		bool EnableInertiaRebuild
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthTransitionParts: 'HealthTransitionPartData[]' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: none in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		IList<IHealthTransitionPartData?> HealthTransitionParts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableBreakOff: 'Boolean' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: false in PVZGW3, Roboto.<br/>
		/// </remarks>
		bool EnableBreakOff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
