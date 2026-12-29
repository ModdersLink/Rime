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
	/// NanCheckNodeData, declared in Beyond, Casablanca, Glacier, Incom, Kingston, Morrison, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Glacier, Incom, Kingston, Morrison, Walrus.<br/>
	/// </remarks>
	public interface INanCheckNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// NameNonMeta: 'CString' in Beyond, Casablanca, Glacier, Incom, Kingston, Morrison, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, Walrus, none in Glacier.<br/>
		/// Default: "" in Beyond, Casablanca, Glacier, Incom, Kingston, Morrison, Walrus.<br/>
		/// </remarks>
		string NameNonMeta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'AudioGraphNodePort' in Beyond, Casablanca, Glacier, Incom, Kingston, Morrison, Walrus.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston, Morrison, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Glacier, Incom, Kingston, Morrison, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Beyond, Casablanca, Glacier, Incom, Kingston, Morrison, Walrus.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston, Morrison, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Glacier, Incom, Kingston, Morrison, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NanCheckPlugin: 'SoundGraphPluginRef' in Beyond, Casablanca, Glacier, Incom, Kingston, Morrison, Walrus.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston, Morrison, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Beyond, Glacier, Kingston, { IsValid: false, VoiceIndex: 0, PluginIndex: 0 } in Casablanca, Incom, Walrus, { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Morrison.<br/>
		/// </remarks>
		ISoundGraphPluginRef NanCheckPlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunInRetail: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool RunInRetail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
