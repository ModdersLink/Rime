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
	/// InputSettings, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IInputSettings :
		ISystemSettings
	{
		/// <remarks>
		/// InputConfigurationAsset: 'InputConfigurationAsset' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IInputConfigurationAsset? InputConfigurationAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PadsRumbleEnabled: 'Boolean[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<bool> PadsRumbleEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CursorStylePriorities: 'CursorStyle[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<CursorStyle> CursorStylePriorities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputSchemeConfiguration: 'InputSchemeConfiguration' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IInputSchemeConfiguration? InputSchemeConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GamepadGuid: 'CString' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		string GamepadGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PadsIndex: 'UInt32[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<uint> PadsIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RumbleHighModifier: 'PlatformScalableFloat' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { Ios: 1.0, Default: 1.0, Stadia: 1.0, Osx: 1.0, Xb1: 1.0, Ps5: 1.0, Xbsx: 1.0, Nx: 1.0, Ps4: 1.0, Android: 1.0, Linux: 1.0 } in Beyond, Excalibur, Kingston, Talladega, { Ios: 1.0, Linux: 1.0, Default: 1.0, Xbsx: 1.0, Android: 1.0, Nx: 1.0, Osx: 1.0, Ps4: 1.0, Xb1: 1.0, Ps5: 1.0, Sprout: 1.0 } in Dingo, { Ios: 1.0, Linux: 1.0, Osx: 1.0, Ps5: 1.0, Nx: 1.0, Default: 1.0, Android: 1.0, Xb1: 1.0, Sprout: 1.0, Ps4: 1.0, Xbsx: 1.0 } in Dingo_1.0.32.5, { Default: 1.0, Ios: 1.0, Ps5: 1.0, Nx: 1.0, Ps4: 1.0, Xbsx: 1.0, Linux: 1.0, Xb1: 1.0, Android: 1.0, Osx: 1.0 } in FC25, Madden25, { Ios: 1.0, Default: 1.0, Xbsx: 1.0, Osx: 1.0, Xb1: 1.0, Ps5: 1.0, Sprout: 1.0, Nx: 1.0, Ps4: 1.0, Android: 1.0, Linux: 1.0 } in FC26, Madden26, { Xb1: 1.0, Ios: 1.0, Ps5: 1.0, Default: 1.0, Xbsx: 1.0, Linux: 1.0, Sprout: 1.0, Android: 1.0, Nx: 1.0, Ps4: 1.0, Osx: 1.0 } in Glacier, { Ios: 1.0, Nx: 1.0, Default: 1.0, Stadia: 1.0, Android: 1.0, Ps5: 1.0, Xbsx: 1.0, Osx: 1.0, Ps4: 1.0, Linux: 1.0, Xb1: 1.0 } in Morrison.<br/>
		/// </remarks>
		IPlatformScalableFloat RumbleHighModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GamepadDeadZoneOffsetAxis: 'PlatformScalableFloat' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: { Ios: 0.5, Default: 0.5, Stadia: 0.5, Osx: 0.5, Xb1: 0.5, Ps5: 0.5, Xbsx: 0.5, Nx: 0.5, Ps4: 0.5, Android: 0.5, Linux: 0.5 } in Beyond, Excalibur, Kingston, Talladega, { Ios: 0.5, Nx: 0.5, Default: 0.5, Stadia: 0.5, Android: 0.5, Ps5: 0.5, Xbsx: 0.5, Osx: 0.5, Ps4: 0.5, Linux: 0.5, Xb1: 0.5 } in Morrison.<br/>
		/// </remarks>
		IPlatformScalableFloat GamepadDeadZoneOffsetAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GamepadDeadZoneAxis: 'PlatformScalableFloat' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: { Ios: 0.15, Default: 0.15, Stadia: 0.15, Osx: 0.15, Xb1: 0.15, Ps5: 0.15, Xbsx: 0.15, Nx: 0.15, Ps4: 0.15, Android: 0.15, Linux: 0.15 } in Beyond, Excalibur, Kingston, Talladega, { Ios: 0.15, Nx: 0.15, Default: 0.15, Stadia: 0.15, Android: 0.15, Ps5: 0.15, Xbsx: 0.15, Osx: 0.15, Ps4: 0.15, Linux: 0.15, Xb1: 0.15 } in Morrison.<br/>
		/// </remarks>
		IPlatformScalableFloat GamepadDeadZoneAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GamepadDeadZoneCenter: 'PlatformScalableFloat' in Beyond, Excalibur, Kingston, Talladega.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Talladega.<br/>
		/// Default: { Ios: 0.22, Default: 0.22, Stadia: 0.22, Osx: 0.22, Xb1: 0.22, Ps5: 0.22, Xbsx: 0.22, Nx: 0.22, Ps4: 0.22, Android: 0.22, Linux: 0.22 } in Beyond, Excalibur, Kingston, Talladega.<br/>
		/// </remarks>
		IPlatformScalableFloat GamepadDeadZoneCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GamepadSensitivityTrigger: 'PlatformScalableFloat' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { Ios: 0.0, Default: 0.0, Stadia: 0.0, Osx: 0.0, Xb1: 0.0, Ps5: 0.0, Xbsx: 0.0, Nx: 0.0, Ps4: 0.0, Android: 0.0, Linux: 0.0 } in Beyond.<br/>
		/// </remarks>
		IPlatformScalableFloat GamepadSensitivityTrigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RumbleLowModifier: 'PlatformScalableFloat' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { Ios: 1.0, Default: 1.0, Stadia: 1.0, Osx: 1.0, Xb1: 1.0, Ps5: 1.0, Xbsx: 1.0, Nx: 1.0, Ps4: 1.0, Android: 1.0, Linux: 1.0 } in Beyond, Excalibur, Kingston, Talladega, { Ios: 1.0, Linux: 1.0, Default: 1.0, Xbsx: 1.0, Android: 1.0, Nx: 1.0, Osx: 1.0, Ps4: 1.0, Xb1: 1.0, Ps5: 1.0, Sprout: 1.0 } in Dingo, { Ios: 1.0, Linux: 1.0, Osx: 1.0, Ps5: 1.0, Nx: 1.0, Default: 1.0, Android: 1.0, Xb1: 1.0, Sprout: 1.0, Ps4: 1.0, Xbsx: 1.0 } in Dingo_1.0.32.5, { Default: 1.0, Ios: 1.0, Ps5: 1.0, Nx: 1.0, Ps4: 1.0, Xbsx: 1.0, Linux: 1.0, Xb1: 1.0, Android: 1.0, Osx: 1.0 } in FC25, Madden25, { Ios: 1.0, Default: 1.0, Xbsx: 1.0, Osx: 1.0, Xb1: 1.0, Ps5: 1.0, Sprout: 1.0, Nx: 1.0, Ps4: 1.0, Android: 1.0, Linux: 1.0 } in FC26, Madden26, { Xb1: 1.0, Ios: 1.0, Ps5: 1.0, Default: 1.0, Xbsx: 1.0, Linux: 1.0, Sprout: 1.0, Android: 1.0, Nx: 1.0, Ps4: 1.0, Osx: 1.0 } in Glacier, { Ios: 1.0, Nx: 1.0, Default: 1.0, Stadia: 1.0, Android: 1.0, Ps5: 1.0, Xbsx: 1.0, Osx: 1.0, Ps4: 1.0, Linux: 1.0, Xb1: 1.0 } in Morrison.<br/>
		/// </remarks>
		IPlatformScalableFloat RumbleLowModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GamepadDeadZoneTrigger: 'PlatformScalableFloat' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, Morrison.<br/>
		/// Default: { Ios: 0.0, Default: 0.0, Stadia: 0.0, Osx: 0.0, Xb1: 0.0, Ps5: 0.0, Xbsx: 0.0, Nx: 0.0, Ps4: 0.0, Android: 0.0, Linux: 0.0 } in Beyond, { Ios: 0.0, Nx: 0.0, Default: 0.0, Stadia: 0.0, Android: 0.0, Ps5: 0.0, Xbsx: 0.0, Osx: 0.0, Ps4: 0.0, Linux: 0.0, Xb1: 0.0 } in Morrison.<br/>
		/// </remarks>
		IPlatformScalableFloat GamepadDeadZoneTrigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GamepadSensitivityStick: 'PlatformScalableFloat' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { Ios: 0.0, Default: 0.0, Stadia: 0.0, Osx: 0.0, Xb1: 0.0, Ps5: 0.0, Xbsx: 0.0, Nx: 0.0, Ps4: 0.0, Android: 0.0, Linux: 0.0 } in Beyond.<br/>
		/// </remarks>
		IPlatformScalableFloat GamepadSensitivityStick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThreadPriority: 'Int32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 4 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		int ThreadPriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseSensitivitySliderRange: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.1 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float MouseSensitivitySliderRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProcessorAffinity: 'Int32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -2 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		int ProcessorAffinity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseSensitivityFactor: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 2.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega, Walrus, 0.2 in PVZGW3.<br/>
		/// </remarks>
		float MouseSensitivityFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VrDeviceType: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		uint VrDeviceType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseSensitivityMin: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.01 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float MouseSensitivityMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseSensitivityPower: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega, Walrus, 1.1 in PVZGW3.<br/>
		/// </remarks>
		float MouseSensitivityPower
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseRawGamepadInput: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool UseRawGamepadInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsoleInputEmulation: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool ConsoleInputEmulation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputStateStreamRunParallel: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool InputStateStreamRunParallel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseGlobalGamePadInput: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool UseGlobalGamePadInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvertPadPcRightStick: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool InvertPadPcRightStick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseMouse: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool UseMouse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputEnable: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool InputEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvertYaw: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool InvertYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvertFreeCamera: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool InvertFreeCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseMouseAndKeyboardSystem: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool UseMouseAndKeyboardSystem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReadMouseInBackground: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		bool ReadMouseInBackground
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManuallyActivateInput: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool ManuallyActivateInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableInputStateStream: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, false in PVZGW3, Roboto.<br/>
		/// </remarks>
		bool EnableInputStateStream
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvertPitch: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool InvertPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProcessorAffinityMask: 'UInt64' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		ulong ProcessorAffinityMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightTriggerDeadZone: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Default: { Ios: 0.0, Linux: 0.0, Default: 0.0, Xbsx: 0.0, Android: 0.0, Nx: 0.0, Osx: 0.0, Ps4: 0.0, Xb1: 0.0, Ps5: 0.0, Sprout: 0.0 } in Dingo, { Ios: 0.0, Linux: 0.0, Osx: 0.0, Ps5: 0.0, Nx: 0.0, Default: 0.0, Android: 0.0, Xb1: 0.0, Sprout: 0.0, Ps4: 0.0, Xbsx: 0.0 } in Dingo_1.0.32.5, { Default: 0.0, Ios: 0.0, Ps5: 0.0, Nx: 0.0, Ps4: 0.0, Xbsx: 0.0, Linux: 0.0, Xb1: 0.0, Android: 0.0, Osx: 0.0 } in FC25, Madden25, { Ios: 0.0, Default: 0.0, Xbsx: 0.0, Osx: 0.0, Xb1: 0.0, Ps5: 0.0, Sprout: 0.0, Nx: 0.0, Ps4: 0.0, Android: 0.0, Linux: 0.0 } in FC26, Madden26, { Xb1: 0.0, Ios: 0.0, Ps5: 0.0, Default: 0.0, Xbsx: 0.0, Linux: 0.0, Sprout: 0.0, Android: 0.0, Nx: 0.0, Ps4: 0.0, Osx: 0.0 } in Glacier, { Ios: 0.0, Default: 0.0, Stadia: 0.0, Osx: 0.0, Xb1: 0.0, Ps5: 0.0, Xbsx: 0.0, Nx: 0.0, Ps4: 0.0, Android: 0.0, Linux: 0.0 } in Kingston.<br/>
		/// </remarks>
		IPlatformScalableFloat RightTriggerDeadZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftTriggerMaxThreshold: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Default: { Ios: 1.0, Linux: 1.0, Default: 1.0, Xbsx: 1.0, Android: 1.0, Nx: 1.0, Osx: 1.0, Ps4: 1.0, Xb1: 1.0, Ps5: 1.0, Sprout: 1.0 } in Dingo, { Ios: 1.0, Linux: 1.0, Osx: 1.0, Ps5: 1.0, Nx: 1.0, Default: 1.0, Android: 1.0, Xb1: 1.0, Sprout: 1.0, Ps4: 1.0, Xbsx: 1.0 } in Dingo_1.0.32.5, { Default: 1.0, Ios: 1.0, Ps5: 1.0, Nx: 1.0, Ps4: 1.0, Xbsx: 1.0, Linux: 1.0, Xb1: 1.0, Android: 1.0, Osx: 1.0 } in FC25, Madden25, { Ios: 1.0, Default: 1.0, Xbsx: 1.0, Osx: 1.0, Xb1: 1.0, Ps5: 1.0, Sprout: 1.0, Nx: 1.0, Ps4: 1.0, Android: 1.0, Linux: 1.0 } in FC26, Madden26, { Xb1: 1.0, Ios: 1.0, Ps5: 1.0, Default: 1.0, Xbsx: 1.0, Linux: 1.0, Sprout: 1.0, Android: 1.0, Nx: 1.0, Ps4: 1.0, Osx: 1.0 } in Glacier, { Ios: 1.0, Default: 1.0, Stadia: 1.0, Osx: 1.0, Xb1: 1.0, Ps5: 1.0, Xbsx: 1.0, Nx: 1.0, Ps4: 1.0, Android: 1.0, Linux: 1.0 } in Kingston.<br/>
		/// </remarks>
		IPlatformScalableFloat LeftTriggerMaxThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionAccelerometerMaxThreshold: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Ios: 0.5, Linux: 0.5, Default: 0.5, Xbsx: 0.5, Android: 0.5, Nx: 0.5, Osx: 0.5, Ps4: 0.5, Xb1: 0.5, Ps5: 0.5, Sprout: 0.5 } in Dingo, { Ios: 0.5, Linux: 0.5, Osx: 0.5, Ps5: 0.5, Nx: 0.5, Default: 0.5, Android: 0.5, Xb1: 0.5, Sprout: 0.5, Ps4: 0.5, Xbsx: 0.5 } in Dingo_1.0.32.5, { Xb1: 0.5, Ios: 0.5, Ps5: 0.5, Default: 0.5, Xbsx: 0.5, Linux: 0.5, Sprout: 0.5, Android: 0.5, Nx: 0.5, Ps4: 0.5, Osx: 0.5 } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableFloat MotionAccelerometerMaxThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftTriggerDeadZone: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Default: { Ios: 0.0, Linux: 0.0, Default: 0.0, Xbsx: 0.0, Android: 0.0, Nx: 0.0, Osx: 0.0, Ps4: 0.0, Xb1: 0.0, Ps5: 0.0, Sprout: 0.0 } in Dingo, { Ios: 0.0, Linux: 0.0, Osx: 0.0, Ps5: 0.0, Nx: 0.0, Default: 0.0, Android: 0.0, Xb1: 0.0, Sprout: 0.0, Ps4: 0.0, Xbsx: 0.0 } in Dingo_1.0.32.5, { Default: 0.0, Ios: 0.0, Ps5: 0.0, Nx: 0.0, Ps4: 0.0, Xbsx: 0.0, Linux: 0.0, Xb1: 0.0, Android: 0.0, Osx: 0.0 } in FC25, Madden25, { Ios: 0.0, Default: 0.0, Xbsx: 0.0, Osx: 0.0, Xb1: 0.0, Ps5: 0.0, Sprout: 0.0, Nx: 0.0, Ps4: 0.0, Android: 0.0, Linux: 0.0 } in FC26, Madden26, { Xb1: 0.0, Ios: 0.0, Ps5: 0.0, Default: 0.0, Xbsx: 0.0, Linux: 0.0, Sprout: 0.0, Android: 0.0, Nx: 0.0, Ps4: 0.0, Osx: 0.0 } in Glacier, { Ios: 0.0, Default: 0.0, Stadia: 0.0, Osx: 0.0, Xb1: 0.0, Ps5: 0.0, Xbsx: 0.0, Nx: 0.0, Ps4: 0.0, Android: 0.0, Linux: 0.0 } in Kingston.<br/>
		/// </remarks>
		IPlatformScalableFloat LeftTriggerDeadZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightStickDeadZoneCenter: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Default: { Ios: 0.22, Linux: 0.22, Default: 0.22, Xbsx: 0.22, Android: 0.22, Nx: 0.22, Osx: 0.22, Ps4: 0.22, Xb1: 0.22, Ps5: 0.22, Sprout: 0.22 } in Dingo, { Ios: 0.22, Linux: 0.22, Osx: 0.22, Ps5: 0.22, Nx: 0.22, Default: 0.22, Android: 0.22, Xb1: 0.22, Sprout: 0.22, Ps4: 0.22, Xbsx: 0.22 } in Dingo_1.0.32.5, { Default: 0.22, Ios: 0.22, Ps5: 0.22, Nx: 0.22, Ps4: 0.22, Xbsx: 0.22, Linux: 0.22, Xb1: 0.22, Android: 0.22, Osx: 0.22 } in FC25, Madden25, { Ios: 0.22, Default: 0.22, Xbsx: 0.22, Osx: 0.22, Xb1: 0.22, Ps5: 0.22, Sprout: 0.22, Nx: 0.22, Ps4: 0.22, Android: 0.22, Linux: 0.22 } in FC26, Madden26, { Xb1: 0.22, Ios: 0.22, Ps5: 0.22, Default: 0.22, Xbsx: 0.22, Linux: 0.22, Sprout: 0.22, Android: 0.22, Nx: 0.22, Ps4: 0.22, Osx: 0.22 } in Glacier, { Ios: 0.22, Default: 0.22, Stadia: 0.22, Osx: 0.22, Xb1: 0.22, Ps5: 0.22, Xbsx: 0.22, Nx: 0.22, Ps4: 0.22, Android: 0.22, Linux: 0.22 } in Kingston.<br/>
		/// </remarks>
		IPlatformScalableFloat RightStickDeadZoneCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TouchpadDeadZoneOffsetAxis: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: 0.5, Linux: 0.5, Default: 0.5, Xbsx: 0.5, Android: 0.5, Nx: 0.5, Osx: 0.5, Ps4: 0.5, Xb1: 0.5, Ps5: 0.5, Sprout: 0.5 } in Dingo, { Ios: 0.5, Linux: 0.5, Osx: 0.5, Ps5: 0.5, Nx: 0.5, Default: 0.5, Android: 0.5, Xb1: 0.5, Sprout: 0.5, Ps4: 0.5, Xbsx: 0.5 } in Dingo_1.0.32.5, { Ios: 0.5, Default: 0.5, Xbsx: 0.5, Osx: 0.5, Xb1: 0.5, Ps5: 0.5, Sprout: 0.5, Nx: 0.5, Ps4: 0.5, Android: 0.5, Linux: 0.5 } in FC26, Madden26, { Xb1: 0.5, Ios: 0.5, Ps5: 0.5, Default: 0.5, Xbsx: 0.5, Linux: 0.5, Sprout: 0.5, Android: 0.5, Nx: 0.5, Ps4: 0.5, Osx: 0.5 } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableFloat TouchpadDeadZoneOffsetAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TouchpadDeadZoneCenter: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: 0.0, Linux: 0.0, Default: 0.0, Xbsx: 0.0, Android: 0.0, Nx: 0.0, Osx: 0.0, Ps4: 0.0, Xb1: 0.0, Ps5: 0.0, Sprout: 0.0 } in Dingo, { Ios: 0.0, Linux: 0.0, Osx: 0.0, Ps5: 0.0, Nx: 0.0, Default: 0.0, Android: 0.0, Xb1: 0.0, Sprout: 0.0, Ps4: 0.0, Xbsx: 0.0 } in Dingo_1.0.32.5, { Ios: 0.0, Default: 0.0, Xbsx: 0.0, Osx: 0.0, Xb1: 0.0, Ps5: 0.0, Sprout: 0.0, Nx: 0.0, Ps4: 0.0, Android: 0.0, Linux: 0.0 } in FC26, Madden26, { Xb1: 0.0, Ios: 0.0, Ps5: 0.0, Default: 0.0, Xbsx: 0.0, Linux: 0.0, Sprout: 0.0, Android: 0.0, Nx: 0.0, Ps4: 0.0, Osx: 0.0 } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableFloat TouchpadDeadZoneCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionAccelerometerDeadZone: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Ios: 0.0, Linux: 0.0, Default: 0.0, Xbsx: 0.0, Android: 0.0, Nx: 0.0, Osx: 0.0, Ps4: 0.0, Xb1: 0.0, Ps5: 0.0, Sprout: 0.0 } in Dingo, { Ios: 0.0, Linux: 0.0, Osx: 0.0, Ps5: 0.0, Nx: 0.0, Default: 0.0, Android: 0.0, Xb1: 0.0, Sprout: 0.0, Ps4: 0.0, Xbsx: 0.0 } in Dingo_1.0.32.5, { Xb1: 0.0, Ios: 0.0, Ps5: 0.0, Default: 0.0, Xbsx: 0.0, Linux: 0.0, Sprout: 0.0, Android: 0.0, Nx: 0.0, Ps4: 0.0, Osx: 0.0 } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableFloat MotionAccelerometerDeadZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftStickDeadZoneCenter: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Default: { Ios: 0.22, Linux: 0.22, Default: 0.22, Xbsx: 0.22, Android: 0.22, Nx: 0.22, Osx: 0.22, Ps4: 0.22, Xb1: 0.22, Ps5: 0.22, Sprout: 0.22 } in Dingo, { Ios: 0.22, Linux: 0.22, Osx: 0.22, Ps5: 0.22, Nx: 0.22, Default: 0.22, Android: 0.22, Xb1: 0.22, Sprout: 0.22, Ps4: 0.22, Xbsx: 0.22 } in Dingo_1.0.32.5, { Default: 0.22, Ios: 0.22, Ps5: 0.22, Nx: 0.22, Ps4: 0.22, Xbsx: 0.22, Linux: 0.22, Xb1: 0.22, Android: 0.22, Osx: 0.22 } in FC25, Madden25, { Ios: 0.22, Default: 0.22, Xbsx: 0.22, Osx: 0.22, Xb1: 0.22, Ps5: 0.22, Sprout: 0.22, Nx: 0.22, Ps4: 0.22, Android: 0.22, Linux: 0.22 } in FC26, Madden26, { Xb1: 0.22, Ios: 0.22, Ps5: 0.22, Default: 0.22, Xbsx: 0.22, Linux: 0.22, Sprout: 0.22, Android: 0.22, Nx: 0.22, Ps4: 0.22, Osx: 0.22 } in Glacier, { Ios: 0.22, Default: 0.22, Stadia: 0.22, Osx: 0.22, Xb1: 0.22, Ps5: 0.22, Xbsx: 0.22, Nx: 0.22, Ps4: 0.22, Android: 0.22, Linux: 0.22 } in Kingston.<br/>
		/// </remarks>
		IPlatformScalableFloat LeftStickDeadZoneCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightTriggerMaxThreshold: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Default: { Ios: 1.0, Linux: 1.0, Default: 1.0, Xbsx: 1.0, Android: 1.0, Nx: 1.0, Osx: 1.0, Ps4: 1.0, Xb1: 1.0, Ps5: 1.0, Sprout: 1.0 } in Dingo, { Ios: 1.0, Linux: 1.0, Osx: 1.0, Ps5: 1.0, Nx: 1.0, Default: 1.0, Android: 1.0, Xb1: 1.0, Sprout: 1.0, Ps4: 1.0, Xbsx: 1.0 } in Dingo_1.0.32.5, { Default: 1.0, Ios: 1.0, Ps5: 1.0, Nx: 1.0, Ps4: 1.0, Xbsx: 1.0, Linux: 1.0, Xb1: 1.0, Android: 1.0, Osx: 1.0 } in FC25, Madden25, { Ios: 1.0, Default: 1.0, Xbsx: 1.0, Osx: 1.0, Xb1: 1.0, Ps5: 1.0, Sprout: 1.0, Nx: 1.0, Ps4: 1.0, Android: 1.0, Linux: 1.0 } in FC26, Madden26, { Xb1: 1.0, Ios: 1.0, Ps5: 1.0, Default: 1.0, Xbsx: 1.0, Linux: 1.0, Sprout: 1.0, Android: 1.0, Nx: 1.0, Ps4: 1.0, Osx: 1.0 } in Glacier, { Ios: 1.0, Default: 1.0, Stadia: 1.0, Osx: 1.0, Xb1: 1.0, Ps5: 1.0, Xbsx: 1.0, Nx: 1.0, Ps4: 1.0, Android: 1.0, Linux: 1.0 } in Kingston.<br/>
		/// </remarks>
		IPlatformScalableFloat RightTriggerMaxThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightStickDeadZoneOffsetAxis: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Default: { Ios: 0.5, Linux: 0.5, Default: 0.5, Xbsx: 0.5, Android: 0.5, Nx: 0.5, Osx: 0.5, Ps4: 0.5, Xb1: 0.5, Ps5: 0.5, Sprout: 0.5 } in Dingo, { Ios: 0.5, Linux: 0.5, Osx: 0.5, Ps5: 0.5, Nx: 0.5, Default: 0.5, Android: 0.5, Xb1: 0.5, Sprout: 0.5, Ps4: 0.5, Xbsx: 0.5 } in Dingo_1.0.32.5, { Default: 0.5, Ios: 0.5, Ps5: 0.5, Nx: 0.5, Ps4: 0.5, Xbsx: 0.5, Linux: 0.5, Xb1: 0.5, Android: 0.5, Osx: 0.5 } in FC25, Madden25, { Ios: 0.5, Default: 0.5, Xbsx: 0.5, Osx: 0.5, Xb1: 0.5, Ps5: 0.5, Sprout: 0.5, Nx: 0.5, Ps4: 0.5, Android: 0.5, Linux: 0.5 } in FC26, Madden26, { Xb1: 0.5, Ios: 0.5, Ps5: 0.5, Default: 0.5, Xbsx: 0.5, Linux: 0.5, Sprout: 0.5, Android: 0.5, Nx: 0.5, Ps4: 0.5, Osx: 0.5 } in Glacier, { Ios: 0.5, Default: 0.5, Stadia: 0.5, Osx: 0.5, Xb1: 0.5, Ps5: 0.5, Xbsx: 0.5, Nx: 0.5, Ps4: 0.5, Android: 0.5, Linux: 0.5 } in Kingston.<br/>
		/// </remarks>
		IPlatformScalableFloat RightStickDeadZoneOffsetAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TouchpadMaxThreshold: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: 0.3, Linux: 0.3, Default: 0.3, Xbsx: 0.3, Android: 0.3, Nx: 0.3, Osx: 0.3, Ps4: 0.3, Xb1: 0.3, Ps5: 0.3, Sprout: 0.3 } in Dingo, { Ios: 0.3, Linux: 0.3, Osx: 0.3, Ps5: 0.3, Nx: 0.3, Default: 0.3, Android: 0.3, Xb1: 0.3, Sprout: 0.3, Ps4: 0.3, Xbsx: 0.3 } in Dingo_1.0.32.5, { Ios: 0.3, Default: 0.3, Xbsx: 0.3, Osx: 0.3, Xb1: 0.3, Ps5: 0.3, Sprout: 0.3, Nx: 0.3, Ps4: 0.3, Android: 0.3, Linux: 0.3 } in FC26, Madden26, { Xb1: 0.3, Ios: 0.3, Ps5: 0.3, Default: 0.3, Xbsx: 0.3, Linux: 0.3, Sprout: 0.3, Android: 0.3, Nx: 0.3, Ps4: 0.3, Osx: 0.3 } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableFloat TouchpadMaxThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionOrientationMaxThreshold: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Ios: 0.2, Linux: 0.2, Default: 0.2, Xbsx: 0.2, Android: 0.2, Nx: 0.2, Osx: 0.2, Ps4: 0.2, Xb1: 0.2, Ps5: 0.2, Sprout: 0.2 } in Dingo, { Ios: 0.2, Linux: 0.2, Osx: 0.2, Ps5: 0.2, Nx: 0.2, Default: 0.2, Android: 0.2, Xb1: 0.2, Sprout: 0.2, Ps4: 0.2, Xbsx: 0.2 } in Dingo_1.0.32.5, { Xb1: 0.2, Ios: 0.2, Ps5: 0.2, Default: 0.2, Xbsx: 0.2, Linux: 0.2, Sprout: 0.2, Android: 0.2, Nx: 0.2, Ps4: 0.2, Osx: 0.2 } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableFloat MotionOrientationMaxThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftStickDeadZoneOffsetAxis: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Default: { Ios: 0.5, Linux: 0.5, Default: 0.5, Xbsx: 0.5, Android: 0.5, Nx: 0.5, Osx: 0.5, Ps4: 0.5, Xb1: 0.5, Ps5: 0.5, Sprout: 0.5 } in Dingo, { Ios: 0.5, Linux: 0.5, Osx: 0.5, Ps5: 0.5, Nx: 0.5, Default: 0.5, Android: 0.5, Xb1: 0.5, Sprout: 0.5, Ps4: 0.5, Xbsx: 0.5 } in Dingo_1.0.32.5, { Default: 0.5, Ios: 0.5, Ps5: 0.5, Nx: 0.5, Ps4: 0.5, Xbsx: 0.5, Linux: 0.5, Xb1: 0.5, Android: 0.5, Osx: 0.5 } in FC25, Madden25, { Ios: 0.5, Default: 0.5, Xbsx: 0.5, Osx: 0.5, Xb1: 0.5, Ps5: 0.5, Sprout: 0.5, Nx: 0.5, Ps4: 0.5, Android: 0.5, Linux: 0.5 } in FC26, Madden26, { Xb1: 0.5, Ios: 0.5, Ps5: 0.5, Default: 0.5, Xbsx: 0.5, Linux: 0.5, Sprout: 0.5, Android: 0.5, Nx: 0.5, Ps4: 0.5, Osx: 0.5 } in Glacier, { Ios: 0.5, Default: 0.5, Stadia: 0.5, Osx: 0.5, Xb1: 0.5, Ps5: 0.5, Xbsx: 0.5, Nx: 0.5, Ps4: 0.5, Android: 0.5, Linux: 0.5 } in Kingston.<br/>
		/// </remarks>
		IPlatformScalableFloat LeftStickDeadZoneOffsetAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TouchpadDeadZoneAxis: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: 0.3, Linux: 0.3, Default: 0.3, Xbsx: 0.3, Android: 0.3, Nx: 0.3, Osx: 0.3, Ps4: 0.3, Xb1: 0.3, Ps5: 0.3, Sprout: 0.3 } in Dingo, { Ios: 0.3, Linux: 0.3, Osx: 0.3, Ps5: 0.3, Nx: 0.3, Default: 0.3, Android: 0.3, Xb1: 0.3, Sprout: 0.3, Ps4: 0.3, Xbsx: 0.3 } in Dingo_1.0.32.5, { Ios: 0.3, Default: 0.3, Xbsx: 0.3, Osx: 0.3, Xb1: 0.3, Ps5: 0.3, Sprout: 0.3, Nx: 0.3, Ps4: 0.3, Android: 0.3, Linux: 0.3 } in FC26, Madden26, { Xb1: 0.3, Ios: 0.3, Ps5: 0.3, Default: 0.3, Xbsx: 0.3, Linux: 0.3, Sprout: 0.3, Android: 0.3, Nx: 0.3, Ps4: 0.3, Osx: 0.3 } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableFloat TouchpadDeadZoneAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightStickDeadZoneAxis: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Default: { Ios: 0.15, Linux: 0.15, Default: 0.15, Xbsx: 0.15, Android: 0.15, Nx: 0.15, Osx: 0.15, Ps4: 0.15, Xb1: 0.15, Ps5: 0.15, Sprout: 0.15 } in Dingo, { Ios: 0.15, Linux: 0.15, Osx: 0.15, Ps5: 0.15, Nx: 0.15, Default: 0.15, Android: 0.15, Xb1: 0.15, Sprout: 0.15, Ps4: 0.15, Xbsx: 0.15 } in Dingo_1.0.32.5, { Default: 0.15, Ios: 0.15, Ps5: 0.15, Nx: 0.15, Ps4: 0.15, Xbsx: 0.15, Linux: 0.15, Xb1: 0.15, Android: 0.15, Osx: 0.15 } in FC25, Madden25, { Ios: 0.15, Default: 0.15, Xbsx: 0.15, Osx: 0.15, Xb1: 0.15, Ps5: 0.15, Sprout: 0.15, Nx: 0.15, Ps4: 0.15, Android: 0.15, Linux: 0.15 } in FC26, Madden26, { Xb1: 0.15, Ios: 0.15, Ps5: 0.15, Default: 0.15, Xbsx: 0.15, Linux: 0.15, Sprout: 0.15, Android: 0.15, Nx: 0.15, Ps4: 0.15, Osx: 0.15 } in Glacier, { Ios: 0.15, Default: 0.15, Stadia: 0.15, Osx: 0.15, Xb1: 0.15, Ps5: 0.15, Xbsx: 0.15, Nx: 0.15, Ps4: 0.15, Android: 0.15, Linux: 0.15 } in Kingston.<br/>
		/// </remarks>
		IPlatformScalableFloat RightStickDeadZoneAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightStickMaxThreshold: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Default: { Ios: 1.0, Linux: 1.0, Default: 1.0, Xbsx: 1.0, Android: 1.0, Nx: 1.0, Osx: 1.0, Ps4: 1.0, Xb1: 1.0, Ps5: 1.0, Sprout: 1.0 } in Dingo, { Ios: 1.0, Linux: 1.0, Osx: 1.0, Ps5: 1.0, Nx: 1.0, Default: 1.0, Android: 1.0, Xb1: 1.0, Sprout: 1.0, Ps4: 1.0, Xbsx: 1.0 } in Dingo_1.0.32.5, { Default: 1.0, Ios: 1.0, Ps5: 1.0, Nx: 1.0, Ps4: 1.0, Xbsx: 1.0, Linux: 1.0, Xb1: 1.0, Android: 1.0, Osx: 1.0 } in FC25, Madden25, { Ios: 1.0, Default: 1.0, Xbsx: 1.0, Osx: 1.0, Xb1: 1.0, Ps5: 1.0, Sprout: 1.0, Nx: 1.0, Ps4: 1.0, Android: 1.0, Linux: 1.0 } in FC26, Madden26, { Xb1: 1.0, Ios: 1.0, Ps5: 1.0, Default: 1.0, Xbsx: 1.0, Linux: 1.0, Sprout: 1.0, Android: 1.0, Nx: 1.0, Ps4: 1.0, Osx: 1.0 } in Glacier, { Ios: 1.0, Default: 1.0, Stadia: 1.0, Osx: 1.0, Xb1: 1.0, Ps5: 1.0, Xbsx: 1.0, Nx: 1.0, Ps4: 1.0, Android: 1.0, Linux: 1.0 } in Kingston.<br/>
		/// </remarks>
		IPlatformScalableFloat RightStickMaxThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionOrientationDeadZone: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Ios: 0.0, Linux: 0.0, Default: 0.0, Xbsx: 0.0, Android: 0.0, Nx: 0.0, Osx: 0.0, Ps4: 0.0, Xb1: 0.0, Ps5: 0.0, Sprout: 0.0 } in Dingo, { Ios: 0.0, Linux: 0.0, Osx: 0.0, Ps5: 0.0, Nx: 0.0, Default: 0.0, Android: 0.0, Xb1: 0.0, Sprout: 0.0, Ps4: 0.0, Xbsx: 0.0 } in Dingo_1.0.32.5, { Xb1: 0.0, Ios: 0.0, Ps5: 0.0, Default: 0.0, Xbsx: 0.0, Linux: 0.0, Sprout: 0.0, Android: 0.0, Nx: 0.0, Ps4: 0.0, Osx: 0.0 } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableFloat MotionOrientationDeadZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftStickMaxThreshold: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Default: { Ios: 1.0, Linux: 1.0, Default: 1.0, Xbsx: 1.0, Android: 1.0, Nx: 1.0, Osx: 1.0, Ps4: 1.0, Xb1: 1.0, Ps5: 1.0, Sprout: 1.0 } in Dingo, { Ios: 1.0, Linux: 1.0, Osx: 1.0, Ps5: 1.0, Nx: 1.0, Default: 1.0, Android: 1.0, Xb1: 1.0, Sprout: 1.0, Ps4: 1.0, Xbsx: 1.0 } in Dingo_1.0.32.5, { Default: 1.0, Ios: 1.0, Ps5: 1.0, Nx: 1.0, Ps4: 1.0, Xbsx: 1.0, Linux: 1.0, Xb1: 1.0, Android: 1.0, Osx: 1.0 } in FC25, Madden25, { Ios: 1.0, Default: 1.0, Xbsx: 1.0, Osx: 1.0, Xb1: 1.0, Ps5: 1.0, Sprout: 1.0, Nx: 1.0, Ps4: 1.0, Android: 1.0, Linux: 1.0 } in FC26, Madden26, { Xb1: 1.0, Ios: 1.0, Ps5: 1.0, Default: 1.0, Xbsx: 1.0, Linux: 1.0, Sprout: 1.0, Android: 1.0, Nx: 1.0, Ps4: 1.0, Osx: 1.0 } in Glacier, { Ios: 1.0, Default: 1.0, Stadia: 1.0, Osx: 1.0, Xb1: 1.0, Ps5: 1.0, Xbsx: 1.0, Nx: 1.0, Ps4: 1.0, Android: 1.0, Linux: 1.0 } in Kingston.<br/>
		/// </remarks>
		IPlatformScalableFloat LeftStickMaxThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftStickDeadZoneAxis: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Default: { Ios: 0.15, Linux: 0.15, Default: 0.15, Xbsx: 0.15, Android: 0.15, Nx: 0.15, Osx: 0.15, Ps4: 0.15, Xb1: 0.15, Ps5: 0.15, Sprout: 0.15 } in Dingo, { Ios: 0.15, Linux: 0.15, Osx: 0.15, Ps5: 0.15, Nx: 0.15, Default: 0.15, Android: 0.15, Xb1: 0.15, Sprout: 0.15, Ps4: 0.15, Xbsx: 0.15 } in Dingo_1.0.32.5, { Default: 0.15, Ios: 0.15, Ps5: 0.15, Nx: 0.15, Ps4: 0.15, Xbsx: 0.15, Linux: 0.15, Xb1: 0.15, Android: 0.15, Osx: 0.15 } in FC25, Madden25, { Ios: 0.15, Default: 0.15, Xbsx: 0.15, Osx: 0.15, Xb1: 0.15, Ps5: 0.15, Sprout: 0.15, Nx: 0.15, Ps4: 0.15, Android: 0.15, Linux: 0.15 } in FC26, Madden26, { Xb1: 0.15, Ios: 0.15, Ps5: 0.15, Default: 0.15, Xbsx: 0.15, Linux: 0.15, Sprout: 0.15, Android: 0.15, Nx: 0.15, Ps4: 0.15, Osx: 0.15 } in Glacier, { Ios: 0.15, Default: 0.15, Stadia: 0.15, Osx: 0.15, Xb1: 0.15, Ps5: 0.15, Xbsx: 0.15, Nx: 0.15, Ps4: 0.15, Android: 0.15, Linux: 0.15 } in Kingston.<br/>
		/// </remarks>
		IPlatformScalableFloat LeftStickDeadZoneAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultHoverCursor: 'CursorStyle' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 104143646 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		CursorStyle DefaultHoverCursor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputCacheSize: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 512 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		uint InputCacheSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MousePollingRate: 'UInt32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 250 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		uint MousePollingRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseInputComponentEvents: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool UseInputComponentEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDelayedInputForAnalogueGamepadButtons: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Kingston, Madden25.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		bool EnableDelayedInputForAnalogueGamepadButtons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseEventUpdates: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool UseEventUpdates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendEIAMovesOnNoControllable: 'Boolean' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		bool SendEIAMovesOnNoControllable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableLegacyInputInNonLegacyRealms: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool DisableLegacyInputInNonLegacyRealms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivateAllDeviceSets: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		bool ActivateAllDeviceSets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDynamicGestureConsumptionMap: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool UseDynamicGestureConsumptionMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableLegacyInputInLegacyRealms: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool DisableLegacyInputInLegacyRealms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombineKeyboardMouseButtonPromptData: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool CombineKeyboardMouseButtonPromptData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TouchpadSensitivity: 'PlatformScalableFloat' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: { Ios: 30.0, Default: 30.0, Xbsx: 30.0, Osx: 30.0, Xb1: 30.0, Ps5: 30.0, Sprout: 30.0, Nx: 30.0, Ps4: 30.0, Android: 30.0, Linux: 30.0 } in FC26, Madden26.<br/>
		/// </remarks>
		IPlatformScalableFloat TouchpadSensitivity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XenonGamepadDeadZoneCenter: 'Float32' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 0.22 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float XenonGamepadDeadZoneCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XenonGamepadDeadZoneAxis: 'Float32' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 0.15 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float XenonGamepadDeadZoneAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XenonGamepadDeadZoneOffsetAxis: 'Float32' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 0.5 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float XenonGamepadDeadZoneOffsetAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PS3GamepadDeadZoneCenter: 'Float32' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 0.22 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float PS3GamepadDeadZoneCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PS3GamepadDeadZoneAxis: 'Float32' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 0.15 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float PS3GamepadDeadZoneAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PS3GamepadDeadZoneOffsetAxis: 'Float32' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 0.5 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float PS3GamepadDeadZoneOffsetAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PCGamepadDeadZoneCenter: 'Float32' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 0.22 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float PCGamepadDeadZoneCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PCGamepadDeadZoneAxis: 'Float32' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 0.15 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float PCGamepadDeadZoneAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PCGamepadDeadZoneOffsetAxis: 'Float32' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 0.5 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float PCGamepadDeadZoneOffsetAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen4aGamepadDeadZoneCenter: 'Float32' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 0.22 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float Gen4aGamepadDeadZoneCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen4aGamepadDeadZoneAxis: 'Float32' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 0.15 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float Gen4aGamepadDeadZoneAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen4aGamepadDeadZoneOffsetAxis: 'Float32' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 0.5 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float Gen4aGamepadDeadZoneOffsetAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen4bGamepadDeadZoneCenter: 'Float32' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 0.22 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float Gen4bGamepadDeadZoneCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen4bGamepadDeadZoneAxis: 'Float32' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 0.15 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float Gen4bGamepadDeadZoneAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen4bGamepadDeadZoneOffsetAxis: 'Float32' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 0.5 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float Gen4bGamepadDeadZoneOffsetAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PCJoystickDeadZoneCenter: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.1 in Incom.<br/>
		/// </remarks>
		float PCJoystickDeadZoneCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PCJoystickDeadZoneAxis: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.15 in Incom.<br/>
		/// </remarks>
		float PCJoystickDeadZoneAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PCJoystickDeadZoneOffsetAxis: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.5 in Incom.<br/>
		/// </remarks>
		float PCJoystickDeadZoneOffsetAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen4aJoystickDeadZoneCenter: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.1 in Incom.<br/>
		/// </remarks>
		float Gen4aJoystickDeadZoneCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen4aJoystickDeadZoneAxis: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.15 in Incom.<br/>
		/// </remarks>
		float Gen4aJoystickDeadZoneAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen4aJoystickDeadZoneOffsetAxis: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.5 in Incom.<br/>
		/// </remarks>
		float Gen4aJoystickDeadZoneOffsetAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen4bJoystickDeadZoneCenter: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.1 in Incom.<br/>
		/// </remarks>
		float Gen4bJoystickDeadZoneCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen4bJoystickDeadZoneAxis: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.15 in Incom.<br/>
		/// </remarks>
		float Gen4bJoystickDeadZoneAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen4bJoystickDeadZoneOffsetAxis: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.5 in Incom.<br/>
		/// </remarks>
		float Gen4bJoystickDeadZoneOffsetAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThreadPollFrequency: 'UInt32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 250 in Incom, Walrus.<br/>
		/// </remarks>
		uint ThreadPollFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OculusUseGamePadSystem: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool OculusUseGamePadSystem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseMouseSystem: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool UseMouseSystem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThreadEnable: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool ThreadEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GamepadDeadZoneCenterLeft: 'PlatformScalableFloat' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Ios: 0.22, Nx: 0.22, Default: 0.22, Stadia: 0.22, Android: 0.22, Ps5: 0.22, Xbsx: 0.22, Osx: 0.22, Ps4: 0.22, Linux: 0.22, Xb1: 0.22 } in Morrison.<br/>
		/// </remarks>
		IPlatformScalableFloat GamepadDeadZoneCenterLeft
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GamepadDeadZoneCenterRight: 'PlatformScalableFloat' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Ios: 0.22, Nx: 0.22, Default: 0.22, Stadia: 0.22, Android: 0.22, Ps5: 0.22, Xbsx: 0.22, Osx: 0.22, Ps4: 0.22, Linux: 0.22, Xb1: 0.22 } in Morrison.<br/>
		/// </remarks>
		IPlatformScalableFloat GamepadDeadZoneCenterRight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseScrollSensitivitySliderRange: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.1 in Morrison.<br/>
		/// </remarks>
		float MouseScrollSensitivitySliderRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseScrollSensitivityMin: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.01 in Morrison.<br/>
		/// </remarks>
		float MouseScrollSensitivityMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseScrollSensitivityFactor: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 2.0 in Morrison.<br/>
		/// </remarks>
		float MouseScrollSensitivityFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseScrollSensitivityPower: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Morrison.<br/>
		/// </remarks>
		float MouseScrollSensitivityPower
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnalogToDigitalEpsilon: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.1 in Morrison.<br/>
		/// </remarks>
		float AnalogToDigitalEpsilon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PCRumbleHighModifier: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float PCRumbleHighModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen4bRumbleLowModifier: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float Gen4bRumbleLowModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen4bRumbleHighModifier: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float Gen4bRumbleHighModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen4aRumbleHighModifier: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float Gen4aRumbleHighModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PCRumbleLowModifier: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float PCRumbleLowModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen4aRumbleLowModifier: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float Gen4aRumbleLowModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseAndKeyboardPairedToPrimaryGamepad: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool MouseAndKeyboardPairedToPrimaryGamepad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePcGamePadInput: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: true in Walrus.<br/>
		/// </remarks>
		bool UsePcGamePadInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
