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
	/// MEPassiveSkillItemData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of ItemData.ItemType: 15 in Contact.<br/>
	/// Default of ItemData.IsStackable: false in Contact.<br/>
	/// </remarks>
	public interface IMEPassiveSkillItemData :
		IItemData
	{
		/// <remarks>
		/// BaseStats: 'BWStatElement[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IBWStatElement> BaseStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stats: 'BWStatAggragationElement[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IBWStatAggragationElement> Stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatusEffectsAppliedOnEquip: 'BWTimeline[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IBWTimeline?> StatusEffectsAppliedOnEquip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
