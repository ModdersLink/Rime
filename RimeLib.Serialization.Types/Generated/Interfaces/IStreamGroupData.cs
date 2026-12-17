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

/// <summary>StreamGroupData, in Venice.</summary>
public interface IStreamGroupData : IDataContainer
{
	/// <summary>In Venice.</summary>
	RefArray<IAsset> Assets { get; set; }
}
