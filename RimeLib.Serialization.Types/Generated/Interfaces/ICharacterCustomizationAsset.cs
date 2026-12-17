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

/// <summary>CharacterCustomizationAsset, in Havana, Venice, Warsaw.</summary>
public interface ICharacterCustomizationAsset : IAsset
{
	string LabelSid { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ICustomizationTable> SpecializationTable { get; set; }
	UIHudIcon UIHudIcon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string UIKitIconName { get; set; }
	CtrRef<ICustomizationTable> VisualTable { get; set; }
	RefArray<IVoiceOverLabel> VoiceOverLabels { get; set; }
}
