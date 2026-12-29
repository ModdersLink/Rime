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
	/// GunMasterWeaponsPreset, declared in Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Venice, Warsaw.<br/>
	/// </remarks>
	public interface IGunMasterWeaponsPreset
	{
		/// <remarks>
		/// GunMasterLevelInfos: 'GunMasterLevelInfo[]' in Venice, Warsaw.<br/>
		/// Flags: none in Venice, Warsaw.<br/>
		/// </remarks>
		IList<IGunMasterLevelInfo> GunMasterLevelInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelOverrides: 'CustomizeSoldierData[]' in Venice, Warsaw.<br/>
		/// Flags: none in Venice, Warsaw.<br/>
		/// </remarks>
		IList<ICustomizeSoldierData?> LevelOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
