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

/// <summary>UILevelDescription, in Havana, Venice, Warsaw.</summary>
public interface IUILevelDescription : IUIItemDescription
{
	/// <summary>In Havana.</summary>
	string LargeTexturePath { get; set; }
	string LevelName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string LevelTextureName { get; set; }
	/// <summary>In Warsaw.</summary>
	string MiniatureTexturePath { get; set; }
	string TexturePath { get; set; }
	string ThumbnailTexturePath { get; set; }
}
