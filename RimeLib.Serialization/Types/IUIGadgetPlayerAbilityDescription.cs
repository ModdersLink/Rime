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
	/// UIGadgetPlayerAbilityDescription, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IUIGadgetPlayerAbilityDescription :
		IUIPlayerAbilityDescription
	{
		/// <remarks>
		/// DynamicVehicleWidgetData: 'BFUIDynamicVehicleWidgetData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { MainIcon: null, Seats: null, TurretMaskIcon: null, TurretIcon: null, _field_0xca308a21: { X: 0.0, Y: 0.0 }, TurretIconPositionOffset: { X: 0.0, Y: 0.0 }, TurretIconRotationOffset: 0.0, TurretSeatIndex: 0 } in Glacier.<br/>
		/// </remarks>
		IBFUIDynamicVehicleWidgetData DynamicVehicleWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClassDetailsImage: 'TextureAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ITextureAsset? ClassDetailsImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6a775bf0: 'LocalizedStringId[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ILocalizedStringId?> _field_0x6a775bf0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TypeSvgIcon: 'SvgImage' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISvgImage? TypeSvgIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
