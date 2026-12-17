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

/// <summary>UIHavanaElementBitmapEntityData, in Havana.</summary>
public interface IUIHavanaElementBitmapEntityData : IUIElementEntityData
{
	/// <summary>In Havana.</summary>
	TextureAddress AddressU { get; set; }
	/// <summary>In Havana.</summary>
	TextureAddress AddressV { get; set; }
	/// <summary>In Havana.</summary>
	UIElementBlendType BlendType { get; set; }
	/// <summary>In Havana.</summary>
	float Brightness { get; set; }
	/// <summary>In Havana.</summary>
	bool IsUrgent { get; set; }
	/// <summary>In Havana.</summary>
	TextureFilter MagFilter { get; set; }
	/// <summary>In Havana.</summary>
	int MaxMipmap { get; set; }
	/// <summary>In Havana.</summary>
	TextureFilter MinFilter { get; set; }
	/// <summary>In Havana.</summary>
	int MinMipmap { get; set; }
	/// <summary>In Havana.</summary>
	TextureFilter MipFilter { get; set; }
	/// <summary>In Havana.</summary>
	int StreamingPriority { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Style { get; set; }
	/// <summary>In Havana.</summary>
	string TextureId { get; set; }
	/// <summary>In Havana.</summary>
	bool TextureIsStreaming { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 UVRect { get; set; }
	/// <summary>In Havana.</summary>
	bool UseBrightnessCalibrationShader { get; set; }
}
