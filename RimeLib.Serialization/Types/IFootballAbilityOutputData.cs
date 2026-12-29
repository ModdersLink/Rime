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
	/// FootballAbilityOutputData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballAbilityOutputData :
		IEntityData,
		IFootballBaseOutputData
	{
		/// <remarks>
		/// ParentAbility: 'Blueprint' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		new IBlueprint? ParentAbility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityAssignment: 'DynamicAbilityAssignment[]' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		new IList<IDynamicAbilityAssignment?> AbilityAssignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputItems: 'AbilityOutputItem[]' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		new IList<IAbilityOutputItem?> OutputItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
