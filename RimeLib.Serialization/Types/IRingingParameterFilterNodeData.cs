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
	/// RingingParameterFilterNodeData, declared in Excalibur, Glacier, Kingston, Morrison, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Glacier, Kingston, Morrison, Roboto.<br/>
	/// </remarks>
	public interface IRingingParameterFilterNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Depth: 'AudioGraphNodePort' in Excalibur, Glacier, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Glacier, Kingston, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Morrison, Roboto, { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Depth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'AudioGraphNodePort' in Excalibur, Glacier, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Glacier, Kingston, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Morrison, Roboto, { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Excalibur, Glacier, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Glacier, Kingston, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Glacier, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rate: 'AudioGraphNodePort' in Excalibur, Glacier, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Glacier, Kingston, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Morrison, Roboto, { UnconnectedValue: 10.0, ValueIndex: 0, IsConnected: false } in Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Rate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
