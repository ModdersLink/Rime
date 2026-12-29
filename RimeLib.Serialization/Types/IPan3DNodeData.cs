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
	/// Pan3DNodeData, declared in Genesis, Havana, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Havana, Jupiter, NFS12, Roboto.<br/>
	/// </remarks>
	public interface IPan3DNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// In: 'AudioGraphNodePort' in Genesis, Havana, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Havana, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Genesis, Havana, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Havana, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Reset: 'AudioGraphNodePort' in Genesis, Havana, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Havana, Jupiter, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Reset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Azimuth: 'AudioGraphNodePort' in Genesis, Havana, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Havana, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Azimuth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Delay: 'AudioGraphNodePort' in Genesis, Havana, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Havana, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Delay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MainLevel: 'AudioGraphNodePort' in Genesis, Havana, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Havana, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort MainLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'AudioGraphNodePort' in Genesis, Havana, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Havana, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Plugin: 'SoundGraphPluginRef' in Genesis, Havana, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { IsValid: false, VoiceIndex: 0, PluginIndex: 0 } in Genesis, Havana, Jupiter, NFS12, { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Roboto.<br/>
		/// </remarks>
		ISoundGraphPluginRef Plugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputChannelCount: 'Pan3dOutputChannelCount' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 2 in Havana.<br/>
		/// </remarks>
		Pan3dOutputChannelCount OutputChannelCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrontAngle: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 30.0 in Havana.<br/>
		/// </remarks>
		float FrontAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RearAngle: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 110.0 in Havana.<br/>
		/// </remarks>
		float RearAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDelay: 'Float32' in Havana, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, NFS12.<br/>
		/// Default: 0.2 in Havana, 0.25 in NFS12.<br/>
		/// </remarks>
		float MaxDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowShelf: 'AudioGraphNodePort' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort LowShelf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowPassCutoffFrequency: 'AudioGraphNodePort' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort LowPassCutoffFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
