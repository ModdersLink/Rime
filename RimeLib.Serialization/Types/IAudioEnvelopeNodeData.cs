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
	/// AudioEnvelopeNodeData, declared in Beyond, Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IAudioEnvelopeNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Envelope: 'AudioEnvelope' in Beyond, Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { Points: null, DefaultCurveType: 0 } in Beyond, Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAudioEnvelope Envelope
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnvelopeAsset: 'AudioEnvelopeAsset' in Beyond, Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAudioEnvelopeAsset? EnvelopeAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Y: 'AudioGraphNodePort' in Beyond, Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston, Pamplona, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston, { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAudioGraphNodePort Y
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// X: 'AudioGraphNodePort' in Beyond, Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston, Pamplona, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAudioGraphNodePort X
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnvelopeIn: 'AudioGraphNodePort' in Beyond, Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston, Pamplona, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAudioGraphNodePort EnvelopeIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Region: 'AudioGraphNodePort' in Beyond, Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston, Pamplona, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston, { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAudioGraphNodePort Region
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
