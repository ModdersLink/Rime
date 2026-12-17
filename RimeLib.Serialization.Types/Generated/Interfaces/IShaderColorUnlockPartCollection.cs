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

/// <summary>ShaderColorUnlockPartCollection, in Venice, Warsaw.</summary>
public interface IShaderColorUnlockPartCollection : IShaderCustomizationUnlockPartCollection
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IColorReference> DefaultColorReference { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<IColorUnlockPartData> UnlockParts { get; set; }
}
