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
	/// BattlepackRow, declared in Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, Tunguska, Warsaw, ValueType in PVZGW1.<br/>
	/// </remarks>
	public interface IBattlepackRow :
		IAsset
	{
		/// <remarks>
		/// Chance: 'Int32' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: 0 in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		int Chance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pool: 'BattlepackPool' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IBattlepackPool? Pool
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
