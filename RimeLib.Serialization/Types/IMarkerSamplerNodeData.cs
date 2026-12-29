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
	/// MarkerSamplerNodeData, declared in Beyond, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IMarkerSamplerNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Plugins: 'MarkerSamplerPlugins[]' in Beyond, Glacier, Kingston.<br/>
		/// Flags: none in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IList<IMarkerSamplerPlugins> Plugins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchSource: 'AudioGraphNodeData' in Beyond, Glacier, Kingston.<br/>
		/// Flags: none in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodeData? PitchSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Wave: 'SoundWaveAssetBase' in Beyond, Glacier, Kingston.<br/>
		/// Flags: none in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		ISoundWaveAssetBase? Wave
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToMarker: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort TimeToMarker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalWave: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort ExternalWave
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Selection: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Selection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Output: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Output
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Finished: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Finished
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pitch: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Pitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Trigger: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Trigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Amplitude: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Amplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Release: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Release
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Marker: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Marker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Looping: 'Boolean' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		bool Looping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TolerateNullSelection: 'Boolean' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		bool TolerateNullSelection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
