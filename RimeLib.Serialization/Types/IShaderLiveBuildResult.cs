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
	/// ShaderLiveBuildResult, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IShaderLiveBuildResult :
		IDataContainer
	{
		/// <summary>
		/// The type of ShaderLiveBuildResult.Permutations, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x064bdf21?: '_type_0x064bdf21' from Dingo.<br/>
		/// I_type_0x1c763762?: '_type_0x1c763762' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union PermutationsUnion(I_type_0x064bdf21?, I_type_0x1c763762?);

		/// <remarks>
		/// PatchData: 'UInt8[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<byte> PatchData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Permutations: '_type_0x064bdf21' in Dingo, '_type_0x1c763762' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		PermutationsUnion Permutations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SerialNo: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		uint SerialNo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemovePermutations: 'ShaderLiveBuildRemovePermutationsResult' in FC26, Glacier, Madden26.<br/>
		/// Flags: none in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IShaderLiveBuildRemovePermutationsResult? RemovePermutations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
