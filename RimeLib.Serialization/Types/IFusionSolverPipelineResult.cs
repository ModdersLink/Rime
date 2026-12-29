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
	/// FusionSolverPipelineResult, declared in Beyond, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Talladega.<br/>
	/// </remarks>
	public interface IFusionSolverPipelineResult :
		IDataContainer
	{
		/// <remarks>
		/// SolvedMeshVersions: 'FusionSolverPipelineMeshVersion[]' in Beyond, Talladega.<br/>
		/// Flags: none in Beyond, Talladega.<br/>
		/// </remarks>
		IList<IFusionSolverPipelineMeshVersion?> SolvedMeshVersions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
