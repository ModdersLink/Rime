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
	/// BattlepackSet, declared in Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IBattlepackSet :
		IAsset
	{
		/// <summary>
		/// The type of BattlepackSet.Slots, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IBattlepackSlot?&gt;: 'BattlepackSlot[]' from Havana, Tunguska, Warsaw.<br/>
		/// IList&lt;IBattlepackSetSlot&gt;: 'BattlepackSetSlot[]' from PVZGW1.<br/>
		/// </remarks>
		public union SlotsUnion(IList<IBattlepackSlot?>, IList<IBattlepackSetSlot>);

		/// <remarks>
		/// Key: 'CString' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Label: 'CString' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string Label
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Description: 'CString' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Slots: 'BattlepackSlot[]' in Havana, Tunguska, Warsaw, 'BattlepackSetSlot[]' in PVZGW1.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		SlotsUnion Slots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GuaranteedRareness: 'RarenessLevel' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 1000 in PVZGW1.<br/>
		/// </remarks>
		RarenessLevel GuaranteedRareness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceMinimalCharacter: 'Boolean' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: false in PVZGW1.<br/>
		/// </remarks>
		bool ForceMinimalCharacter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreferDuplicateConsumableToFallbackLogic: 'Boolean' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: false in PVZGW1.<br/>
		/// </remarks>
		bool PreferDuplicateConsumableToFallbackLogic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
