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

/// <summary>ScreenEffectComponentData, in Havana, Venice, Warsaw.</summary>
public interface IScreenEffectComponentData : IComponentData
{
	float Angle { get; set; }
	ScreenEffectFrameType FrameType { get; set; }
	float FrameWidth { get; set; }
	float InnerFrameOpacity { get; set; }
	float OuterFrameOpacity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	Realm Realm { get; set; }
	Vec4 ScreenEffectParams { get; set; }
	CtrRef<ISurfaceShaderBaseAsset> Shader { get; set; }
}
