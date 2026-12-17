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

/// <summary>DataSourceQueryEntityData, in Havana.</summary>
public interface IDataSourceQueryEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	int ArrayIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> InData { get; set; }
	/// <summary>In Havana.</summary>
	Realm Realm { get; set; }
}
