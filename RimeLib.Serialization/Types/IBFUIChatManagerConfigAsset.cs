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
	/// BFUIChatManagerConfigAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFUIChatManagerConfigAsset :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <remarks>
		/// AdminSid: 'LocalizedStringId' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ILocalizedStringId? AdminSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChatDataBinding: 'DiceDataBindingDefinitionAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IDiceDataBindingDefinitionAsset? ChatDataBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAllChatOption: 'ProfileOptionDataBool' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IProfileOptionDataBool? EnableAllChatOption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIChatHistorySize: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 32 in Glacier, Kingston.<br/>
		/// </remarks>
		uint UIChatHistorySize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PushToTalkInputConcept: 'InputConceptIdentifier' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2009811455 in Kingston.<br/>
		/// </remarks>
		InputConceptIdentifier PushToTalkInputConcept
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
