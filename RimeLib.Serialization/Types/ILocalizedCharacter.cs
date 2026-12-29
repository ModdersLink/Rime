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
	/// LocalizedCharacter, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface ILocalizedCharacter :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <summary>
		/// The type of LocalizedCharacter.VOPlayback, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Beyond, Morrison.<br/>
		/// ISoundAsset?: 'SoundAsset' from Contact.<br/>
		/// </remarks>
		public union VOPlaybackUnion(ILegacyBaseSoundAsset?, ISoundAsset?);

		/// <remarks>
		/// VOPlayback: 'LegacyBaseSoundAsset' in Beyond, Morrison, 'SoundAsset' in Contact.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		VOPlaybackUnion VOPlayback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterName: 'CString' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: "New Character Name" in Beyond, Morrison, "" in Contact, DAI.<br/>
		/// </remarks>
		string CharacterName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TTSVoicePrototype: 'CString' in Beyond, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: "" in Beyond, Morrison.<br/>
		/// </remarks>
		string TTSVoicePrototype
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeechPattern: 'CString' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: "" in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		string SpeechPattern
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterArchetype: 'CString' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: "" in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		string CharacterArchetype
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Appearance: 'CString' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: "" in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		string Appearance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Accent: 'CString' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: "" in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		string Accent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Voices: 'LocalizedCharacterVoice[]' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		IList<ILocalizedCharacterVoice?> Voices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubCharacters: 'LocalizedCharacter[]' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		IList<ILocalizedCharacter?> SubCharacters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterDescription: 'CString' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: "" in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		string CharacterDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Race: 'CString' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: "" in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		string Race
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TTSVoice: 'CString' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: "" in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		string TTSVoice
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VOGain: 'Float32' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 0.0 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		float VOGain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterId: 'Int32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		int CharacterId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterType: 'CharacterType' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		CharacterType CharacterType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gender: 'CharacterGender' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		CharacterGender Gender
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePrototypeVoice: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool UsePrototypeVoice
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AgeRange: 'UInt8' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		byte AgeRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPlayer: 'Boolean' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: false in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		bool IsPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VOEligible: 'Boolean' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: true in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		bool VOEligible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelObjectID: 'CString' in Contact, DAI.<br/>
		/// Flags: LayoutImmutable in Contact, DAI.<br/>
		/// Default: "" in Contact, DAI.<br/>
		/// </remarks>
		string LevelObjectID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubtitleDisplayNameId: 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StringId: 0 } in Contact.<br/>
		/// </remarks>
		ILocalizedStringReference SubtitleDisplayNameId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubtitleAliasNameId: 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StringId: 0 } in Contact.<br/>
		/// </remarks>
		ILocalizedStringReference SubtitleAliasNameId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsCinematicCommentator: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool IsCinematicCommentator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayVOEvenIfUnpinned: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool PlayVOEvenIfUnpinned
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VOPlaybackUserMapping: 'LegacyBaseSoundUserMappingAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ILegacyBaseSoundUserMappingAsset? VOPlaybackUserMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
