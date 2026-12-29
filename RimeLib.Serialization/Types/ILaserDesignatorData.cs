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
	/// LaserDesignatorData, declared in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ILaserDesignatorData :
		ILockingWeaponData
	{
		/// <summary>
		/// The type of LaserDesignatorData.BomberSound, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundAsset?: 'SoundAsset' from Casablanca, Contact, DAI, Havana, Incom, Jupiter, NFS12, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Glacier, Kingston.<br/>
		/// </remarks>
		public union BomberSoundUnion(ISoundAsset?, ILegacyBaseSoundAsset?);

		/// <remarks>
		/// PostLockTime: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, NFS12, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float PostLockTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BomberTime: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, NFS12, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 3.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float BomberTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BombWarnTime: 'Float32' in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, NFS12, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, NFS12, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 7.0 in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, NFS12, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float BombWarnTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BomberSound: 'SoundAsset' in Casablanca, Contact, DAI, Havana, Incom, Jupiter, NFS12, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'LegacyBaseSoundAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		BomberSoundUnion BomberSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
