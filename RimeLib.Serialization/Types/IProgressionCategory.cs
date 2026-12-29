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
	/// ProgressionCategory, declared in Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Roboto, Class in Talladega.<br/>
	/// </remarks>
	public interface IProgressionCategory :
		IUIElementData
	{
		/// <remarks>
		/// Contributors: 'ProgressionContributor[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IProgressionContributor> Contributors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoryTag: 'GameplayTag' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IGameplayTag? CategoryTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShotTypes: 'ShotType[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IShotType?> ShotTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Skills: 'SkillNodesList[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<ISkillNodesList?> Skills
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
