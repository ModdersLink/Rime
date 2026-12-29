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
	/// AIDebugActionKey, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface IAIDebugActionKey
	{
		/// <remarks>
		/// Key: 'AIDebugKeyAction' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { AxisKey: 0, KeyActionType: 0, KeyboardKey: 0, MouseKey: 0, AxisPositive: true } in Glacier.<br/>
		/// </remarks>
		IAIDebugKeyAction Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeyType: 'AIDebugActionType' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		AIDebugActionType KeyType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
