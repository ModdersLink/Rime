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

/// <summary>UnlockableTextureCollection, in Venice, Warsaw.</summary>
public interface IUnlockableTextureCollection : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ITextureAsset> DefaultValue { get; set; }
}
