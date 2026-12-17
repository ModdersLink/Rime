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

/// <summary>DynamicTextureAtlasSettings, in Warsaw.</summary>
public interface IDynamicTextureAtlasSettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	uint EmitterBaseHeight { get; set; }
	/// <summary>In Warsaw.</summary>
	uint EmitterBaseMipmapCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint EmitterBaseSkipmipsCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint EmitterBaseWidth { get; set; }
	/// <summary>In Warsaw.</summary>
	uint EmitterNormalHeight { get; set; }
	/// <summary>In Warsaw.</summary>
	uint EmitterNormalMipmapCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint EmitterNormalSkipmipsCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint EmitterNormalWidth { get; set; }
}
