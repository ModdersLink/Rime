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
	/// FootballBaseOutputData, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface IFootballBaseOutputData :
		IEntityData
	{
		/// <remarks>
		/// ParentAbility: 'Blueprint' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IBlueprint? ParentAbility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityAssignment: 'DynamicAbilityAssignment[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<IDynamicAbilityAssignment?> AbilityAssignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputItems: 'BaseOutputItemWithCategoryValue[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<IBaseOutputItemWithCategoryValue?> OutputItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
