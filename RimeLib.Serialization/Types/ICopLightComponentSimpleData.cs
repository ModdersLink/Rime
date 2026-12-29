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
	/// CopLightComponentSimpleData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface ICopLightComponentSimpleData :
		IGameComponentData
	{
		/// <remarks>
		/// DefaultCopLightColourShaderParams: 'CopLightColorData' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { CopLight4: { x: 0.7912979, y: 0.013702083, z: 0.013702083, w: 1.0 }, CopLight1: { x: 0.011612245, y: 0.031896032, z: 0.6866853, w: 1.0 }, CopLight2: { x: 0.011612245, y: 0.031896032, z: 0.6866853, w: 1.0 }, CopLight3: { x: 0.7912979, y: 0.013702083, z: 0.013702083, w: 1.0 } } in Excalibur.<br/>
		/// </remarks>
		ICopLightColorData DefaultCopLightColourShaderParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlueCycleEmissivenessColor: 'Vec4' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in Excalibur, Roboto.<br/>
		/// </remarks>
		IVec4 BlueCycleEmissivenessColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RedCycleEmissivenessColor: 'Vec4' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in Excalibur, Roboto.<br/>
		/// </remarks>
		IVec4 RedCycleEmissivenessColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LightsDisabled: 'Vec4' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Excalibur, Roboto.<br/>
		/// </remarks>
		IVec4 LightsDisabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Lights: 'RaceVehicleLightInfo[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRaceVehicleLightInfo> Lights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Flares: 'RaceVehicleLensFlareInfo[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRaceVehicleLensFlareInfo> Flares
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CycleInterval: 'Float32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0.25 in Excalibur, Roboto.<br/>
		/// </remarks>
		float CycleInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CycleIntervalPhotoSensitivity: 'Float32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0.75 in Excalibur, Roboto.<br/>
		/// </remarks>
		float CycleIntervalPhotoSensitivity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntensityMultiplier: 'Float32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 1.0 in Excalibur, Roboto.<br/>
		/// </remarks>
		float IntensityMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RedCycleColor: 'Vec3' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Roboto.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Roboto.<br/>
		/// </remarks>
		IVec3 RedCycleColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlueCycleColor: 'Vec3' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Roboto.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Roboto.<br/>
		/// </remarks>
		IVec3 BlueCycleColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
