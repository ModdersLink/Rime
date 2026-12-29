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
	/// FusionMaterialOverride, declared in Beyond, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Talladega.<br/>
	/// </remarks>
	public interface IFusionMaterialOverride :
		IDataContainer
	{
		/// <remarks>
		/// FusionShaderParameters: 'FusionShaderParameter[]' in Beyond, Talladega.<br/>
		/// Flags: none in Beyond, Talladega.<br/>
		/// </remarks>
		IList<IFusionShaderParameter?> FusionShaderParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstSourceMaterialName: 'CString' in Beyond, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Talladega.<br/>
		/// Default: "" in Beyond, Talladega.<br/>
		/// </remarks>
		string FirstSourceMaterialName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureParameters: 'FusionTextureShaderParameter[]' in Beyond, Talladega.<br/>
		/// Flags: none in Beyond, Talladega.<br/>
		/// </remarks>
		IList<IFusionTextureShaderParameter?> TextureParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoolParameters: 'FusionBoolShaderParameter[]' in Beyond, Talladega.<br/>
		/// Flags: none in Beyond, Talladega.<br/>
		/// </remarks>
		IList<IFusionBoolShaderParameter?> BoolParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppearanceShaderPreset: 'AppearanceShaderPreset' in Beyond, Talladega.<br/>
		/// Flags: none in Beyond, Talladega.<br/>
		/// </remarks>
		IAppearanceShaderPreset? AppearanceShaderPreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceShaderName: 'CString' in Beyond, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Talladega.<br/>
		/// Default: "" in Beyond, Talladega.<br/>
		/// </remarks>
		string SurfaceShaderName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VectorParameters: 'FusionVectorShaderParameter[]' in Beyond, Talladega.<br/>
		/// Flags: none in Beyond, Talladega.<br/>
		/// </remarks>
		IList<IFusionVectorShaderParameter?> VectorParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
