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

/// <summary>UITextureMapping, in Warsaw.</summary>
public interface IUITextureMapping : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string Id { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ITextureAsset> Texture { get; set; }
}
