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
	/// UITickerWidgetData, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IUITickerWidgetData :
		IPVZUIWidgetEntityData,
		IPVZUILegacyAutoWidgetEntityData
	{
		/// <summary>
		/// The type of UITickerWidgetData.TickerBlueprint, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIWidgetBlueprint?: 'UIWidgetBlueprint' from PVZGW2.<br/>
		/// IRimeWidgetBlueprint?: 'RimeWidgetBlueprint' from PVZGW3.<br/>
		/// </remarks>
		public union TickerBlueprintUnion(IUIWidgetBlueprint?, IRimeWidgetBlueprint?);

		/// <remarks>
		/// TickerBlueprint: 'UIWidgetBlueprint' in PVZGW2, 'RimeWidgetBlueprint' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		TickerBlueprintUnion TickerBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNumTickers: 'UInt32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 10 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		uint MaxNumTickers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
