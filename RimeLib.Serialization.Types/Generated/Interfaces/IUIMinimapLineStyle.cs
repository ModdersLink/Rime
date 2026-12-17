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

/// <summary>UIMinimapLineStyle, in Havana, Warsaw.</summary>
public interface IUIMinimapLineStyle : IUIElementStyle
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AlignTextureToEndpoints { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AnimationSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIMinimapColorStyle> Color { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TextureAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string TextureId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TextureLengthScaling { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TextureSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Width { get; set; }
}
