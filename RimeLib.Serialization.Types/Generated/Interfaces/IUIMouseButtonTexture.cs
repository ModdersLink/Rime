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

/// <summary>UIMouseButtonTexture, in Havana, Warsaw.</summary>
public interface IUIMouseButtonTexture : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IUITextureAtlasInfo AtlasInfo { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	InputDeviceMouseButtons MouseButton { get; set; }
}
