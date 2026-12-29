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
	/// UICommanderStatusWidgetData, declared in Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUICommanderStatusWidgetData :
		IBFUIWidgetEntityData
	{
		/// <summary>
		/// The type of UICommanderStatusWidgetData.BackgroundFillData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFillData?: 'UIElementFillData' from PVZGW1, Warsaw.<br/>
		/// IBFUILegacyElementFillData?: 'BFUILegacyElementFillData' from Tunguska.<br/>
		/// </remarks>
		public union BackgroundFillDataUnion(IUIElementFillData?, IBFUILegacyElementFillData?);

		/// <remarks>
		/// BackgroundFillData: 'UIElementFillData' in PVZGW1, Warsaw, 'BFUILegacyElementFillData' in Tunguska.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		BackgroundFillDataUnion BackgroundFillData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameTextXOffset: 'Float32' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 32.0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float NameTextXOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoipIconXOffset: 'Float32' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 5.0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float VoipIconXOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
