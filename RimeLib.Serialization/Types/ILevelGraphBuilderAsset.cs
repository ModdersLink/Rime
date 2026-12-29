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
	/// LevelGraphBuilderAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ILevelGraphBuilderAsset :
		IExecutionGraphBuilderAsset,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ExecutionGraphAssets: 'PerRealmExecutionGraph[]' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		new IList<IPerRealmExecutionGraph> ExecutionGraphAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
