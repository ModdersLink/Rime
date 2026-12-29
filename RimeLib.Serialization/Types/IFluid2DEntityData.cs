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
	/// Fluid2DEntityData, declared in Beyond, Madden25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Madden25, Morrison.<br/>
	/// </remarks>
	public interface IFluid2DEntityData :
		ISpatialEntityData
	{
		/// <remarks>
		/// BulkVelocity: 'Vec3' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		IVec3 BulkVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialTemperatureField: 'TextureAsset' in Beyond, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		ITextureAsset? InitialTemperatureField
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialDensityField: 'TextureAsset' in Beyond, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		ITextureAsset? InitialDensityField
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemperatureDecayRate: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0.0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float TemperatureDecayRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DensityBoundaryDecayDistance: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0.0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float DensityBoundaryDecayDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmbientSootDensity: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0.0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float AmbientSootDensity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DensityDecayRate: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0.0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float DensityDecayRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DensityBoundaryDecayConstant: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 5.0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float DensityBoundaryDecayConstant
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProximityDistance: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 1.0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float ProximityDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindVectorFieldMask: 'UInt32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 1 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		uint WindVectorFieldMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AirDensity: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 1.0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float AirDensity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StepsPerFrame: 'UInt32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 1 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		uint StepsPerFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoundaryMode: 'FluidBoundaryMode' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		FluidBoundaryMode BoundaryMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationTextureResolutionX: 'UInt32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 64 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		uint SimulationTextureResolutionX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondOrderAccuracy: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 1.0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float SecondOrderAccuracy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeltaTime: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0.0167 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float DeltaTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmbientTemperature: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 298.0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float AmbientTemperature
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SootDensity: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0.85 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float SootDensity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsQueryPreset: 'PhysicsQueryPreset' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: -99102550 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		PhysicsQueryPreset PhysicsQueryPreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vorticity: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0.0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float Vorticity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionImpulseScale: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 1.0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float CollisionImpulseScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DensityBoundaryDecayMax: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 1.0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float DensityBoundaryDecayMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SolveIterationCount: 'UInt32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 8 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		uint SolveIterationCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindWeighting: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 1.0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float WindWeighting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gravity: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: -9.81 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float Gravity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: true in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledDynamicPhysicsCollision: 'Boolean' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: true in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		bool EnabledDynamicPhysicsCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SignedDistanceFieldInteractionFlags: 'UInt32' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		uint SignedDistanceFieldInteractionFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
