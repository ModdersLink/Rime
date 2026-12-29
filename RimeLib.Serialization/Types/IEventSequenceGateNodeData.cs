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
	/// EventSequenceGateNodeData, declared in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
	/// </remarks>
	public interface IEventSequenceGateNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Output: 'EventSequenceGateEntry[]' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// </remarks>
		IList<IEventSequenceGateEntry?> Output
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnFail: 'AudioGraphNodePort' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Havana, Jupiter, Morrison, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort OnFail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Reset: 'AudioGraphNodePort' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Havana, Jupiter, Morrison, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Reset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnComplete: 'AudioGraphNodePort' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Havana, Jupiter, Morrison, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort OnComplete
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventSequenceOrderMode: 'EventSequenceOrderMode' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Havana, Jupiter, Morrison, Roboto, none in NFS12.<br/>
		/// Default: 0 in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// </remarks>
		EventSequenceOrderMode EventSequenceOrderMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
