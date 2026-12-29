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
	/// AttribSchema_gp_evaluation_pr_role_weight, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IAttribSchema_gp_evaluation_pr_role_weight :
		IAttribSchema
	{
		/// <remarks>
		/// roleWeightPreset: 'TacticalRoleWeightPreset[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<TacticalRoleWeightPreset> roleWeightPreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
