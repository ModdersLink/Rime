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
	/// GamepadSceneOpInitParams, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IGamepadSceneOpInitParams
	{
		/// <remarks>
		/// GamepadConfigAsset: 'GamepadConfigAsset[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IGamepadConfigAsset?> GamepadConfigAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GamepadID: 'GamepadMode' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: -1 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		GamepadMode GamepadID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GamepadType: 'GamepadType' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		GamepadType GamepadType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PadState: 'PadState' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { _field_0x94bcae22: 0.0, _field_0xc29edd2b: 0.0, _field_0x5a2268d1: 0.0, _field_0xa2d775ab: 0.0, _field_0xe4010d82: 0.0, _field_0x1472241b: 0.0, _field_0x5a5b2ea5: 0.0, _field_0xa6b8209a: 0.0, _field_0xf79c7683: 0.0, _field_0xb08a6f94: 0.0, _field_0x3cfb772b: 0.0, CameraAngle: 0.0, ButtonState: 0 } in Dingo, { XL: 0.0, YL: 0.0, AngleL: 0.0, MagnitudeL: 0.0, TriggerL: 0.0, XR: 0.0, YR: 0.0, AngleR: 0.0, MagnitudeR: 0.0, TriggerR: 0.0, CharAngle: 0.0, CameraAngle: 0.0, ButtonState: 0 } in Dingo_1.0.32.5, Glacier, Madden26, Morrison, { XL: 0.0, YL: 0.0, AngleL: 0.0, MagnitudeL: 0.0, TriggerL: 0.0, XR: 0.0, YR: 0.0, AngleR: 0.0, MagnitudeR: 0.0, TriggerR: 0.0, CharAngleL: 0.0, CharAngleR: 0.0, CameraAngle: 0.0, ButtonState: 0 } in FC25, FC26, Madden25.<br/>
		/// </remarks>
		IPadState PadState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateTrackers: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool UpdateTrackers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCachedCharacterAngle: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool UseCachedCharacterAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
