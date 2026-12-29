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
	/// SaturationNodeData, declared in Beyond, Casablanca, Contact, Glacier, Incom, Kingston, Morrison, NFS12, Pamplona, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Glacier, Incom, Kingston, Morrison, NFS12, Pamplona, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface ISaturationNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Beyond, Casablanca, Contact, Glacier, Incom, Kingston, Morrison, NFS12, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable in Beyond, Contact, Glacier, Kingston, Morrison, Pamplona, Tunguska, Blittable | Homogeneous in Casablanca, Incom, Walrus, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Contact, Glacier, Incom, Kingston, Morrison, NFS12, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'AudioGraphNodePort' in Beyond, Casablanca, Contact, Glacier, Incom, Kingston, Morrison, NFS12, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable in Beyond, Contact, Glacier, Kingston, Morrison, Pamplona, Tunguska, Blittable | Homogeneous in Casablanca, Incom, Walrus, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Contact, Glacier, Incom, Kingston, Morrison, NFS12, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Level: 'AudioGraphNodePort' in Beyond, Casablanca, Contact, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable in Beyond, Contact, Glacier, Kingston, Morrison, Pamplona, Tunguska, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston, Morrison, { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Level
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gain: 'AudioGraphNodePort' in Beyond, Casablanca, Contact, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable in Beyond, Contact, Glacier, Kingston, Morrison, Pamplona, Tunguska, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Contact, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Gain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DCBias: 'AudioGraphNodePort' in Beyond, Casablanca, Contact, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable in Beyond, Contact, Glacier, Kingston, Morrison, Pamplona, Tunguska, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Contact, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort DCBias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mix: 'AudioGraphNodePort' in Beyond, Casablanca, Contact, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable in Beyond, Contact, Glacier, Kingston, Morrison, Pamplona, Tunguska, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston, Morrison, { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Mix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SaturationType: 'SaturationTypes' in Beyond, Casablanca, Contact, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Casablanca, Contact, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		SaturationTypes SaturationType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SaturationPlugin: 'SoundGraphPluginRef' in Beyond, Casablanca, Contact, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable in Beyond, Contact, Glacier, Kingston, Morrison, Pamplona, Tunguska, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Beyond, Glacier, Kingston, { IsValid: false, VoiceIndex: 0, PluginIndex: 0 } in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Morrison.<br/>
		/// </remarks>
		ISoundGraphPluginRef SaturationPlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Distortion: 'AudioGraphNodePort' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort Distortion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValveType: 'AudioGraphNodePort' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort ValveType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Plugin: 'SoundGraphPluginRef' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { IsValid: false, VoiceIndex: 0, PluginIndex: 0 } in NFS12.<br/>
		/// </remarks>
		ISoundGraphPluginRef Plugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
