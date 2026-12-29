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
	/// UIApplyInventoryItemWidgetData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IUIApplyInventoryItemWidgetData :
		IBFUIWidgetEntityData
	{
		/// <remarks>
		/// DummyListData: 'CString[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<string> DummyListData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextListFont: 'UIElementFontStyle' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUIElementFontStyle? TextListFont
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotFillStyle: 'UIElementButtonStyle' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUIElementButtonStyle? SlotFillStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LabelStyle: 'UIElementButtonStyle' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUIElementButtonStyle? LabelStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PurchaseTimeoutTime: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 4.0 in Havana.<br/>
		/// </remarks>
		float PurchaseTimeoutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PurchaseFailedPopupMessageTitle: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "ID_M_PURCHASEFAILURE_TITLE" in Havana.<br/>
		/// </remarks>
		string PurchaseFailedPopupMessageTitle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PurchaseFailedPopupMessage: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "ID_M_PURCHASEFAILURE_TIMEOUT" in Havana.<br/>
		/// </remarks>
		string PurchaseFailedPopupMessage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
