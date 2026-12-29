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
	/// MultiTapParamDelayNodeData, declared in Havana, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, NFS12.<br/>
	/// </remarks>
	public interface IMultiTapParamDelayNodeData :
		IAudioGraphNodeData
	{
		/// <summary>
		/// The type of MultiTapParamDelayNodeData.Taps, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IMultiTapParamDelayEntry?&gt;: 'MultiTapParamDelayEntry[]' from Havana.<br/>
		/// IList&lt;IMultiTapParamDelayGroup?&gt;: 'MultiTapParamDelayGroup[]' from NFS12.<br/>
		/// </remarks>
		public union TapsUnion(IList<IMultiTapParamDelayEntry?>, IList<IMultiTapParamDelayGroup?>);

		/// <remarks>
		/// In: 'AudioGraphNodePort' in Havana, NFS12.<br/>
		/// Flags: Blittable in Havana, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana, NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Average: 'AudioGraphNodePort' in Havana, NFS12.<br/>
		/// Flags: Blittable in Havana, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana, NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort Average
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Max: 'AudioGraphNodePort' in Havana, NFS12.<br/>
		/// Flags: Blittable in Havana, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana, NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort Max
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Min: 'AudioGraphNodePort' in Havana, NFS12.<br/>
		/// Flags: Blittable in Havana, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana, NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort Min
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Taps: 'MultiTapParamDelayEntry[]' in Havana, 'MultiTapParamDelayGroup[]' in NFS12.<br/>
		/// Flags: none in Havana, NFS12.<br/>
		/// </remarks>
		TapsUnion Taps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultValue: 'Float32' in Havana, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, NFS12.<br/>
		/// Default: 0.0 in Havana, NFS12.<br/>
		/// </remarks>
		float DefaultValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDelayIndex: 'Int32' in Havana, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, NFS12.<br/>
		/// Default: 10 in Havana, NFS12.<br/>
		/// </remarks>
		int MaxDelayIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
