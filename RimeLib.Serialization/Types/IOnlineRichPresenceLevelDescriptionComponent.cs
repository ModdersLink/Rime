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
	/// OnlineRichPresenceLevelDescriptionComponent, declared in Beyond, Casablanca, Contact, Genesis, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Genesis, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IOnlineRichPresenceLevelDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <remarks>
		/// RichPresenceString: 'OnlineRichPresenceString' in Beyond, Casablanca, Contact, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IOnlineRichPresenceString? RichPresenceString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Contexts: 'OnlineRichPresenceContextValuePair[]' in Beyond, Casablanca, Contact, Incom, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Incom, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IOnlineRichPresenceContextValuePair?> Contexts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresenceMode: 'RichPresencePresenceString' in Genesis, Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in Genesis, Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IRichPresencePresenceString? PresenceMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextValues: 'RichPresenceContextSetting[]' in Genesis, Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in Genesis, Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IList<IRichPresenceContextSetting> ContextValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RichPresenceStrings: 'OnlineRichPresenceGameModeStringPair[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IOnlineRichPresenceGameModeStringPair?> RichPresenceStrings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
