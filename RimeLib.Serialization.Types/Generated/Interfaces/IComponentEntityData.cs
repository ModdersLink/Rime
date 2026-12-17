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

/// <summary>ComponentEntityData, in Havana, Warsaw.</summary>
public interface IComponentEntityData : ISpatialEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	byte ClientRuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte ClientRuntimeTransformationCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte ServerRuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte ServerRuntimeTransformationCount { get; set; }
}
