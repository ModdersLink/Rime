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
	/// BFGameplaySettings, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface IBFGameplaySettings :
		ISystemSettings
	{
		/// <remarks>
		/// CustomGamesWeaponSettings: 'CustomGamesWeaponSettingsAsset' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ICustomGamesWeaponSettingsAsset? CustomGamesWeaponSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OperationsOverallGameModeName: 'CString' in Casablanca, Kingston.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: "" in Casablanca, Kingston.<br/>
		/// </remarks>
		string OperationsOverallGameModeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
