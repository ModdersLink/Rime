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
	/// LocatorHubEntityData, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface ILocatorHubEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of LocatorHubEntityData.Sound, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Beyond, Morrison.<br/>
		/// ISoundAsset?: 'SoundAsset' from Contact, DAI.<br/>
		/// </remarks>
		public union SoundUnion(ILegacyBaseSoundAsset?, ISoundAsset?);

		/// <remarks>
		/// Sound: 'LegacyBaseSoundAsset' in Beyond, Morrison, 'SoundAsset' in Contact, DAI.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		SoundUnion Sound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeCurve: 'FadeCurveType' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 2 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		FadeCurveType FadeCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProximityMultiplier: 'Float32' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 1.0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		float ProximityMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeWidth: 'Float32' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 10.0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		float FadeWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacePlayerEnabled: 'Boolean' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: true in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		bool FacePlayerEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
