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
	/// BFOnlineLevelDescriptionComponent, declared in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IBFOnlineLevelDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <remarks>
		/// ForcedPersistenceGameType: 'PersistenceGameType' in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		PersistenceGameType ForcedPersistenceGameType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameMode: 'CString' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		string GameMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceLocalServerBackend: 'Boolean' in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool ForceLocalServerBackend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcePersistenceGameType: 'Boolean' in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool ForcePersistenceGameType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
