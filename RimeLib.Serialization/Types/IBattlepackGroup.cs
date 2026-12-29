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
	/// BattlepackGroup, declared in Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IBattlepackGroup :
		IAsset
	{
		/// <remarks>
		/// Battlepacks: 'BattlepackData[]' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<IBattlepackData?> Battlepacks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// groupName: 'CString' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: "" in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string groupName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
