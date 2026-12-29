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
	/// DeletionRequestData, declared in FC25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25.<br/>
	/// </remarks>
	public interface IDeletionRequestData :
		IEntityData
	{
		/// <remarks>
		/// StorageItemId: 'Guid' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in FC25.<br/>
		/// </remarks>
		Guid StorageItemId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
