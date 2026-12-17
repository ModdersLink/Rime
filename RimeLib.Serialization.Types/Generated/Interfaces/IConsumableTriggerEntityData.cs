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

/// <summary>ConsumableTriggerEntityData, in Venice, Warsaw.</summary>
public interface IConsumableTriggerEntityData : ITriggerEntityData
{
	/// <summary>In Venice.</summary>
	ConsumableGroup ConsumableGroup { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Persistent { get; set; }
	/// <summary>In Warsaw.</summary>
	string StatCode { get; set; }
}
