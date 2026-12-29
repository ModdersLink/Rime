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
	/// ControllerOutputNodeData, declared in Casablanca, Contact, Incom, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IControllerOutputNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// In: 'AudioGraphNodePort' in Casablanca, Contact, Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, Blittable in Contact, Talladega.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Contact, Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Connected: 'AudioGraphNodePort' in Casablanca, Contact, Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, Blittable in Contact, Talladega.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Contact, Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Connected
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Disconnected: 'AudioGraphNodePort' in Casablanca, Contact, Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, Blittable in Contact, Talladega.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Contact, Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Disconnected
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Plugin: 'SoundGraphPluginRef' in Casablanca, Contact, Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, Blittable in Contact, Talladega.<br/>
		/// Default: { IsValid: false, VoiceIndex: 0, PluginIndex: 0 } in Casablanca, Contact, Incom, PVZGW3, Walrus, { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Roboto, { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Talladega.<br/>
		/// </remarks>
		ISoundGraphPluginRef Plugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
