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

/// <summary>UIDistanceFieldAsset, in Venice, Warsaw.</summary>
public interface IUIDistanceFieldAsset : IAsset
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ITextureAsset> DistanceFieldTexture { get; set; }
}
