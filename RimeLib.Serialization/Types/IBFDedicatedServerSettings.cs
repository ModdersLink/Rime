///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// BFDedicatedServerSettings, declared in Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// Default of SystemSettings.Name: "BFDedicatedServer" in Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IBFDedicatedServerSettings :
		ISystemSettings
	{
		/// <remarks>
		/// PersistenceConfig: 'PersistenceConfiguration' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IPersistenceConfiguration? PersistenceConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
