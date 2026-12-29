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
	/// TweakablesConfiguration, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ITweakablesConfiguration :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of TweakablesConfiguration.ValueRegistry, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITweakableValueSettingRegistry?: 'TweakableValueSettingRegistry' from Glacier.<br/>
		/// ITweakableValueSettingRegistryAsset?: 'TweakableValueSettingRegistryAsset' from Kingston.<br/>
		/// </remarks>
		public union ValueRegistryUnion(ITweakableValueSettingRegistry?, ITweakableValueSettingRegistryAsset?);

		/// <remarks>
		/// TweakableRefMappings: 'TweakableRef[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ITweakableRef> TweakableRefMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TweakableSettings: 'TweakablesSettingsContainer[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<ITweakablesSettingsContainer?> TweakableSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValueRegistry: 'TweakableValueSettingRegistry' in Glacier, 'TweakableValueSettingRegistryAsset' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ValueRegistryUnion ValueRegistry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TweakableRefs: 'TweakableRefsContainer' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ITweakableRefsContainer? TweakableRefs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
