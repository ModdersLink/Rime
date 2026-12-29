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
	/// SoldierWeaponInteractionData, declared in Havana, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ISoldierWeaponInteractionData :
		ISoldierInteractionData
	{
		/// <remarks>
		/// WeaponInteractions: 'WeaponInteractionData[]' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<IWeaponInteractionData> WeaponInteractions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
