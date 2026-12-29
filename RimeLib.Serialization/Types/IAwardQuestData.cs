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
	/// AwardQuestData, declared in PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2.<br/>
	/// Default of AwardData.ActiveOnCreation: false in PVZGW2.<br/>
	/// </remarks>
	public interface IAwardQuestData :
		IAwardData
	{
		/// <remarks>
		/// QuestCategory: 'QuestCategory' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 0 in PVZGW2.<br/>
		/// </remarks>
		IQuestCategory QuestCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsEpic: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		bool IsEpic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
