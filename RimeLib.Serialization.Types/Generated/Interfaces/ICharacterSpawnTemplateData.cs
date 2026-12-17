///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>CharacterSpawnTemplateData, in Havana, Warsaw.</summary>
public interface ICharacterSpawnTemplateData : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IAnimationSpawnTemplate> AnimationTemplate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IGameBehaviourTemplateData> Behaviour { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICustomizeCharacterData> CustomizeCharacterData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IGameSensingTemplateData> Sensing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IVoiceOverLabel> VoiceOverLabels { get; set; }
}
