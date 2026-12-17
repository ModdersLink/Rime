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

/// <summary>ClothRendererSettings, in Warsaw.</summary>
public interface IClothRendererSettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	QualityLevel ClothRendererQualityLevel { get; set; }
	/// <summary>In Warsaw.</summary>
	uint VertexBuffersDefaultSize { get; set; }
}
