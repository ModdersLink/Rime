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
	/// ErrorHandlingAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IErrorHandlingAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// PenaltyError: 'UIPenaltyErrorMessage' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { ErrorMessage: { HeaderSid: null, SpecializedWidgetAssetPath: "", MessageSid: null, Buttons: null, RequiresUserInput: false }, GenericMessageSid: null } in Glacier.<br/>
		/// </remarks>
		UIPenaltyErrorMessage PenaltyError
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultError: 'UIErrorMessage' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { HeaderSid: null, SpecializedWidgetAssetPath: "", MessageSid: null, Buttons: null, RequiresUserInput: false } in Glacier, { SpecializedWidgetAssetPath: "", MessageSid: null, HeaderSid: null, SubHeaderSid: null, Buttons: null, Jb2: false } in Kingston.<br/>
		/// </remarks>
		UIErrorMessage DefaultError
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x044e9ce1: 'UIErrorMessage' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { HeaderSid: null, SpecializedWidgetAssetPath: "", MessageSid: null, Buttons: null, RequiresUserInput: false } in Glacier.<br/>
		/// </remarks>
		UIErrorMessage _field_0x044e9ce1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x667354e0: '_type_0xe486d666[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0xe486d666> _field_0x667354e0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlineErrors: 'UIOnlineErrorMessage[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<UIOnlineErrorMessage> OnlineErrors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisconnectionReasons: 'UIPlayerDisconnectionReason[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IUIPlayerDisconnectionReason> DisconnectionReasons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameplayErrors: 'UIGameplayErrorMessage[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<UIGameplayErrorMessage> GameplayErrors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
