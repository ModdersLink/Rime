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
	/// GalaxyDataManagerData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IGalaxyDataManagerData :
		IEntityData
	{
		/// <remarks>
		/// GalaxyDataAsset: 'GalaxyData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IGalaxyData? GalaxyDataAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GalaxyCompletionWeighting: 'GalaxyCompletionData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IGalaxyCompletionData? GalaxyCompletionWeighting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoyaltyJournals: 'JournalAsset[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IJournalAsset?> LoyaltyJournals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CriticalPathJournalCategory: 'JournalSystemCategory' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IJournalSystemCategory? CriticalPathJournalCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoidDestinationObjectCategory: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: -1 in Contact.<br/>
		/// </remarks>
		int VoidDestinationObjectCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HubDestinationObjectCategory: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: -1 in Contact.<br/>
		/// </remarks>
		int HubDestinationObjectCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UNCDestinationObjectCategory: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: -1 in Contact.<br/>
		/// </remarks>
		int UNCDestinationObjectCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutpostDestinationObjectCategory: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: -1 in Contact.<br/>
		/// </remarks>
		int OutpostDestinationObjectCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
