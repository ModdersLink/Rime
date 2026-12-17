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

/// <summary>GameModData, in Warsaw.</summary>
public interface IGameModData : IAsset
{
	/// <summary>In Warsaw.</summary>
	List<IBFModMaskMapping> ModMaskMappings { get; set; }
}
