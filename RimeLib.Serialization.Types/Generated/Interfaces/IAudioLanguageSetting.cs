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

/// <summary>AudioLanguageSetting, in Havana, Venice, Warsaw.</summary>
public interface IAudioLanguageSetting : IDataContainer
{
	string DisplayName { get; set; }
	bool IsDefault { get; set; }
	List<IAudioLanguageMapping> Mappings { get; set; }
	string Name { get; set; }
	uint NameHash { get; set; }
}
