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
	/// WheelSurfaceWaveData, declared in Casablanca, Kingston, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Kingston, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IWheelSurfaceWaveData
	{
		/// <summary>
		/// The type of WheelSurfaceWaveData.EnterOneShot, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundWaveAsset?: 'SoundWaveAsset' from Casablanca, Tunguska.<br/>
		/// ISoundWaveAssetBase?: 'SoundWaveAssetBase' from Kingston, Walrus.<br/>
		/// </remarks>
		public union EnterOneShotUnion(ISoundWaveAsset?, ISoundWaveAssetBase?);

		/// <summary>
		/// The type of WheelSurfaceWaveData.SlowLoop, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundWaveAsset?: 'SoundWaveAsset' from Casablanca, Tunguska.<br/>
		/// ISoundWaveAssetBase?: 'SoundWaveAssetBase' from Kingston, Walrus.<br/>
		/// </remarks>
		public union SlowLoopUnion(ISoundWaveAsset?, ISoundWaveAssetBase?);

		/// <summary>
		/// The type of WheelSurfaceWaveData.MediumLoop, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundWaveAsset?: 'SoundWaveAsset' from Casablanca, Tunguska.<br/>
		/// ISoundWaveAssetBase?: 'SoundWaveAssetBase' from Kingston, Walrus.<br/>
		/// </remarks>
		public union MediumLoopUnion(ISoundWaveAsset?, ISoundWaveAssetBase?);

		/// <summary>
		/// The type of WheelSurfaceWaveData.FastLoop, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundWaveAsset?: 'SoundWaveAsset' from Casablanca, Tunguska.<br/>
		/// ISoundWaveAssetBase?: 'SoundWaveAssetBase' from Kingston, Walrus.<br/>
		/// </remarks>
		public union FastLoopUnion(ISoundWaveAsset?, ISoundWaveAssetBase?);

		/// <summary>
		/// The type of WheelSurfaceWaveData.WheelSpinLoop, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundWaveAsset?: 'SoundWaveAsset' from Casablanca, Tunguska.<br/>
		/// ISoundWaveAssetBase?: 'SoundWaveAssetBase' from Kingston, Walrus.<br/>
		/// </remarks>
		public union WheelSpinLoopUnion(ISoundWaveAsset?, ISoundWaveAssetBase?);

		/// <summary>
		/// The type of WheelSurfaceWaveData.DriftLoop, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundWaveAsset?: 'SoundWaveAsset' from Casablanca, Tunguska.<br/>
		/// ISoundWaveAssetBase?: 'SoundWaveAssetBase' from Kingston, Walrus.<br/>
		/// </remarks>
		public union DriftLoopUnion(ISoundWaveAsset?, ISoundWaveAssetBase?);

		/// <remarks>
		/// EnterOneShot: 'SoundWaveAsset' in Casablanca, Tunguska, 'SoundWaveAssetBase' in Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		EnterOneShotUnion EnterOneShot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlowLoop: 'SoundWaveAsset' in Casablanca, Tunguska, 'SoundWaveAssetBase' in Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		SlowLoopUnion SlowLoop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MediumLoop: 'SoundWaveAsset' in Casablanca, Tunguska, 'SoundWaveAssetBase' in Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		MediumLoopUnion MediumLoop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FastLoop: 'SoundWaveAsset' in Casablanca, Tunguska, 'SoundWaveAssetBase' in Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		FastLoopUnion FastLoop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WheelSpinLoop: 'SoundWaveAsset' in Casablanca, Tunguska, 'SoundWaveAssetBase' in Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		WheelSpinLoopUnion WheelSpinLoop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DriftLoop: 'SoundWaveAsset' in Casablanca, Tunguska, 'SoundWaveAssetBase' in Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		DriftLoopUnion DriftLoop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceAmplitude: 'Float32' in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float SurfaceAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
