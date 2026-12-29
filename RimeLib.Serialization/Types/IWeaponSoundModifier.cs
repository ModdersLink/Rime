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
	/// WeaponSoundModifier, declared in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWeaponSoundModifier :
		IWeaponModifierDynamicBase,
		IWeaponModifierBase
	{
		/// <summary>
		/// The type of WeaponSoundModifier.Sound, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundAsset?: 'SoundAsset' from Casablanca, Contact, DAI, Havana, Incom, Jupiter, NFS12, PVZGW1, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Glacier, Kingston.<br/>
		/// </remarks>
		public union SoundUnion(ISoundAsset?, ILegacyBaseSoundAsset?);

		/// <summary>
		/// The type of WeaponSoundModifier.SoundRemotePlayer, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundAsset?: 'SoundAsset' from Casablanca, Pamplona, Tunguska.<br/>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Glacier, Kingston.<br/>
		/// </remarks>
		public union SoundRemotePlayerUnion(ISoundAsset?, ILegacyBaseSoundAsset?);

		/// <remarks>
		/// Sound: 'SoundAsset' in Casablanca, Contact, DAI, Havana, Incom, Jupiter, NFS12, PVZGW1, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'LegacyBaseSoundAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		SoundUnion Sound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoundRemotePlayer: 'SoundAsset' in Casablanca, Pamplona, Tunguska, 'LegacyBaseSoundAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// </remarks>
		SoundRemotePlayerUnion SoundRemotePlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MutePrimarySoundWhenActive: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool MutePrimarySoundWhenActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponSoundModifierAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt WeaponSoundModifierAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
