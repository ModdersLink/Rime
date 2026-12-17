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

/// <summary>DataBusData, in Havana, Venice, Warsaw.</summary>
public interface IDataBusData : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	ushort Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IDynamicDataContainer> Interface { get; set; }
	List<ILinkConnection> LinkConnections { get; set; }
	List<IPropertyConnection> PropertyConnections { get; set; }
}
