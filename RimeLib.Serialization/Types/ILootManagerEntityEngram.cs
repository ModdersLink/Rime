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
	/// LootManagerEntityEngram, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ILootManagerEntityEngram :
		IEngram
	{
		/// <remarks>
		/// AmmoFreshness: 'AmmoFreshnessEngramData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IAmmoFreshnessEngramData> AmmoFreshness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
