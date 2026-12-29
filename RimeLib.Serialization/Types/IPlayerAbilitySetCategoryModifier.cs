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
	/// PlayerAbilitySetCategoryModifier, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IPlayerAbilitySetCategoryModifier
	{
		/// <remarks>
		/// BlockingCategories: 'PlayerAbilityCategory[]' in Casablanca, Walrus.<br/>
		/// Flags: none in Casablanca, Walrus.<br/>
		/// </remarks>
		IList<IPlayerAbilityCategory?> BlockingCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputModifiers: 'PlayerAbilityInputModifier[]' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		IList<IPlayerAbilityInputModifier> InputModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockingCategoryIds: 'UInt32[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<uint> BlockingCategoryIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityCategoryId: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint AbilityCategoryId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
