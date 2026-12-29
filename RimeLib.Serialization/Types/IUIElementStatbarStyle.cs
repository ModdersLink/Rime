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
	/// UIElementStatbarStyle, declared in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUIElementStatbarStyle :
		IBFUILegacyElementStyle,
		IUIElementStyle
	{
		/// <summary>
		/// The type of UIElementStatbarStyle.RectFill, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBFUILegacyElementFillData?: 'BFUILegacyElementFillData' from Casablanca, Tunguska.<br/>
		/// IUIElementFillData?: 'UIElementFillData' from Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		public union RectFillUnion(IBFUILegacyElementFillData?, IUIElementFillData?);

		/// <summary>
		/// The type of UIElementStatbarStyle.BarFill, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBFUILegacyElementFillData?: 'BFUILegacyElementFillData' from Casablanca, Tunguska.<br/>
		/// IUIElementFillData?: 'UIElementFillData' from Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		public union BarFillUnion(IBFUILegacyElementFillData?, IUIElementFillData?);

		/// <remarks>
		/// RectFill: 'BFUILegacyElementFillData' in Casablanca, Tunguska, 'UIElementFillData' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		RectFillUnion RectFill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BarFill: 'BFUILegacyElementFillData' in Casablanca, Tunguska, 'UIElementFillData' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		BarFillUnion BarFill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalAlignment: 'UIElementAlignment' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		UIElementAlignment HorizontalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
