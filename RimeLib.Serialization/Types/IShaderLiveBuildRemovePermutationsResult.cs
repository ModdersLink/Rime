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
	/// ShaderLiveBuildRemovePermutationsResult, declared in FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IShaderLiveBuildRemovePermutationsResult :
		IDataContainer
	{
		/// <remarks>
		/// MissingPermutations: 'LiveBuildPermutation[]' in FC26, Glacier, Madden26.<br/>
		/// Flags: none in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<ILiveBuildPermutation> MissingPermutations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
