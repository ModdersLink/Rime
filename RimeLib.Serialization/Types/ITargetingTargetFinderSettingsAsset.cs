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
	/// TargetingTargetFinderSettingsAsset, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ITargetingTargetFinderSettingsAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// SoftTargetFinders: 'ConditionalTargetingTargetFinderData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IConditionalTargetingTargetFinderData> SoftTargetFinders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimTargetFinders: 'ConditionalTargetingTargetFinderData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IConditionalTargetingTargetFinderData> AimTargetFinders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractTargetFinders: 'ConditionalTargetingTargetFinderData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IConditionalTargetingTargetFinderData> InteractTargetFinders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyTargetFinder: 'FriendlyTargetingTargetFinderData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFriendlyTargetingTargetFinderData? FriendlyTargetFinder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
