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
	/// CompressorBlendNodeData, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface ICompressorBlendNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Blend: 'AudioGraphNodePort' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Jupiter.<br/>
		/// </remarks>
		IAudioGraphNodePort Blend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Settings1: 'CompressorBlendSettings' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { Threshold: 0.0, Ratio: 1.0, Attack: 0.01, Release: 0.1, Gain: 0.0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		ICompressorBlendSettings Settings1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Settings2: 'CompressorBlendSettings' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { Threshold: 0.0, Ratio: 1.0, Attack: 0.01, Release: 0.1, Gain: 0.0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		ICompressorBlendSettings Settings2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sidechain: 'Float32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 0.0 in Genesis, Jupiter.<br/>
		/// </remarks>
		float Sidechain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Threshold: 'AudioGraphNodePort' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Jupiter.<br/>
		/// </remarks>
		IAudioGraphNodePort Threshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ratio: 'AudioGraphNodePort' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Jupiter.<br/>
		/// </remarks>
		IAudioGraphNodePort Ratio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackTime: 'AudioGraphNodePort' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Jupiter.<br/>
		/// </remarks>
		IAudioGraphNodePort AttackTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReleaseTime: 'AudioGraphNodePort' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Jupiter.<br/>
		/// </remarks>
		IAudioGraphNodePort ReleaseTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSidechain: 'AudioGraphNodePort' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Jupiter.<br/>
		/// </remarks>
		IAudioGraphNodePort UseSidechain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gain: 'AudioGraphNodePort' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Jupiter.<br/>
		/// </remarks>
		IAudioGraphNodePort Gain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
