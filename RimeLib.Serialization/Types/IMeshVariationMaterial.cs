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
	/// MeshVariationMaterial, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IMeshVariationMaterial
	{
		/// <summary>
		/// The type of MeshVariationMaterial.Textures, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IShaderBlockTexture&gt;: 'ShaderBlockTexture[]' from Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// IList&lt;IAppearanceShaderBlockTexture&gt;: 'AppearanceShaderBlockTexture[]' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union TexturesUnion(IList<IShaderBlockTexture>, IList<IAppearanceShaderBlockTexture>);

		/// <summary>
		/// The type of MeshVariationMaterial.Vecs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IShaderBlockVec&gt;: 'ShaderBlockVec[]' from Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// IList&lt;IAppearanceShaderBlockVec&gt;: 'AppearanceShaderBlockVec[]' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union VecsUnion(IList<IShaderBlockVec>, IList<IAppearanceShaderBlockVec>);

		/// <summary>
		/// The type of MeshVariationMaterial.Bools, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IShaderBlockBool&gt;: 'ShaderBlockBool[]' from Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// IList&lt;IAppearanceShaderBlockBool&gt;: 'AppearanceShaderBlockBool[]' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union BoolsUnion(IList<IShaderBlockBool>, IList<IAppearanceShaderBlockBool>);

		/// <remarks>
		/// GeneratedTextures: 'ShaderBlockGeneratedTexture[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IShaderBlockGeneratedTexture> GeneratedTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Textures: 'ShaderBlockTexture[]' in Beyond, Excalibur, Morrison, Roboto, Talladega, 'AppearanceShaderBlockTexture[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		TexturesUnion Textures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vecs: 'ShaderBlockVec[]' in Beyond, Excalibur, Morrison, Roboto, Talladega, 'AppearanceShaderBlockVec[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		VecsUnion Vecs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bools: 'ShaderBlockBool[]' in Beyond, Excalibur, Morrison, Roboto, Talladega, 'AppearanceShaderBlockBool[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		BoolsUnion Bools
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialHashName: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		uint MaterialHashName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x16b52506: 'AppearanceShaderBlockVec[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IAppearanceShaderBlockVec> _field_0x16b52506
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EsBlock: 'ParamDbBlockHandle' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IParamDbBlockHandle EsBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Conditionals: 'AppearanceShaderBlockConditional[]' in Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26.<br/>
		/// </remarks>
		IList<IAppearanceShaderBlockConditional> Conditionals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalVecs: 'AppearanceShaderBlockVec[]' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		IList<IAppearanceShaderBlockVec> ExternalVecs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EsGeneratedTextures: 'ShaderBlockGeneratedTexture[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IShaderBlockGeneratedTexture> EsGeneratedTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
