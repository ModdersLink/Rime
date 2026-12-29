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
	/// ScreenSpaceLensFlareElement, declared in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Blittable | Homogeneous | ValueType in Incom, Roboto.<br/>
	/// </remarks>
	public interface IScreenSpaceLensFlareElement
	{
		/// <remarks>
		/// InnerColor: 'Vec3' in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Madden25, Roboto, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Beyond, Contact, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Roboto, { X: 1.0, Y: 1.0, Z: 1.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 InnerColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OuterColor: 'Vec3' in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Madden25, Roboto, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Beyond, Contact, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Roboto, { X: 1.0, Y: 1.0, Z: 1.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 OuterColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SizeScale: 'Float32' in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Madden25, Roboto, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		float SizeScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LuminanceThreshold: 'Float32' in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Madden25, Roboto, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		float LuminanceThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LuminanceScale: 'Float32' in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Madden25, Roboto, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		float LuminanceScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistortionFactor: 'Float32' in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Madden25, Roboto, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		float DistortionFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalStretch: 'Float32' in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		float VerticalStretch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MixStart: 'Float32' in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Madden25, Roboto, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.3 in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		float MixStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostScale: 'Float32' in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Madden25, Roboto, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.2 in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		float PostScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MixStop: 'Float32' in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Madden25, Roboto, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.5 in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		float MixStop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LuminanceExponent: 'Float32' in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Madden25, Roboto, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 2.0 in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		float LuminanceExponent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Madden25, Roboto, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MirrorReflection: 'Boolean' in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Madden25, Roboto, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		bool MirrorReflection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
