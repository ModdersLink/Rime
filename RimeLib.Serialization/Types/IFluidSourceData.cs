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
	/// FluidSourceData, declared in Beyond, Madden25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Madden25, Morrison.<br/>
	/// </remarks>
	public interface IFluidSourceData :
		IFluidShapeData
	{
		/// <remarks>
		/// MotionVectorField: 'Vec3' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		IVec3 MotionVectorField
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InColorPerSecond: 'Vec4' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		IVec4 InColorPerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionFieldSourceTexture: 'TextureAsset' in Beyond, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		ITextureAsset? MotionFieldSourceTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DensityAndTemperatureSourceTexture: 'TextureAsset' in Beyond, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		ITextureAsset? DensityAndTemperatureSourceTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InDensityPerSecond: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0.0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float InDensityPerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerlinRelativeAmplitude: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0.0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float PerlinRelativeAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalPressure: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0.0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float AdditionalPressure
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InHeatPerSecond: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0.0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float InHeatPerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerlinFrequency: 'Float32' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: 0.0 in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		float PerlinFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionTextureConvertUnsignedToSigned: 'Boolean' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: false in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		bool MotionTextureConvertUnsignedToSigned
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsVelocityField: 'Boolean' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: false in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		bool IsVelocityField
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
