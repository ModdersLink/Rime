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
	/// SystemInformationNodeData, declared in Beyond, Casablanca, Excalibur, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Excalibur, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ISystemInformationNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// ChannelCount: 'AudioGraphNodePort' in Beyond, Casablanca, Excalibur, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Glacier, Kingston, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Excalibur, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort ChannelCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsHeadphones: 'AudioGraphNodePort' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur.<br/>
		/// </remarks>
		IAudioGraphNodePort IsHeadphones
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
