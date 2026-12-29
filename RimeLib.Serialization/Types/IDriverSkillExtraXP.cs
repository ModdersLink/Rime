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
	/// DriverSkillExtraXP, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IDriverSkillExtraXP :
		IDriverSkill
	{
		/// <remarks>
		/// Bonuses: 'XPBonus[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IXPBonus?> Bonuses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
