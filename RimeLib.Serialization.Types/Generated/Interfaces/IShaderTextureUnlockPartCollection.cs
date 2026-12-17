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

/// <summary>ShaderTextureUnlockPartCollection, in Venice, Warsaw.</summary>
public interface IShaderTextureUnlockPartCollection : IShaderCustomizationUnlockPartCollection
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ITextureReference> DefaultTextureReference { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<ITextureUnlockPartData> UnlockParts { get; set; }
}
