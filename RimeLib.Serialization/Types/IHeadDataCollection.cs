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
	/// HeadDataCollection, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IHeadDataCollection :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// HeadLookup: 'HeadLookupMeta[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IHeadLookupMeta> HeadLookup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Slots: 'AppearanceSlot[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IAppearanceSlot?> Slots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkullCapSlot: 'AppearanceSlot' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IAppearanceSlot? SkullCapSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodyDiffuseInterface: 'AppearanceShaderInterface' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Slots: null, MaterialName: "", SlotMaterials: null, MaterialHash: 0, ShaderParameterHandle: 0, IsTextureParam: false } in Contact.<br/>
		/// </remarks>
		IAppearanceShaderInterface BodyDiffuseInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodySSSInterface: 'AppearanceShaderInterface' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Slots: null, MaterialName: "", SlotMaterials: null, MaterialHash: 0, ShaderParameterHandle: 0, IsTextureParam: false } in Contact.<br/>
		/// </remarks>
		IAppearanceShaderInterface BodySSSInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodyMaskInterface: 'AppearanceShaderInterface' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Slots: null, MaterialName: "", SlotMaterials: null, MaterialHash: 0, ShaderParameterHandle: 0, IsTextureParam: false } in Contact.<br/>
		/// </remarks>
		IAppearanceShaderInterface BodyMaskInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Heads: 'HeadAppearanceData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IHeadAppearanceData?> Heads
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadTextures: 'HeadTextureCollection' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IHeadTextureCollection? HeadTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
