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
	/// VeniceMatchmakingLevelDescriptionComponent, declared in Casablanca, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IVeniceMatchmakingLevelDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <summary>
		/// The type of VeniceMatchmakingLevelDescriptionComponent.Mod, which differs between games.
		/// </summary>
		/// <remarks>
		/// OnlineMod: 'OnlineMod' from Casablanca, Tunguska.<br/>
		/// string: 'CString' from Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		public union ModUnion(OnlineMod, string);

		/// <remarks>
		/// Mod: 'OnlineMod' in Casablanca, Tunguska, 'CString' in Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, LayoutImmutable in Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: 1 in Casablanca, Tunguska, "" in Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		ModUnion Mod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// mod: 'OnlineMod' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1 in Glacier, Kingston.<br/>
		/// </remarks>
		OnlineMod mod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Licenses: 'CString[]' in Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: none in Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		IList<string> Licenses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
