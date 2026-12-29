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
	/// PartyManagerManagerEntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IPartyManagerManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// PartyMemberBundles: 'PartyMemberBundle[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IPartyMemberBundle> PartyMemberBundles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartyBundleCollection: 'BlueprintBundleCollection' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlueprintBundleCollection? PartyBundleCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalRecruitedPartyMembers: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 12 in Contact.<br/>
		/// </remarks>
		uint TotalRecruitedPartyMembers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
