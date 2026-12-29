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
	/// CraniumInputEntityData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumInputEntityData :
		IEntityData
	{
		/// <remarks>
		/// CraniumInputs: 'CraniumInputs' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { BlinkAnimationHotKey: 26, PadCursorSensitivity: 1.0, BodyPrefixHotKey: 48, ControllersEnableHotKey: 46, NextAnimationHotKey: 27, RoundAngularHotKey: 29, LeftRightToggleHotKey: 42, ControllerSymmetryHotKey: 50 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumInputs CraniumInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
