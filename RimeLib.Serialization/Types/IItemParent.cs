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
	/// ItemParent, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Morrison.<br/>
	/// </remarks>
	public interface IItemParent
	{
		/// <remarks>
		/// ParentGuid: 'Guid' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Morrison.<br/>
		/// </remarks>
		Guid ParentGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentArchetype: 'CharacterArchetype' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Id: 0 } in Morrison.<br/>
		/// </remarks>
		ICharacterArchetype ParentArchetype
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentUid: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint ParentUid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachmentType: 'ItemAttachmentType' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		ItemAttachmentType AttachmentType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
