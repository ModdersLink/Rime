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
	/// PamPadRumbleNodeData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamPadRumbleNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// RumbleHigh: 'AudioGraphNodePort' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Pamplona.<br/>
		/// </remarks>
		IAudioGraphNodePort RumbleHigh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RumbleLow: 'AudioGraphNodePort' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Pamplona.<br/>
		/// </remarks>
		IAudioGraphNodePort RumbleLow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
