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
	/// OscilloscopeNodeData, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
	/// </remarks>
	public interface IOscilloscopeNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// MonitorNode: 'MonitorNodeData' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// </remarks>
		IMonitorNodeData? MonitorNode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'AudioGraphNodePort' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in Casablanca, PVZGW3.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SamplesPerTimeDivision: 'AudioGraphNodePort' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in Casablanca, PVZGW3.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// </remarks>
		IAudioGraphNodePort SamplesPerTimeDivision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerChannel: 'Int32' in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Kingston, Madden25, Morrison, PVZGW3, Talladega, Blittable in Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// Default: -1 in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// </remarks>
		int TriggerChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerLevel: 'Float32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Kingston, Madden25, Morrison, PVZGW3, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// </remarks>
		float TriggerLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayChannel: 'Int32' in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Kingston, Madden25, Morrison, PVZGW3, Talladega, Blittable in Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// Default: -1 in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// </remarks>
		int DisplayChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OscilloscopePlugin: 'SoundGraphPluginRef' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in Casablanca, PVZGW3.<br/>
		/// Default: { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Beyond, Excalibur, Glacier, Kingston, Madden25, Madden26, Talladega, { IsValid: false, VoiceIndex: 0, PluginIndex: 0 } in Casablanca, PVZGW3, { IsValid: false, _field_0x2b32ff5e: 0, _field_0x5b83ecb2: 0 } in Dingo, { VoiceIndex: 0, IsValid: false, PluginIndex: 0 } in Dingo_1.0.32.5, { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Morrison.<br/>
		/// </remarks>
		ISoundGraphPluginRef OscilloscopePlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa9a0b017: 'Int32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: -1 in Dingo.<br/>
		/// </remarks>
		int _field_0xa9a0b017
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7376713f: 'Int32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: -1 in Dingo.<br/>
		/// </remarks>
		int _field_0x7376713f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
