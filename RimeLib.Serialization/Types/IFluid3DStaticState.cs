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
	/// Fluid3DStaticState, declared in Beyond, Madden25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Madden25, Morrison.<br/>
	/// </remarks>
	public interface IFluid3DStaticState
	{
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
		/// LocalRefinementParams: 'FluidLocalRefinementStaticParameters[]' in Beyond, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		IList<IFluidLocalRefinementStaticParameters> LocalRefinementParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntialDensityField: 'TextureAsset' in Beyond, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		ITextureAsset? IntialDensityField
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationTextureResolutionX: 'UInt32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		uint SimulationTextureResolutionX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationGridCellSize: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0.0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float SimulationGridCellSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindVectorFieldMask: 'UInt32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		uint WindVectorFieldMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvectionTextureSubdivision: 'UInt32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		uint AdvectionTextureSubdivision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationTextureResolutionZ: 'UInt32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		uint SimulationTextureResolutionZ
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationTextureResolutionY: 'UInt32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		uint SimulationTextureResolutionY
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
		/// DensityTextureHandle: 'TextureResourceHandle' in Beyond, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		ITextureResourceHandle DensityTextureHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemperatureTextureHandle: 'TextureResourceHandle' in Beyond, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		ITextureResourceHandle TemperatureTextureHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorTextureHandle: 'TextureResourceHandle' in Beyond, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		ITextureResourceHandle ColorTextureHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VelocityTextureHandle: 'TextureResourceHandle' in Beyond, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		ITextureResourceHandle VelocityTextureHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionTextureHandle: 'TextureResourceHandle' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		ITextureResourceHandle CollisionTextureHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
