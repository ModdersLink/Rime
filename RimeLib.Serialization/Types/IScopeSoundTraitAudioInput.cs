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
	/// ScopeSoundTraitAudioInput, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IScopeSoundTraitAudioInput
	{
		/// <remarks>
		/// Enter: 'ScopeSoundTraitEnterEvent' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { __LastTriggered: 0, IsFirst: false } in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IScopeSoundTraitEnterEvent Enter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Exit: 'AudioGraphEventBase' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { __LastTriggered: 0 } in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IAudioGraphEventBase Exit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// status: 'ScopeSoundTraitStatus' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		ScopeSoundTraitStatus status
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Status: 'ScopeSoundTraitStatus' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		ScopeSoundTraitStatus Status
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
