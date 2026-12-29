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
	/// KeyboardSettingsProviderEntityData, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IKeyboardSettingsProviderEntityData :
		IMenuPanelItemProviderEntityData
	{
		/// <remarks>
		/// ActionMapIds: 'CString[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<string> ActionMapIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockedKeyIds: 'InputDeviceKeys[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<InputDeviceKeys> LockedKeyIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedDeviceType: 'Int32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		int SelectedDeviceType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
