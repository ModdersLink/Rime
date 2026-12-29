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
	/// LoadoutSlotUIEntry, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ILoadoutSlotUIEntry :
		IUISimpleStateSelectorChildItem
	{
		/// <remarks>
		/// Equipment: 'LoadoutEquipmentUIEntry' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ILoadoutEquipmentUIEntry? Equipment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Slot: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		int Slot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadoutEquipmentEntries: 'LoadoutEquipmentUIEntry[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ILoadoutEquipmentUIEntry?> LoadoutEquipmentEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockedDescription: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string LockedDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TitleLocalizedStringId: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		int TitleLocalizedStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmptySlotTexture: 'TextureAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ITextureAsset? EmptySlotTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasNew: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasNew
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Locked: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool Locked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsEmpty: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool IsEmpty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Loading: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool Loading
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
