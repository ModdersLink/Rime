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

/// <summary>UnlockEntityData, in Havana, Warsaw.</summary>
public interface IUnlockEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	bool ContextPlayer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UnlockEntityPlayerQueryType ContextPlayerQueryType { get; set; }
	/// <summary>In Havana.</summary>
	WeaponSlot ContextPlayerUnlockSlot { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool InvertTest { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UnlockEntityLogic Logic { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ServerUsePrevIfNoCurrChar { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<GUID> UnlockGuids { get; set; }
}
