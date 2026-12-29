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
	/// Fluid3DDynamicState, declared in Beyond, Madden25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Madden25, Morrison.<br/>
	/// </remarks>
	public interface IFluid3DDynamicState
	{
		/// <remarks>
		/// SolveParams: 'FluidSolveParameters' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable in Beyond, Madden25, Morrison.<br/>
		/// Default: { BulkVelocity: { x: 0.0, y: 0.0, z: 0.0 }, BoundaryMode: 0, WindWeighting: 1.0, SecondOrderAccuracy: 1.0, AirDensity: 1.0, SolveIterationCount: 8, Vorticity: 0.0, TemperatureDecayRate: 0.0, AmbientSootDensity: 0.0, Gravity: -9.81, DensityBoundaryDecayDistance: 0.0, CollisionImpulseScale: 1.0, DeltaTime: 0.0167, AmbientTemperature: 298.0, SootDensity: 0.85, PhysicsQueryPreset: -99102550, DensityBoundaryDecayMax: 1.0, DensityBoundaryDecayConstant: 5.0, StepsPerFrame: 1, DensityDecayRate: 0.0, Enabled: true, EnabledDynamicPhysicsCollision: true } in Beyond, { BulkVelocity: { x: 0.0, y: 0.0, z: 0.0 }, SolveIterationCount: 8, DensityBoundaryDecayDistance: 0.0, SignedDistanceFieldInteractionFlags: 0, BoundaryMode: 0, SootDensity: 0.85, SecondOrderAccuracy: 1.0, AmbientTemperature: 298.0, TemperatureDecayRate: 0.0, PhysicsQueryPreset: -99102550, Vorticity: 0.0, DensityBoundaryDecayConstant: 5.0, DeltaTime: 0.0167, Gravity: -9.81, AmbientSootDensity: 0.0, StepsPerFrame: 1, CollisionImpulseScale: 1.0, DensityBoundaryDecayMax: 1.0, WindWeighting: 1.0, AirDensity: 1.0, DensityDecayRate: 0.0, Enabled: true, EnabledDynamicPhysicsCollision: true } in Madden25, { BulkVelocity: { x: 0.0, y: 0.0, z: 0.0 }, CollisionImpulseScale: 1.0, Vorticity: 0.0, AmbientSootDensity: 0.0, SootDensity: 0.85, StepsPerFrame: 1, DensityDecayRate: 0.0, DensityBoundaryDecayDistance: 0.0, AirDensity: 1.0, WindWeighting: 1.0, PhysicsQueryPreset: -99102550, DensityBoundaryDecayMax: 1.0, BoundaryMode: 0, SolveIterationCount: 8, DensityBoundaryDecayConstant: 5.0, AmbientTemperature: 298.0, Gravity: -9.81, DeltaTime: 0.0167, TemperatureDecayRate: 0.0, SecondOrderAccuracy: 1.0, Enabled: true, EnabledDynamicPhysicsCollision: true } in Morrison.<br/>
		/// </remarks>
		IFluidSolveParameters SolveParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'LinearTransform' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderingParams: 'FluidRenderingParameters' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable in Beyond, Madden25, Morrison.<br/>
		/// Default: { Color: { x: 1.0, y: 1.0, z: 1.0 }, ScatteringPhase: 0.1, RayLength: 500.0, AmbientLightScaling: 0.1, AbsorptionCoefficient: 2.0, NumRaySamples: 50, NumSunRaySamples: 4, ScatteringCoefficient: 3.0, UseBuiltInRenderer: false } in Beyond, Madden25, { Color: { x: 1.0, y: 1.0, z: 1.0 }, ScatteringPhase: 0.1, AmbientLightScaling: 0.1, AbsorptionCoefficient: 2.0, NumRaySamples: 50, RayLength: 500.0, NumSunRaySamples: 4, ScatteringCoefficient: 3.0, UseBuiltInRenderer: false } in Morrison.<br/>
		/// </remarks>
		IFluidRenderingParameters RenderingParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FluidEntityVelocity: 'Vec3' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		IVec3 FluidEntityVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FluidInitializers: 'FluidInitializerData[]' in Beyond, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		IList<IFluidInitializerData?> FluidInitializers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FluidSources: 'FluidSourceData[]' in Beyond, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		IList<IFluidSourceData?> FluidSources
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalRefinementParams: 'FluidLocalRefinementDynamicParameters[]' in Beyond, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		IList<IFluidLocalRefinementDynamicParameters> LocalRefinementParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FluidColliders: 'FluidColliderData[]' in Beyond, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		IList<IFluidColliderData?> FluidColliders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SolveParams3D: 'Fluid3DSolveParameters' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable in Beyond, Madden25, Morrison.<br/>
		/// Default: { MaxHaloBlendWidth: 6, RefinementDetailsControl: 0, TurbulentVelocityAmount: 0.0, TurbulentVelocityCutoff: 0.0, EnabledDepthBufferCollision: false } in Beyond, Madden25, { RefinementDetailsControl: 0, TurbulentVelocityCutoff: 0.0, MaxHaloBlendWidth: 6, TurbulentVelocityAmount: 0.0, EnabledDepthBufferCollision: false } in Morrison.<br/>
		/// </remarks>
		IFluid3DSolveParameters SolveParams3D
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReinitializeEventCounter: 'UInt32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		uint ReinitializeEventCounter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt16' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		ushort FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsColliders: 'FluidDynamicPhysicsResults' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// Default: { Hulls: null, Spheres: null, Capsules: null, Boxes: null } in Madden25.<br/>
		/// </remarks>
		IFluidDynamicPhysicsResults PhysicsColliders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
