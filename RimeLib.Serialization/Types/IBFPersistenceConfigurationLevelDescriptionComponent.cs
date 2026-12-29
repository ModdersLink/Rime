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
	/// BFPersistenceConfigurationLevelDescriptionComponent, declared in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IBFPersistenceConfigurationLevelDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <remarks>
		/// PersistencePartition: 'Guid' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		Guid PersistencePartition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
