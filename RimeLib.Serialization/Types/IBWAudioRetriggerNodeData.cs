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
	/// BWAudioRetriggerNodeData, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface IBWAudioRetriggerNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// RetriggerGroups: 'RetriggerGroup[]' in Beyond, Contact, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IList<IRetriggerGroup?> RetriggerGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntervalVariation: 'AudioGraphNodePort' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort IntervalVariation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerIn: 'AudioGraphNodePort' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort TriggerIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Repeat: 'AudioGraphNodePort' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, Morrison.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Beyond, Morrison, { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Repeat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stop: 'AudioGraphNodePort' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort Stop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Interval: 'AudioGraphNodePort' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort Interval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepeatVariation: 'AudioGraphNodePort' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort RepeatVariation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Playback: 'RetriggerPlayback' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		RetriggerPlayback Playback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImmediateStart: 'Boolean' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: false in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		bool ImmediateStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
