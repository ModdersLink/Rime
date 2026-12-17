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

/// <summary>MedicBagEntityData, in Venice.</summary>
public interface IMedicBagEntityData : IExplosionPackEntityData, IGameEntityData
{
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new RefArray<IGameObjectData> Components { get; set; }
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new bool Enabled { get; set; }
	/// <summary>In Venice.</summary>
	IHealerData Healer { get; set; }
	/// <summary>In Venice.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new sbyte RuntimeComponentCount { get; set; }
}
