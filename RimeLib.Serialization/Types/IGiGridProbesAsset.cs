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
	/// GiGridProbesAsset, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IGiGridProbesAsset :
		IGiGridAsset
	{
		/// <remarks>
		/// LevelTargets: 'GiGridProbeLevelTargets[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IGiGridProbeLevelTargets?> LevelTargets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
