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
	/// KeyBindingAction, declared in Beyond, Incom, Morrison, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IKeyBindingAction :
		IDataContainer
	{
		/// <summary>
		/// The type of KeyBindingAction.Name, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocalizedString?: 'LocalizedString' from Incom, Walrus.<br/>
		/// string: 'CString' from Whiteshark.<br/>
		/// </remarks>
		public union NameUnion(ILocalizedString?, string);

		/// <remarks>
		/// InputMarkupString: 'CString' in Beyond, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: "" in Beyond, Morrison.<br/>
		/// </remarks>
		string InputMarkupString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionMapId: 'CString' in Beyond, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: "" in Beyond, Morrison.<br/>
		/// </remarks>
		string ActionMapId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionIndex: 'Int32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		int ActionIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeviceType: 'InputDeviceType' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		InputDeviceType DeviceType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasConflict: 'Boolean' in Beyond, Incom, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison.<br/>
		/// Default: false in Beyond, Incom, Morrison.<br/>
		/// </remarks>
		bool HasConflict
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasModifierKey: 'Boolean' in Beyond, Incom, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison.<br/>
		/// Default: false in Beyond, Incom, Morrison.<br/>
		/// </remarks>
		bool HasModifierKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanRebind: 'Boolean' in Beyond, Incom, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison.<br/>
		/// Default: false in Beyond, Incom, Morrison.<br/>
		/// </remarks>
		bool CanRebind
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasAction: 'Boolean' in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// Default: false in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool HasAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasImage: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool HasImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasMatchingAxis: 'Boolean' in Beyond, Incom, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison.<br/>
		/// Default: false in Beyond, Incom, Morrison.<br/>
		/// </remarks>
		bool HasMatchingAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasEmptyActionAtIndex: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool HasEmptyActionAtIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDefaultBinding: 'Boolean' in Beyond, Incom, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison.<br/>
		/// Default: false in Beyond, Incom, Morrison.<br/>
		/// </remarks>
		bool IsDefaultBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'LocalizedString' in Incom, Walrus, 'CString' in Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		NameUnion Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Icon: 'SvgImage' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ISvgImage? Icon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModifierName: 'LocalizedString' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ILocalizedString? ModifierName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeviceIdName: 'LocalizedString' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ILocalizedString? DeviceIdName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeviceIdIcon: 'SvgImage' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ISvgImage? DeviceIdIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModifierIcon: 'SvgImage' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ISvgImage? ModifierIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasIcon: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool HasIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasKeyboardAction: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool HasKeyboardAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasMouseAction: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool HasMouseAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasPadAction: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool HasPadAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasJoystickAction: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool HasJoystickAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasDeviceId: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool HasDeviceId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasDeviceIdIcon: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool HasDeviceIdIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasModifierIcon: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool HasModifierIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasSpecificDeviceBinding: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool HasSpecificDeviceBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
