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
	/// RangedValueNodeData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IRangedValueNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Value: 'AudioGraphNodePort' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Output: 'AudioGraphNodePort' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort Output
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinValue: 'AudioGraphNodePort' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort MinValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutOfRangeValue: 'AudioGraphNodePort' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort OutOfRangeValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ranges: 'RangeEntry[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IRangeEntry?> Ranges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
