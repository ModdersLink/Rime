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
	/// ResearchCategorySourceData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IResearchCategorySourceData
	{
		/// <remarks>
		/// ItemTypes: 'ItemType[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ItemType> ItemTypes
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
		/// Description: 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StringId: 0 } in Contact.<br/>
		/// </remarks>
		ILocalizedStringReference Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoodImage: 'TextureAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ITextureAsset? MoodImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubItemsArePurchasable: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool SubItemsArePurchasable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
