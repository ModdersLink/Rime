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
	/// GunMasterKillCounterEntityData, declared in Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Venice, Warsaw.<br/>
	/// </remarks>
	public interface IGunMasterKillCounterEntityData :
		IEntityData
	{
		/// <remarks>
		/// WeaponsPreset: 'GunMasterWeaponsPreset[]' in Venice, Warsaw.<br/>
		/// Flags: none in Venice, Warsaw.<br/>
		/// </remarks>
		IList<IGunMasterWeaponsPreset> WeaponsPreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
