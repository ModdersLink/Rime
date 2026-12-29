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
	/// MECraftingProgressionNode, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMECraftingProgressionNode :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// NodeHash: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		uint NodeHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayName: 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StringId: 0 } in Contact.<br/>
		/// </remarks>
		ILocalizedStringReference DisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayDescription: 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StringId: 0 } in Contact.<br/>
		/// </remarks>
		ILocalizedStringReference DisplayDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResearchDisplayTexture: 'TextureAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ITextureAsset? ResearchDisplayTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
