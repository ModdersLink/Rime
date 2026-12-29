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
	/// BWHeadAssignAppearancePresetEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWHeadAssignAppearancePresetEntityData :
		IAssignAppearancePresetEntityData
	{
		/// <remarks>
		/// SlotsToPushToBody: 'AppearanceSlot[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IAppearanceSlot?> SlotsToPushToBody
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
