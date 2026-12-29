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
	/// SurfaceShaderTextureCompositeEntityData, declared in FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface ISurfaceShaderTextureCompositeEntityData :
		IEntityData
	{
		/// <remarks>
		/// Shader: 'SurfaceShaderInstanceDataStruct' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Default: { ConditionalParameters: null, Shader: null, TextureParameters: null, VectorParameters: null, SurfaceShaderName: "", BoolParameters: null, VectorArrayParameters: null } in FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		ISurfaceShaderInstanceDataStruct Shader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureSliceIndexShaderParameterName: 'CString' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, Talladega, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		string TextureSliceIndexShaderParameterName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputTextureData: 'SurfaceShaderOutputTextureData[]' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<ISurfaceShaderOutputTextureData> OutputTextureData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Width: 'Int32' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		int Width
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSlicesPerDrawCall: 'Int32' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 1 in FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		int MaxSlicesPerDrawCall
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureType: 'TextureType' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		TextureType TextureType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Depth: 'Int32' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 1 in FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		int Depth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Height: 'Int32' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		int Height
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryLane: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25.<br/>
		/// </remarks>
		bool SecondaryLane
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReleasePrimaryLaneResources: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: true in FC25, FC26.<br/>
		/// </remarks>
		bool ReleasePrimaryLaneResources
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EsParameters: 'ShaderParameterBlockEntryData[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<IShaderParameterBlockEntryData> EsParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpressionShaderKey: 'UInt64' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// </remarks>
		ulong ExpressionShaderKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EsTextureToRgtPairs: 'EsTextureToRgtTexturePair[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<IEsTextureToRgtTexturePair> EsTextureToRgtPairs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
