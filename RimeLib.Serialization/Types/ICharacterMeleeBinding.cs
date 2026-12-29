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
	/// CharacterMeleeBinding, declared in Casablanca, DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Casablanca, ValueType in DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface ICharacterMeleeBinding
	{
		/// <remarks>
		/// TriggerMelee: 'AntRef' in Casablanca, DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, DAI, Havana, PVZGW1, Tunguska, Warsaw, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef TriggerMelee
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeKill: 'AntRef' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IAntRef MeleeKill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelfActor: 'AntRef' in Casablanca, DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, DAI, Havana, PVZGW1, Tunguska, Warsaw, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef SelfActor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OtherActor: 'AntRef' in Casablanca, DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, DAI, Havana, PVZGW1, Tunguska, Warsaw, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef OtherActor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeActive: 'AntRef' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Warsaw, none in Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, DAI, Havana, PVZGW1, Tunguska, Warsaw, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef MeleeActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefendMelee: 'AntRef' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IAntRef DefendMelee
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreparedToDefendMelee: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef PreparedToDefendMelee
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeAbort: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef MeleeAbort
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OtherActorProne: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef OtherActorProne
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsRecovering: 'AntRef' in PVZGW1.<br/>
		/// Flags: Blittable in PVZGW1.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW1.<br/>
		/// </remarks>
		IAntRef IsRecovering
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAttacker: 'AntRef' in PVZGW1.<br/>
		/// Flags: Blittable in PVZGW1.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW1.<br/>
		/// </remarks>
		IAntRef IsAttacker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDefender: 'AntRef' in PVZGW1.<br/>
		/// Flags: Blittable in PVZGW1.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW1.<br/>
		/// </remarks>
		IAntRef IsDefender
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAttackerInSpecialMode: 'AntRef' in PVZGW1.<br/>
		/// Flags: Blittable in PVZGW1.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW1.<br/>
		/// </remarks>
		IAntRef IsAttackerInSpecialMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
