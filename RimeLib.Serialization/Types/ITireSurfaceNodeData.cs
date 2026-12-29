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
	/// TireSurfaceNodeData, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// </remarks>
	public interface ITireSurfaceNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Surfaces: 'TireSurfaceGroup[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<ITireSurfaceGroup?> Surfaces
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Start: 'AudioGraphNodePort' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Jupiter.<br/>
		/// </remarks>
		IAudioGraphNodePort Start
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stop: 'AudioGraphNodePort' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Jupiter.<br/>
		/// </remarks>
		IAudioGraphNodePort Stop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LatSlip: 'AudioGraphNodePort' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Jupiter.<br/>
		/// </remarks>
		IAudioGraphNodePort LatSlip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LongSlip: 'AudioGraphNodePort' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Jupiter.<br/>
		/// </remarks>
		IAudioGraphNodePort LongSlip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Velocity: 'AudioGraphNodePort' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Jupiter.<br/>
		/// </remarks>
		IAudioGraphNodePort Velocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pitch: 'AudioGraphNodePort' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Jupiter.<br/>
		/// </remarks>
		IAudioGraphNodePort Pitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialGridID: 'AudioGraphNodePort' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Jupiter.<br/>
		/// </remarks>
		IAudioGraphNodePort MaterialGridID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Plugin: 'SoundGraphPluginRef' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { IsValid: false, VoiceIndex: 0, PluginIndex: 0 } in Jupiter.<br/>
		/// </remarks>
		ISoundGraphPluginRef Plugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
