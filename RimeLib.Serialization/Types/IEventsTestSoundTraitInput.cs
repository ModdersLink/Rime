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
	/// EventsTestSoundTraitInput, declared in FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IEventsTestSoundTraitInput
	{
		/// <remarks>
		/// Event1: 'EventsTestSoundTraitEvent' in FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: { VectorValue: { x: 0.0, y: 0.0, z: 0.0 }, DoubleValue: 0.0, __LastTriggered: 0, FloatValue: 0.0 } in FC26, Madden26, { VectorValue: { X: 0.0, Y: 0.0, Z: 0.0 }, DoubleValue: 0.0, __LastTriggered: 0, FloatValue: 0.0 } in Glacier.<br/>
		/// </remarks>
		IEventsTestSoundTraitEvent Event1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Event0: 'AudioGraphEventBase' in FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: { __LastTriggered: 0 } in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IAudioGraphEventBase Event0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
