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

/// <summary>BFDedicatedServerSettings, in Havana, Warsaw.</summary>
public interface IBFDedicatedServerSettings : ISystemSettings
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IPersistenceConfiguration> PersistenceConfig { get; set; }
}
