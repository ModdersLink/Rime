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
	/// DicePathlinkTeamDataAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDicePathlinkTeamDataAsset :
		IAsset
	{
		/// <remarks>
		/// TeamPathSpecList: 'DicePathlinkTeamPathSpec[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDicePathlinkTeamPathSpec> TeamPathSpecList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
