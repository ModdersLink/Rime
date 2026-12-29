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
	/// BWAudioEnvelopeNodeData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IBWAudioEnvelopeNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// X: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort X
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnvelopeIn: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort EnvelopeIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Y: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Y
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Region: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Region
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Envelope: 'BWAudioEnvelope' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Points: null } in Contact.<br/>
		/// </remarks>
		IBWAudioEnvelope Envelope
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnvelopeAsset: 'BWAudioEnvelopeAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWAudioEnvelopeAsset? EnvelopeAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
