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
	/// DoorBreachConfigs, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface IDoorBreachConfigs :
		IAsset
	{
		/// <remarks>
		/// BreachSetting: 'DoorBreachSettings[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IDoorBreachSettings> BreachSetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BreachUIConfig: 'DoorBreachTypesUIConfig[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IDoorBreachTypesUIConfig> BreachUIConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrenadeUIConfig: 'DoorBreachGreandeTypesUIConfig[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IDoorBreachGreandeTypesUIConfig> GrenadeUIConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrenadeReactions: 'GrenadeReactionOverrides[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IGrenadeReactionOverrides> GrenadeReactions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
