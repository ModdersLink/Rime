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

/// <summary>AttachEntityBaseData, in Havana.</summary>
public interface IAttachEntityBaseData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	bool AutoActivate { get; set; }
	/// <summary>In Havana.</summary>
	string BoneName { get; set; }
	/// <summary>In Havana.</summary>
	bool DisablePhysicsWhileActivated { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	LinearTransform Offset { get; set; }
	/// <summary>In Havana.</summary>
	Realm Realm { get; set; }
}
