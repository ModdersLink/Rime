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
	/// RetriggerNodeData, declared in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IRetriggerNodeData :
		IAudioGraphNodeData
	{
		/// <summary>
		/// The type of RetriggerNodeData.RetriggerGroups, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IRetriggerGroup?&gt;: 'RetriggerGroup[]' from DAI, NFS12, PVZGW1.<br/>
		/// IList&lt;IRetriggerEntry?&gt;: 'RetriggerEntry[]' from Havana, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		public union RetriggerGroupsUnion(IList<IRetriggerGroup?>, IList<IRetriggerEntry?>);

		/// <remarks>
		/// TriggerIn: 'AudioGraphNodePort' in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in DAI, Havana, PVZGW1, PVZGW2, none in NFS12, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort TriggerIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stop: 'AudioGraphNodePort' in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in DAI, Havana, PVZGW1, PVZGW2, none in NFS12, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort Stop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Interval: 'AudioGraphNodePort' in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in DAI, Havana, PVZGW1, PVZGW2, none in NFS12, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort Interval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntervalVariation: 'AudioGraphNodePort' in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in DAI, Havana, PVZGW1, PVZGW2, none in NFS12, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort IntervalVariation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Repeat: 'AudioGraphNodePort' in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in DAI, Havana, PVZGW1, PVZGW2, none in NFS12, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort Repeat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepeatVariation: 'AudioGraphNodePort' in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in DAI, Havana, PVZGW1, PVZGW2, none in NFS12, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort RepeatVariation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RetriggerGroups: 'RetriggerGroup[]' in DAI, NFS12, PVZGW1, 'RetriggerEntry[]' in Havana, PVZGW2, PVZGW3.<br/>
		/// Flags: none in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		RetriggerGroupsUnion RetriggerGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Playback: 'RetriggerPlayback' in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, PVZGW1, PVZGW2, PVZGW3, none in NFS12.<br/>
		/// Default: 0 in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		RetriggerPlayback Playback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImmediateStart: 'Boolean' in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: false in DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool ImmediateStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
