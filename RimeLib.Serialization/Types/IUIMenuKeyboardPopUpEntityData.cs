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
	/// UIMenuKeyboardPopUpEntityData, declared in Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IUIMenuKeyboardPopUpEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of UIMenuKeyboardPopUpEntityData.KeyboardType, which differs between games.
		/// </summary>
		/// <remarks>
		/// KeyboardInputType: 'KeyboardInputType' from Genesis, Roboto.<br/>
		/// int: 'Int32' from Jupiter.<br/>
		/// </remarks>
		public union KeyboardTypeUnion(KeyboardInputType, int);

		/// <remarks>
		/// KeyboardDescription: 'CString' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: "" in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		string KeyboardDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeyboardTitle: 'CString' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: "" in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		string KeyboardTitle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialText: 'CString' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: "" in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		string InitialText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeyboardMaxLength: 'Int32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 128 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		int KeyboardMaxLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeyboardType: 'KeyboardInputType' in Genesis, Roboto, 'Int32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		KeyboardTypeUnion KeyboardType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalizeMessage: 'Boolean' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: true in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		bool LocalizeMessage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPassword: 'Boolean' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: false in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		bool IsPassword
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AcceptStringId: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "ID_ACCEPT" in Jupiter.<br/>
		/// </remarks>
		string AcceptStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeclineStringId: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "ID_DECLINE" in Jupiter.<br/>
		/// </remarks>
		string DeclineStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasDecline: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: false in Jupiter.<br/>
		/// </remarks>
		bool HasDecline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
