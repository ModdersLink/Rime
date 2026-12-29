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
	/// PlayerBonusUnlockComponentData, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface IPlayerBonusUnlockComponentData :
		IComponentData
	{
		/// <remarks>
		/// Bonuses: 'PlayerBonus[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IPlayerBonus> Bonuses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
