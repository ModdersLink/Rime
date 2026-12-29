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
	/// StatsCategoryPlayerRoleData, declared in Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IStatsCategoryPlayerRoleData :
		IStatsCategoryBaseData
	{
		/// <summary>
		/// The type of StatsCategoryPlayerRoleData.Roles, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;PlayerRole&gt;: 'PlayerRole[]' from Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// IList&lt;int&gt;: 'Int32[]' from MOHW.<br/>
		/// </remarks>
		public union RolesUnion(IList<PlayerRole>, IList<int>);

		/// <remarks>
		/// Roles: 'PlayerRole[]' in Havana, PVZGW1, Tunguska, Venice, Warsaw, 'Int32[]' in MOHW.<br/>
		/// Flags: none in Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		RolesUnion Roles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
