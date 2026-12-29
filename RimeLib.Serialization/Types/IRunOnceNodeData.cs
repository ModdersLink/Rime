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
	/// RunOnceNodeData, declared in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IRunOnceNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// In: 'AudioGraphNodePort' in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort In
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
		/// Out: 'AudioGraphNodePort' in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartClosed: 'Boolean' in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool StartClosed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
