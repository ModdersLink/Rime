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
	/// AppearanceVec4Override, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IAppearanceVec4Override
	{
		/// <remarks>
		/// Value: 'Vec4' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Contact.<br/>
		/// </remarks>
		IVec4 Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterId: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		int ParameterId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderInterface: 'AppearanceShaderInterface' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Slots: null, MaterialName: "", SlotMaterials: null, MaterialHash: 0, ShaderParameterHandle: 0, IsTextureParam: false } in Contact.<br/>
		/// </remarks>
		IAppearanceShaderInterface ShaderInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
