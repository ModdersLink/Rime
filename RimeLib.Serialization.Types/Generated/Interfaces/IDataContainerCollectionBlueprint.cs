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

/// <summary>DataContainerCollectionBlueprint, in Havana, Warsaw.</summary>
public interface IDataContainerCollectionBlueprint : IBlueprint
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IDataContainer> DataContainers { get; set; }
}
