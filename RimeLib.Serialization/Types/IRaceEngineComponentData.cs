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
	/// RaceEngineComponentData, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// </remarks>
	public interface IRaceEngineComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Config: 'EngineConfigData' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IEngineConfigData? Config
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngineSound: 'SoundAsset' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		ISoundAsset? EngineSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceSoundEffect: 'SoundAsset' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		ISoundAsset? SurfaceSoundEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseFirstPersonSounds: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: false in Jupiter.<br/>
		/// </remarks>
		bool UseFirstPersonSounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
