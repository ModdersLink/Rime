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
	/// CameraGameplayShakeEffect, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Excalibur, Genesis, Jupiter, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface ICameraGameplayShakeEffect
	{
		/// <remarks>
		/// Translation: 'CameraGameplayShakeEffectTranslation' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { X: { Amplitude: 1.0, UpperTranslationLimit: 1.0, OutwardsDamping: 3.0, InwardsDamping: 0.1, LowerTranslationLimit: -1.0, SpringCoefficient: 100.0, InvertForceDirection: false }, Y: { Amplitude: 1.0, UpperTranslationLimit: 1.0, OutwardsDamping: 3.0, InwardsDamping: 0.1, LowerTranslationLimit: -1.0, SpringCoefficient: 100.0, InvertForceDirection: false }, Z: { Amplitude: 1.0, UpperTranslationLimit: 1.0, OutwardsDamping: 3.0, InwardsDamping: 0.1, LowerTranslationLimit: -1.0, SpringCoefficient: 100.0, InvertForceDirection: false }, Amplitude: 1.0 } in Excalibur, { X: { Amplitude: 1.0, InwardsDamping: 0.1, LowerTranslationLimit: -1.0, OutwardsDamping: 3.0, SpringCoefficient: 100.0, UpperTranslationLimit: 1.0, InvertForceDirection: false }, Y: { Amplitude: 1.0, InwardsDamping: 0.1, LowerTranslationLimit: -1.0, OutwardsDamping: 3.0, SpringCoefficient: 100.0, UpperTranslationLimit: 1.0, InvertForceDirection: false }, Z: { Amplitude: 1.0, InwardsDamping: 0.1, LowerTranslationLimit: -1.0, OutwardsDamping: 3.0, SpringCoefficient: 100.0, UpperTranslationLimit: 1.0, InvertForceDirection: false }, Amplitude: 1.0 } in Genesis, Jupiter, { Y: { InwardsDamping: 0.1, OutwardsDamping: 3.0, SpringCoefficient: 100.0, LowerTranslationLimit: -1.0, UpperTranslationLimit: 1.0, Amplitude: 1.0, InvertForceDirection: false }, Z: { InwardsDamping: 0.1, OutwardsDamping: 3.0, SpringCoefficient: 100.0, LowerTranslationLimit: -1.0, UpperTranslationLimit: 1.0, Amplitude: 1.0, InvertForceDirection: false }, X: { InwardsDamping: 0.1, OutwardsDamping: 3.0, SpringCoefficient: 100.0, LowerTranslationLimit: -1.0, UpperTranslationLimit: 1.0, Amplitude: 1.0, InvertForceDirection: false }, Amplitude: 1.0 } in Roboto.<br/>
		/// </remarks>
		ICameraGameplayShakeEffectTranslation Translation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rotation: 'CameraGameplayShakeEffectRotation' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Pitch: { SpringCoefficient: 100.0, MaximumAngle: 3.0, Amplitude: 1.0, Damping: 3.0, MinimumAngle: -3.0, InvertForceDirection: false }, Roll: { SpringCoefficient: 100.0, MaximumAngle: 3.0, Amplitude: 1.0, Damping: 3.0, MinimumAngle: -3.0, InvertForceDirection: false }, Yaw: { SpringCoefficient: 100.0, MaximumAngle: 3.0, Amplitude: 1.0, Damping: 3.0, MinimumAngle: -3.0, InvertForceDirection: false }, Amplitude: 1.0 } in Excalibur, { Pitch: { Amplitude: 1.0, Damping: 3.0, MaximumAngle: 3.0, MinimumAngle: -3.0, SpringCoefficient: 100.0, InvertForceDirection: false }, Roll: { Amplitude: 1.0, Damping: 3.0, MaximumAngle: 3.0, MinimumAngle: -3.0, SpringCoefficient: 100.0, InvertForceDirection: false }, Yaw: { Amplitude: 1.0, Damping: 3.0, MaximumAngle: 3.0, MinimumAngle: -3.0, SpringCoefficient: 100.0, InvertForceDirection: false }, Amplitude: 1.0 } in Genesis, Jupiter, { Roll: { MinimumAngle: -3.0, Damping: 3.0, MaximumAngle: 3.0, SpringCoefficient: 100.0, Amplitude: 1.0, InvertForceDirection: false }, Yaw: { MinimumAngle: -3.0, Damping: 3.0, MaximumAngle: 3.0, SpringCoefficient: 100.0, Amplitude: 1.0, InvertForceDirection: false }, Pitch: { MinimumAngle: -3.0, Damping: 3.0, MaximumAngle: 3.0, SpringCoefficient: 100.0, Amplitude: 1.0, InvertForceDirection: false }, Amplitude: 1.0 } in Roboto.<br/>
		/// </remarks>
		ICameraGameplayShakeEffectRotation Rotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
