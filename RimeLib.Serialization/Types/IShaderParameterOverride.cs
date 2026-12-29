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
	/// ShaderParameterOverride, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface IShaderParameterOverride
	{
		/// <summary>
		/// The type of ShaderParameterOverride.TextureValue, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITextureAsset?: 'TextureAsset' from Casablanca.<br/>
		/// ITextureBaseAsset?: 'TextureBaseAsset' from Kingston.<br/>
		/// </remarks>
		public union TextureValueUnion(ITextureAsset?, ITextureBaseAsset?);

		/// <remarks>
		/// ColorValue: 'Vec4' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Casablanca, { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec4 ColorValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vec4Value: 'Vec4' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Casablanca, { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec4 Vec4Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterType: 'ShaderParameterOverrideType' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0 in Casablanca, Kingston.<br/>
		/// </remarks>
		ShaderParameterOverrideType ParameterType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Casablanca, Kingston.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: "" in Casablanca, Kingston.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatValue: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float FloatValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureValue: 'TextureAsset' in Casablanca, 'TextureBaseAsset' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		TextureValueUnion TextureValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoolValue: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool BoolValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
