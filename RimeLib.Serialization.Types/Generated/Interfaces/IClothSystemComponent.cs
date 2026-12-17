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

/// <summary>ClothSystemComponent, in Warsaw.</summary>
public interface IClothSystemComponent : ISubWorldDataComponent
{
	/// <summary>In Warsaw.</summary>
	IQualityScalableFloat ActivationRadius { get; set; }
	/// <summary>In Warsaw.</summary>
	IQualityScalableInt VertexBuffersSize { get; set; }
}
