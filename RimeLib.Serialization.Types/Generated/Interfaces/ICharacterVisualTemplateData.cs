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

/// <summary>CharacterVisualTemplateData, in Havana.</summary>
public interface ICharacterVisualTemplateData : IAsset
{
	/// <summary>In Havana.</summary>
	List<ICustomizeVisual> VisualGroups { get; set; }
}
