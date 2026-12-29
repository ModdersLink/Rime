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
	/// TimeAttackPacingScheduleGroup, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface ITimeAttackPacingScheduleGroup :
		IPacingSchedule
	{
		/// <remarks>
		/// SkillModifierPerLap: 'Vec3[]' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IList<IVec3> SkillModifierPerLap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
