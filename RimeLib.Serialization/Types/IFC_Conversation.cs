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
	/// FC_Conversation, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IFC_Conversation :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ExtraData: 'FC_AspectExtraDataAttachmentSite' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { ExtraDatas: null } in Beyond, Morrison.<br/>
		/// </remarks>
		IFC_AspectExtraDataAttachmentSite ExtraData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomFlagValues: 'Boolean[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<bool> CustomFlagValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlowScript: 'FC_ConvFlowScript' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IFC_ConvFlowScript? FlowScript
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActorsData: 'FC_ConversationActorsData' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IFC_ConversationActorsData? ActorsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TypeSettings: 'FC_ConversationTypeSettings' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IFC_ConversationTypeSettings? TypeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
