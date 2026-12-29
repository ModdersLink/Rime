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
	/// ClothEntityData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IClothEntityData :
		IComponentEntityData,
		IGameComponentEntityData
	{
		/// <summary>
		/// The type of ClothEntityData.Mesh, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMeshBaseAsset?: 'MeshBaseAsset' from Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// IMeshAsset?: 'MeshAsset' from Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		public union MeshUnion(IMeshBaseAsset?, IMeshAsset?);

		/// <remarks>
		/// GroundPlaneTransform: 'LinearTransform' in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Contact, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		ILinearTransform GroundPlaneTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mesh: 'MeshBaseAsset' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, 'MeshAsset' in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		MeshUnion Mesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClothWrapping: 'ClothWrappingAsset' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IClothWrappingAsset? ClothWrapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Cloth: 'ClothAsset' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IClothAsset? Cloth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SmoothBlendOutDistance: 'QualityScalableFloat' in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: Blittable in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Pamplona, Talladega, Tunguska, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Low: 50.0, Medium: 50.0, High: 50.0, Ultra: 50.0 } in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, { Low: 50.0, Medium: 50.0, High: 50.0, Ultra: 50.0, Cinematic: 50.0 } in Casablanca, Walrus.<br/>
		/// </remarks>
		IQualityScalableFloat SmoothBlendOutDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivationRadius: 'QualityScalableFloat' in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: Blittable in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Pamplona, Talladega, Tunguska, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Low: 250.0, Medium: 250.0, High: 250.0, Ultra: 250.0 } in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, { Low: 250.0, Medium: 250.0, High: 250.0, Ultra: 250.0, Cinematic: 250.0 } in Casablanca, Walrus.<br/>
		/// </remarks>
		IQualityScalableFloat ActivationRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionPreset: 'PhysicsShapePreset' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 720521220 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		PhysicsShapePreset CollisionPreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshNameHash: 'UInt32' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		uint MeshNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AerodynamicEffectScale: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float AerodynamicEffectScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalWindScale: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float ExternalWindScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalGroundPlaneTransform: 'Boolean' in Beyond, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, false in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool LocalGroundPlaneTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportsPenetrationResolution: 'Boolean' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		bool SupportsPenetrationResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasClothComputeGraph: 'Boolean' in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool HasClothComputeGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableGroundPlaneCollision: 'Boolean' in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool EnableGroundPlaneCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		new bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseForBoundingBoxCalculations: 'Boolean' in Beyond, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool UseForBoundingBoxCalculations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SolveOnRenderSide: 'Boolean' in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Contact, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, true in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool SolveOnRenderSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportsSecondaryPoseTeleport: 'Boolean' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, true in Excalibur, Madden25, Madden26.<br/>
		/// </remarks>
		bool SupportsSecondaryPoseTeleport
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindScale: 'Float32' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float WindScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorDistanceMultiplier: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 1.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float AnchorDistanceMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorFactorMultiplier: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 1.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float AnchorFactorMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationInterpolationTime: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 5.0 in Casablanca.<br/>
		/// </remarks>
		float SimulationInterpolationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterLightingEnable: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool CharacterLightingEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WrapOnGPU: 'Boolean' in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Genesis, Incom, PVZGW2, Walrus, Whiteshark, false in Pamplona, Tunguska.<br/>
		/// </remarks>
		bool WrapOnGPU
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visible: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool Visible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClothEntityResource: 'ResourceRef' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// </remarks>
		ResourceRef ClothEntityResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionLayer: 'RigidBodyCollisionLayer' in Contact, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 10 in Contact, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		RigidBodyCollisionLayer CollisionLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePenetrationScaleOverride: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool EnablePenetrationScaleOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WarpCloth: 'WarpClothBaseAsset' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IWarpClothBaseAsset? WarpCloth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegionTexture: 'TextureBaseAsset' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		ITextureBaseAsset? RegionTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WarpClothWrapping: 'WarpClothWrappingAsset' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IWarpClothWrappingAsset? WarpClothWrapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfc4fa096: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xfc4fa096
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd37b0433: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xd37b0433
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7a1b044e: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x7a1b044e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x391dd49c: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x391dd49c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasClothGpuCompute: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		bool HasClothGpuCompute
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasWarpClothGpuCompute: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool HasWarpClothGpuCompute
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasComputeGraph: 'Boolean' in Kingston, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: false in Kingston, Talladega.<br/>
		/// </remarks>
		bool HasComputeGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClothScaleAntGameState: 'AntRef' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { AssetRef: null } in Morrison.<br/>
		/// </remarks>
		IAntRef ClothScaleAntGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableClothRetargeting: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool EnableClothRetargeting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LodOffset: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		float LodOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LodWeight: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float LodWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
