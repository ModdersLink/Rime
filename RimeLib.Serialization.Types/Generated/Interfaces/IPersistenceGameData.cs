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

/// <summary>PersistenceGameData, in Venice, Warsaw.</summary>
public interface IPersistenceGameData : IAsset
{
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<IAsset> Assets { get; set; }
}
