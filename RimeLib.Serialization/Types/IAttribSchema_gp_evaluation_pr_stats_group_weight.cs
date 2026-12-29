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
	/// AttribSchema_gp_evaluation_pr_stats_group_weight, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IAttribSchema_gp_evaluation_pr_stats_group_weight :
		IAttribSchema
	{
		/// <remarks>
		/// statsGroupWeight: 'Float32[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<float> statsGroupWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// statsGroupRatingScale: 'Float32[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<float> statsGroupRatingScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// statsGroupRatingOffset: 'Float32[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<float> statsGroupRatingOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// alternativeRoleWeightPreset: 'TacticalRoleWeightPreset' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 17 in FC26.<br/>
		/// </remarks>
		TacticalRoleWeightPreset alternativeRoleWeightPreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
