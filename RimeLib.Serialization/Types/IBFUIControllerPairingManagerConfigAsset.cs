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
	/// BFUIControllerPairingManagerConfigAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFUIControllerPairingManagerConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ControllerDisconnectedSettings: 'BFUIControllerDisconnectedSetting' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { ButtonSid: null, TitleSid: null, DescriptionSid: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIControllerDisconnectedSetting ControllerDisconnectedSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllerPairingDataBinding: 'DiceDataBindingDefinitionAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IDiceDataBindingDefinitionAsset? ControllerPairingDataBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
