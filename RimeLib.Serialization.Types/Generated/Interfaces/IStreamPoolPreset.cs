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

/// <summary>StreamPoolPreset, in Havana, Warsaw.</summary>
public interface IStreamPoolPreset : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IStreamPoolMapping> Mappings { get; set; }
}
