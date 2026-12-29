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
	/// ShaderLiveBuildAsset, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IShaderLiveBuildAsset :
		IAsset
	{
		/// <remarks>
		/// Request: 'LiveBuildRequest' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { Version: 0, Permutations: null, ShaderStateAssets: null } in Beyond, Excalibur, FC25, Kingston, Madden25, Talladega, { ShaderStateAssets: null, InactivePermutations: null, Version: 0, Permutations: null, ApplicationInstanceName: "", ConfigGuid: "00000000-0000-0000-0000-000000000000" } in Dingo, { ShaderStateAssets: null, Version: 0, Permutations: null, ApplicationInstanceName: "", InactivePermutations: null, ConfigGuid: "00000000-0000-0000-0000-000000000000" } in Dingo_1.0.32.5, { ApplicationInstanceName: "", Version: 0, Permutations: null, InactivePermutations: null, ShaderStateAssets: null } in FC26, { Permutations: null, ApplicationInstanceName: "", Version: 0, InactivePermutations: null, ShaderStateAssets: null, ConfigGuid: "00000000-0000-0000-0000-000000000000" } in Glacier, { Version: 0, ShaderStateAssets: null, Permutations: null } in Morrison.<br/>
		/// </remarks>
		ILiveBuildRequest Request
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAllAdditionalData: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool IsAllAdditionalData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
