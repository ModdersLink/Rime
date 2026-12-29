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
	/// ControlStateChanged, declared in FC25, FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IControlStateChanged
	{
		/// <remarks>
		/// EntityHandle: 'EcsEntityHandle' in FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden26.<br/>
		/// Default: { State: 0 } in FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IEcsEntityHandle EntityHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Result: 'ControlStateResult' in FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden26.<br/>
		/// Default: { Pressed: false, Hovered: false, InputEnabled: false, Focusable: false, Focused: false } in FC25, FC26, Madden26, { Hovered: false, InputEnabled: false, Pressed: false, Focusable: false, Focused: false } in Glacier.<br/>
		/// </remarks>
		IControlStateResult Result
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
