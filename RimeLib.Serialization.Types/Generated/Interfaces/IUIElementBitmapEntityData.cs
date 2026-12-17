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

/// <summary>UIElementBitmapEntityData, in Havana, Warsaw.</summary>
public interface IUIElementBitmapEntityData : IUIElementEntityData
{
	/// <summary>In Havana.</summary>
	UIElementBlendType BlendType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DistanceField { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementBitmapDistanceFieldParams DistanceFieldParams { get; set; }
	/// <summary>In Havana.</summary>
	bool PreserveTextureAspectRatio { get; set; }
	/// <summary>In Warsaw.</summary>
	string SizeScalePropertyName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementGenericStyle> Style { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string TextureId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string TextureIdPropertyName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 UVRect { get; set; }
}
