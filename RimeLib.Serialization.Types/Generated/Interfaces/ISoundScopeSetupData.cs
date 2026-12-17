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

/// <summary>SoundScopeSetupData, in Havana, Venice, Warsaw.</summary>
public interface ISoundScopeSetupData : IDataContainer
{
	List<ISoundScopeStrategyMapping> Mappings { get; set; }
	string Name { get; set; }
}
