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
	/// SkillConnectionMapEntry, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface ISkillConnectionMapEntry
	{
		/// <remarks>
		/// ConnectedSkills: 'BaseSkill[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBaseSkill?> ConnectedSkills
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginSkill: 'BaseSkill' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBaseSkill? OriginSkill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
