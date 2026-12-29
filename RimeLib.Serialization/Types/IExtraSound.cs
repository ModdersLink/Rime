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
	/// ExtraSound, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IExtraSound
	{
		/// <summary>
		/// The type of ExtraSound.Sound, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundAsset?: 'SoundAsset' from Casablanca.<br/>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Glacier, Kingston.<br/>
		/// </remarks>
		public union SoundUnion(ISoundAsset?, ILegacyBaseSoundAsset?);

		/// <summary>
		/// The type of ExtraSound.BigWorld, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBigWorldSettingsAsset?: 'BigWorldSettingsAsset' from Casablanca, Kingston.<br/>
		/// ILegacyBigWorldSettingsAsset?: 'LegacyBigWorldSettingsAsset' from Glacier.<br/>
		/// </remarks>
		public union BigWorldUnion(IBigWorldSettingsAsset?, ILegacyBigWorldSettingsAsset?);

		/// <remarks>
		/// Sound: 'SoundAsset' in Casablanca, 'LegacyBaseSoundAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		SoundUnion Sound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BigWorld: 'BigWorldSettingsAsset' in Casablanca, Kingston, 'LegacyBigWorldSettingsAsset' in Glacier.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		BigWorldUnion BigWorld
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BigWorldStartThreshold: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float BigWorldStartThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
