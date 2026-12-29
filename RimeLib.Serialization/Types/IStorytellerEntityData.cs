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
	/// StorytellerEntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IStorytellerEntityData :
		IEntityData
	{
		/// <remarks>
		/// GlobalRules: 'StorytellerRuleBase[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IStorytellerRuleBase?> GlobalRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalTags: 'MEStoryTellerTags' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { AllowedTags: null, DisallowedTags: null, RequiredTags: null } in Contact.<br/>
		/// </remarks>
		IMEStoryTellerTags GlobalTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProxyBundle: 'StorytellerProxyBundle' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IStorytellerProxyBundle? ProxyBundle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
