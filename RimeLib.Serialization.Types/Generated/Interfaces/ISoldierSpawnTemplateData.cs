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

/// <summary>SoldierSpawnTemplateData, in Venice.</summary>
public interface ISoldierSpawnTemplateData : IAsset
{
	/// <summary>In Venice.</summary>
	CtrRef<IAnimationSpawnTemplate> AnimationTemplate { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IGameBehaviourTemplateData> Behaviour { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ICustomizeSoldierData> CustomizeSoldierData { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IGameSensingTemplateData> Sensing { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IVoiceOverLabel> VoiceOverLabels { get; set; }
}
