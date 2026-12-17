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

/// <summary>SubWorldInclusionSettings, in Havana, Venice, Warsaw.</summary>
public interface ISubWorldInclusionSettings : IDataContainer
{
	RefArray<ISubWorldInclusionSetting> Settings { get; set; }
}
