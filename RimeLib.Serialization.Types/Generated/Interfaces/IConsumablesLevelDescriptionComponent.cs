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

/// <summary>ConsumablesLevelDescriptionComponent, in Venice.</summary>
public interface IConsumablesLevelDescriptionComponent : ILevelDescriptionComponent
{
	/// <summary>In Venice.</summary>
	List<IConsumable> Consumables { get; set; }
}
