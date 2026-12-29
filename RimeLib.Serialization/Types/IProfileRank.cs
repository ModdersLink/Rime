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
	/// ProfileRank, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IProfileRank
	{
		/// <remarks>
		/// Skill: 'Skill' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ISkill? Skill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Requirement: 'ProfileRequirement' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { SkillGroupIds: null, UnlockCondition: null, RequirementText: { StringId: 0 } } in Contact.<br/>
		/// </remarks>
		IProfileRequirement Requirement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
