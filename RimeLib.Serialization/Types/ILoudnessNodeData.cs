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
	/// LoudnessNodeData, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ILoudnessNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// TraceLabel: 'CString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, Roboto, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "Loudness" in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, "" in Casablanca, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		string TraceLabel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'AudioGraphNodePort' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in Casablanca, Incom, Roboto, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Incom, Kingston, Morrison, Roboto, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Reset: 'AudioGraphNodePort' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in Casablanca, Incom, Roboto, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Incom, Kingston, Morrison, Roboto, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Reset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Momentary: 'AudioGraphNodePort' in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in Casablanca, Incom, Roboto, Walrus.<br/>
		/// Default: { UnconnectedValue: -70.0, ValueIndex: 0, IsConnected: false } in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Momentary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in Casablanca, Incom, Roboto, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Incom, Kingston, Morrison, Roboto, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Integrated: 'AudioGraphNodePort' in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in Casablanca, Incom, Roboto, Walrus.<br/>
		/// Default: { UnconnectedValue: -70.0, ValueIndex: 0, IsConnected: false } in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Integrated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntegrationTime: 'Float32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 10.0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Incom, Kingston, Morrison, Roboto, Walrus.<br/>
		/// </remarks>
		float IntegrationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Plugin: 'SoundGraphPluginRef' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in Casablanca, Incom, Roboto, Walrus.<br/>
		/// Default: { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Beyond, Excalibur, FC26, Glacier, Kingston, { IsValid: false, VoiceIndex: 0, PluginIndex: 0 } in Casablanca, Incom, Walrus, { IsValid: false, _field_0x2b32ff5e: 0, _field_0x5b83ecb2: 0 } in Dingo, { VoiceIndex: 0, IsValid: false, PluginIndex: 0 } in Dingo_1.0.32.5, { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Morrison, Roboto.<br/>
		/// </remarks>
		ISoundGraphPluginRef Plugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableClamp: 'Boolean' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Incom, Kingston, Morrison, Roboto, Walrus.<br/>
		/// </remarks>
		bool EnableClamp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Trace: 'Boolean' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Incom, Kingston, Morrison, Roboto, Walrus.<br/>
		/// </remarks>
		bool Trace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6e26ea4d: 'AudioGraphNodePort' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { UnconnectedValue: -70.0, ValueIndex: 0, IsConnected: false } in Dingo.<br/>
		/// </remarks>
		IAudioGraphNodePort _field_0x6e26ea4d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x58d783bc: 'AudioGraphNodePort' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { UnconnectedValue: -70.0, ValueIndex: 0, IsConnected: false } in Dingo.<br/>
		/// </remarks>
		IAudioGraphNodePort _field_0x58d783bc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
