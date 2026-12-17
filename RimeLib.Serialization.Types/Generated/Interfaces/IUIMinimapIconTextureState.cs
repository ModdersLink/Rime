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

/// <summary>UIMinimapIconTextureState, in Havana, Venice, Warsaw.</summary>
public interface IUIMinimapIconTextureState : IEbxSerializable
{
	float FrameRate { get; set; }
	/// <summary>In Havana.</summary>
	bool MayColorize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIIconMode Mode { get; set; }
	bool ShouldRotate { get; set; }
	UIIconState State { get; set; }
	List<IUIMinimapIconUv> TextureInfos { get; set; }
}
