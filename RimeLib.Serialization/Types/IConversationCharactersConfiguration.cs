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
	/// ConversationCharactersConfiguration, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of SystemSettings.Name: "ConversationCharactersConfiguration" in Contact.<br/>
	/// </remarks>
	public interface IConversationCharactersConfiguration :
		ISystemSettings
	{
		/// <remarks>
		/// ConversationCharactersGlobalAsset: 'ConversationCharactersGlobalAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IConversationCharactersGlobalAsset? ConversationCharactersGlobalAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
