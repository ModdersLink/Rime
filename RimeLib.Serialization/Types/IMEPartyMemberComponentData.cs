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
	/// MEPartyMemberComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMEPartyMemberComponentData :
		IPartyMemberComponentData
	{
		/// <remarks>
		/// MEPartyMemberBinding: 'MEPartyMemberComponentBinding' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { PlayerDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PlayerRelativeAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PlayerRelativeSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact.<br/>
		/// </remarks>
		IMEPartyMemberComponentBinding MEPartyMemberBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterId: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: -1 in Contact.<br/>
		/// </remarks>
		int CharacterId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UniqueCharacterId: 'MEPartyMemberId' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEPartyMemberId? UniqueCharacterId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterList: 'PartyMemberFilterList' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IPartyMemberFilterList? FilterList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerProximityCheckEnabled: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool PlayerProximityCheckEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
