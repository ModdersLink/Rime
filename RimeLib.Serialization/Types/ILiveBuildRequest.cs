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
	/// LiveBuildRequest, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface ILiveBuildRequest
	{
		/// <summary>
		/// The type of LiveBuildRequest.ShaderStateAssets, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;Guid&gt;: 'Guid[]' from Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// IList&lt;IShaderStateAssetIdData&gt;: 'ShaderStateAssetIdData[]' from Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union ShaderStateAssetsUnion(IList<Guid>, IList<IShaderStateAssetIdData>);

		/// <remarks>
		/// Version: 'UInt64' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		ulong Version
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Permutations: 'LiveBuildPermutation[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<ILiveBuildPermutation> Permutations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderStateAssets: 'Guid[]' in Beyond, Excalibur, Kingston, Morrison, Talladega, 'ShaderStateAssetIdData[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		ShaderStateAssetsUnion ShaderStateAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InactivePermutations: 'LiveBuildPermutation[]' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<ILiveBuildPermutation> InactivePermutations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplicationInstanceName: 'CString' in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		string ApplicationInstanceName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfigGuid: 'Guid' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		Guid ConfigGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
