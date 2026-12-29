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
	/// PlayerAbilityFilterEntityData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IPlayerAbilityFilterEntityData :
		IEntityData
	{
		/// <remarks>
		/// CategoryFilter: 'PlayerAbilityCategory' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 31 in Walrus.<br/>
		/// </remarks>
		IPlayerAbilityCategory? CategoryFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludedCategories: 'PlayerAbilityCategory[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IPlayerAbilityCategory?> IncludedCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Input: 'PlayerAbilityCollection' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IPlayerAbilityCollection? Input
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'AbilityIdCollection' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IAbilityIdCollection? In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StarcardsInput: 'StarCardListData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IStarCardListData? StarcardsInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIStarCardsInput: 'UIStarCardListData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IUIStarCardListData? UIStarCardsInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterId: 'UInt32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		uint CharacterId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateOnModification: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: false in Walrus.<br/>
		/// </remarks>
		bool UpdateOnModification
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
