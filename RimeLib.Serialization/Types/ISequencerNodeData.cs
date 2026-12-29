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
	/// SequencerNodeData, declared in Casablanca, Excalibur, Genesis, Glacier, Havana, Jupiter, Kingston, Morrison, NFS12, PVZGW2, PVZGW3, Roboto, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Excalibur, Genesis, Glacier, Havana, Jupiter, Kingston, Morrison, NFS12, PVZGW2, PVZGW3, Roboto, Walrus.<br/>
	/// </remarks>
	public interface ISequencerNodeData :
		IAudioGraphNodeData
	{
		/// <summary>
		/// The type of SequencerNodeData.TimeMode, which differs between games.
		/// </summary>
		/// <remarks>
		/// TimeMode: 'TimeMode' from Casablanca, Genesis, Glacier, Havana, Jupiter, Kingston, NFS12, PVZGW2, PVZGW3, Walrus.<br/>
		/// SequencerNodeTimeMode: 'SequencerNodeTimeMode' from Excalibur, Morrison, Roboto.<br/>
		/// </remarks>
		public union TimeModeUnion(TimeMode, SequencerNodeTimeMode);

		/// <remarks>
		/// Start: 'AudioGraphNodePort' in Casablanca, Excalibur, Genesis, Glacier, Havana, Jupiter, Kingston, Morrison, NFS12, PVZGW2, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, PVZGW3, Roboto, Walrus, Blittable in Excalibur, Genesis, Glacier, Havana, Jupiter, Kingston, Morrison, PVZGW2, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Excalibur, Genesis, Glacier, Havana, Jupiter, Kingston, Morrison, NFS12, PVZGW2, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Start
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stop: 'AudioGraphNodePort' in Casablanca, Excalibur, Genesis, Glacier, Havana, Jupiter, Kingston, Morrison, NFS12, PVZGW2, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, PVZGW3, Roboto, Walrus, Blittable in Excalibur, Genesis, Glacier, Havana, Jupiter, Kingston, Morrison, PVZGW2, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Excalibur, Genesis, Glacier, Havana, Jupiter, Kingston, Morrison, NFS12, PVZGW2, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Stop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Time: 'AudioGraphNodePort' in Casablanca, Excalibur, Genesis, Glacier, Havana, Jupiter, Kingston, Morrison, NFS12, PVZGW2, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, PVZGW3, Roboto, Walrus, Blittable in Excalibur, Genesis, Glacier, Havana, Jupiter, Kingston, Morrison, PVZGW2, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, PVZGW2, PVZGW3, Roboto, Walrus, { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnStarted: 'AudioGraphNodePort' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Walrus, Blittable in Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort OnStarted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnStopped: 'AudioGraphNodePort' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Walrus, Blittable in Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort OnStopped
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Walrus, Blittable in Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Delay: 'AudioGraphNodePort' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Walrus, Blittable in Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Delay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeMode: 'TimeMode' in Casablanca, Genesis, Glacier, Havana, Jupiter, Kingston, NFS12, PVZGW2, PVZGW3, Walrus, 'SequencerNodeTimeMode' in Excalibur, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Genesis, Havana, Jupiter, Kingston, Morrison, PVZGW2, PVZGW3, Roboto, Walrus, Blittable in Glacier, none in NFS12.<br/>
		/// Default: 1 in Casablanca, Glacier, Kingston, Walrus, 0 in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, PVZGW2, PVZGW3, Roboto.<br/>
		/// </remarks>
		TimeModeUnion TimeMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Output: 'SequencerEntry[]' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, PVZGW2, PVZGW3, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, PVZGW2, PVZGW3, Roboto.<br/>
		/// </remarks>
		IList<ISequencerEntry?> Output
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableOutput: 'AudioGraphNodePort' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, PVZGW2, PVZGW3, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Havana, Jupiter, Morrison, PVZGW2, none in NFS12, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, PVZGW2, PVZGW3, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort EnableOutput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Probability: 'AudioGraphNodePort' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, PVZGW2, PVZGW3, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Havana, Jupiter, Morrison, PVZGW2, none in NFS12, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, PVZGW2, PVZGW3, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Probability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
