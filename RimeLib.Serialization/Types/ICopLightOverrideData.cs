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
	/// CopLightOverrideData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface ICopLightOverrideData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// CopLightColors: 'CopLightColorData' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { CopLight4: { x: 0.7912979, y: 0.013702083, z: 0.013702083, w: 1.0 }, CopLight1: { x: 0.011612245, y: 0.031896032, z: 0.6866853, w: 1.0 }, CopLight2: { x: 0.011612245, y: 0.031896032, z: 0.6866853, w: 1.0 }, CopLight3: { x: 0.7912979, y: 0.013702083, z: 0.013702083, w: 1.0 } } in Excalibur.<br/>
		/// </remarks>
		ICopLightColorData CopLightColors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlueCycleEmissivenessColor: 'Vec4' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 10.0, w: 10.0 } in Excalibur.<br/>
		/// </remarks>
		IVec4 BlueCycleEmissivenessColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RedCycleEmissivenessColor: 'Vec4' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 10.0, y: 10.0, z: 0.0, w: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec4 RedCycleEmissivenessColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocatorOverrides: 'CopLightLocatorOverrideValues[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ICopLightLocatorOverrideValues> LocatorOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CycleIntervalPhotoSensitivity: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.75 in Excalibur.<br/>
		/// </remarks>
		float CycleIntervalPhotoSensitivity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CycleInterval: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.15 in Excalibur.<br/>
		/// </remarks>
		float CycleInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
