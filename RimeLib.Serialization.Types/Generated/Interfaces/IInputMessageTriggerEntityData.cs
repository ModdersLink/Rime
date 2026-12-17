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

/// <summary>InputMessageTriggerEntityData, in Havana, Warsaw.</summary>
public interface IInputMessageTriggerEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	bool EnableAtStart { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ScreenActionInputEventType EventType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
}
