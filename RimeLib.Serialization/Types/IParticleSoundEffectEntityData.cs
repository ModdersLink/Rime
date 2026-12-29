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
	/// ParticleSoundEffectEntityData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IParticleSoundEffectEntityData :
		IEffectEntityData
	{
		/// <remarks>
		/// EmitterGuid: 'Guid' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in DAI.<br/>
		/// </remarks>
		Guid EmitterGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnSound: 'SoundAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISoundAsset? SpawnSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeathSound: 'SoundAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISoundAsset? DeathSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxParticlesWithSound: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1 in DAI.<br/>
		/// </remarks>
		uint MaxParticlesWithSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoundWillFollowParticle: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool SoundWillFollowParticle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
