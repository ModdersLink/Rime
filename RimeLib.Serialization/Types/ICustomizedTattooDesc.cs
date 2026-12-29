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
	/// CustomizedTattooDesc, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ICustomizedTattooDesc :
		ICustomizedParameterDesc
	{
		/// <remarks>
		/// HeadOptions: 'HeadDataCollection[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IHeadDataCollection?> HeadOptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureInterface: 'AppearanceShaderInterface' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Slots: null, MaterialName: "", SlotMaterials: null, MaterialHash: 0, ShaderParameterHandle: 0, IsTextureParam: false } in Contact.<br/>
		/// </remarks>
		IAppearanceShaderInterface TextureInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UVInterface: 'AppearanceShaderInterface' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Slots: null, MaterialName: "", SlotMaterials: null, MaterialHash: 0, ShaderParameterHandle: 0, IsTextureParam: false } in Contact.<br/>
		/// </remarks>
		IAppearanceShaderInterface UVInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Choices: 'AtlasChoice2d[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IAtlasChoice2d> Choices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
