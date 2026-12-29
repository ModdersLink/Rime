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
	/// PersistenceWeaponConfigurations, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IPersistenceWeaponConfigurations :
		IAsset
	{
		/// <remarks>
		/// PatchVersionSettings: 'PatchVersionSettings' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IPatchVersionSettings? PatchVersionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PatchVersion: 'CString' in Casablanca.<br/>
		/// Flags: LayoutImmutable in Casablanca.<br/>
		/// Default: "" in Casablanca.<br/>
		/// </remarks>
		string PatchVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Configurations: 'PersistenceWeaponConfiguration[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IPersistenceWeaponConfiguration?> Configurations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
