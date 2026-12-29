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
	/// BFUIPartyVoipEntryWidgetEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFUIPartyVoipEntryWidgetEntityData :
		IDiceUIWidgetEntityData
	{
		/// <remarks>
		/// VisibilityLayerMapping: 'OutlineItemMappingInfo' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { _field_0xd306c716: "", ItemId: 0, IgnoreMapping: false } in Glacier, { ItemId: 0, IgnoreMapping: false } in Kingston.<br/>
		/// </remarks>
		IOutlineItemMappingInfo VisibilityLayerMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TalkingMemberNameElementMappings: 'OutlineItemMappingInfo[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IOutlineItemMappingInfo> TalkingMemberNameElementMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
