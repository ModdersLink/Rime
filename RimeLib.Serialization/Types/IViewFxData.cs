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
	/// ViewFxData, declared in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IViewFxData :
		IDataContainer
	{
		/// <remarks>
		/// PoissonRadialBlur: 'PoissonRadialBlurData' in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable in Havana, Jupiter, PVZGW1, Warsaw, none in NFS12, Venice.<br/>
		/// Default: { BlendFactor: 1.0, PoissonDiscScale: { x: 0.04, y: 0.01 }, RadialScale: 1.0, RadialExponent: 2.0 } in Havana, Jupiter, PVZGW1, Warsaw, { PoissonDiscScale: { x: 0.04, y: 0.01 }, BlendFactor: 1.0, RadialScale: 1.0, RadialExponent: 2.0 } in NFS12, Venice.<br/>
		/// </remarks>
		IPoissonRadialBlurData PoissonRadialBlur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlurAdd: 'Float32' in Havana, Jupiter, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Jupiter, PVZGW1, Venice, Warsaw.<br/>
		/// Default: 0.0 in Havana, Jupiter, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		float BlurAdd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorTint: 'ColorTintData' in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable in Havana, Jupiter, PVZGW1, Warsaw, none in NFS12, Venice.<br/>
		/// Default: { Contrast: { x: 1.0, y: 1.0, z: 1.0 }, Brightness: { x: 1.0, y: 1.0, z: 1.0 }, Saturation: { x: 1.0, y: 1.0, z: 1.0 }, Hue: 0.0 } in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		IColorTintData ColorTint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoissonRadialBlurEnable: 'Boolean' in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: false in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		bool PoissonRadialBlurEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorTintEnable: 'Boolean' in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: false in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		bool ColorTintEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
