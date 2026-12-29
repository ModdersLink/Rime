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
	/// InputWavesGroup, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IInputWavesGroup :
		IAudioGraphNodePortGroup
	{
		/// <summary>
		/// The type of InputWavesGroup.DefaultWave, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundWaveAsset?: 'SoundWaveAsset' from Casablanca.<br/>
		/// ISoundWaveAssetBase?: 'SoundWaveAssetBase' from Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		public union DefaultWaveUnion(ISoundWaveAsset?, ISoundWaveAssetBase?);

		/// <remarks>
		/// DefaultWave: 'SoundWaveAsset' in Casablanca, 'SoundWaveAssetBase' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		DefaultWaveUnion DefaultWave
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Wave: 'AudioGraphNodePort' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Wave
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
