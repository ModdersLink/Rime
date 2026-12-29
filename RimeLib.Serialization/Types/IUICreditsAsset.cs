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
	/// UICreditsAsset, declared in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUICreditsAsset :
		IAsset
	{
		/// <remarks>
		/// Rows: 'UICreditsRow[]' in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<IUICreditsRow> Rows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pages: 'UICreditsPage[]' in DAI, Venice.<br/>
		/// Flags: none in DAI, Venice.<br/>
		/// </remarks>
		IList<IUICreditsPage> Pages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
