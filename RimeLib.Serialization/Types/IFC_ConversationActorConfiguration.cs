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
	/// FC_ConversationActorConfiguration, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IFC_ConversationActorConfiguration :
		ISystemSettings
	{
		/// <remarks>
		/// ProxyActorConfiguration: 'FC_ConversationProxyActorConfiguration' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IFC_ConversationProxyActorConfiguration? ProxyActorConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
