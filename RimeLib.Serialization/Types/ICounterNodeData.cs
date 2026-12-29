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
	/// CounterNodeData, declared in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICounterNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Increment: 'AudioGraphNodePort' in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Increment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasChanged: 'AudioGraphNodePort' in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort HasChanged
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Decrement: 'AudioGraphNodePort' in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Decrement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Reset: 'AudioGraphNodePort' in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Reset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputValue: 'AudioGraphNodePort' in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort OutputValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CountStep: 'Float32' in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 1.0 in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float CountStep
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartValue: 'Float32' in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float StartValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
