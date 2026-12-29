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
	/// FluidLocalRefinementStaticParameters, declared in Beyond, Madden25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Madden25, Morrison.<br/>
	/// </remarks>
	public interface IFluidLocalRefinementStaticParameters
	{
		/// <remarks>
		/// SimulationGridResolution: 'FluidSignedGridCoordinate' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable in Beyond, Madden25, Morrison.<br/>
		/// Default: { Z: 0, Y: 0, X: 0 } in Morrison.<br/>
		/// </remarks>
		IFluidSignedGridCoordinate SimulationGridResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvectionGridSubdivisions: 'UInt32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint AdvectionGridSubdivisions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationGridSubdivisions: 'UInt32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint SimulationGridSubdivisions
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
