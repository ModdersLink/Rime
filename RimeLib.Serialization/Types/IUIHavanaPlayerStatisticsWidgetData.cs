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
	/// UIHavanaPlayerStatisticsWidgetData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IUIHavanaPlayerStatisticsWidgetData :
		IUIHavanaTableWidgetData
	{
		/// <remarks>
		/// StatList: 'UIHavanaStatisticEntry[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IUIHavanaStatisticEntry> StatList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
