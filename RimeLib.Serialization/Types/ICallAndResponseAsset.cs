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
	/// CallAndResponseAsset, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ICallAndResponseAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Call: 'ConversationAsset' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IConversationAsset? Call
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Responses: 'ConversationAsset[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IConversationAsset?> Responses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
