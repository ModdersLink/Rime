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
	/// StorytellerSocketData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of LocatorEntityData.Realm: 1 in Contact.<br/>
	/// </remarks>
	public interface IStorytellerSocketData :
		ILocatorEntityData
	{
		/// <remarks>
		/// TagSet: 'MEStoryTellerTagSet' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEStoryTellerTagSet? TagSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tags: 'MEStoryTellerTags' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { AllowedTags: null, DisallowedTags: null, RequiredTags: null } in Contact.<br/>
		/// </remarks>
		IMEStoryTellerTags Tags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverridePack: 'StorytellerPrefabProxy' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IStorytellerPrefabProxy? OverridePack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Category: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: -1 in Contact.<br/>
		/// </remarks>
		int Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugId: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		uint DebugId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
