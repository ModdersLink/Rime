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

/// <summary>PersistenceStatTable, in Havana, Venice, Warsaw.</summary>
public interface IPersistenceStatTable : IDataContainer
{
	CtrRef<IAbstractPersistenceData> OwnerPersistenceData { get; set; }
	string TableName { get; set; }
}
