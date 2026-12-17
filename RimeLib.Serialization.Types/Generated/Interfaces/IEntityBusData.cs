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

/// <summary>EntityBusData, in Havana, Venice, Warsaw.</summary>
public interface IEntityBusData : IDataBusData
{
	/// <summary>In Venice.</summary>
	bool AlwaysCreateEntityBusClient { get; set; }
	/// <summary>In Venice.</summary>
	bool AlwaysCreateEntityBusServer { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IInterfaceDescriptorData> Descriptor { get; set; }
	List<IEventConnection> EventConnections { get; set; }
	/// <summary>In Venice.</summary>
	bool InterfaceHasConnections { get; set; }
	/// <summary>In Venice.</summary>
	bool NeedNetworkId { get; set; }
}
