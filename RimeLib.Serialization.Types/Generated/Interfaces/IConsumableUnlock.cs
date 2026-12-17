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

/// <summary>ConsumableUnlock, in Havana, Warsaw.</summary>
public interface IConsumableUnlock : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	string Code { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IBasicUnlockInfo ConsumableUnlockInfo { get; set; }
}
