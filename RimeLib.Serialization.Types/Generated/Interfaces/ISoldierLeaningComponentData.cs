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

/// <summary>SoldierLeaningComponentData, in Havana, Warsaw.</summary>
public interface ISoldierLeaningComponentData : IGameComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	ISoldierLeaningBinding Binding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LocalPlayerInput { get; set; }
}
