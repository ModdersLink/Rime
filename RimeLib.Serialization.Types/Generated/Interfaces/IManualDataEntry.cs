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

/// <summary>ManualDataEntry, in Venice, Warsaw.</summary>
public interface IManualDataEntry : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	LanguageFormat Language { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	GamePlatform Platform { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<ITextureAsset> Textures { get; set; }
}
