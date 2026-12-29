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
	/// CustomizedShaderDesc, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ICustomizedShaderDesc :
		ICustomizedParameterDesc
	{
		/// <remarks>
		/// AppearanceShaderInterface: 'AppearanceShaderInterface' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Slots: null, MaterialName: "", SlotMaterials: null, MaterialHash: 0, ShaderParameterHandle: 0, IsTextureParam: false } in Contact.<br/>
		/// </remarks>
		IAppearanceShaderInterface AppearanceShaderInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
