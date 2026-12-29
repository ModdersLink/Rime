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
	/// TutorialStep, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ITutorialStep :
		IDataContainer
	{
		/// <remarks>
		/// StepText: 'BWLocalizedStringReference' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { StringId: 0 } in Beyond.<br/>
		/// </remarks>
		IBWLocalizedStringReference StepText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasCustomVisial: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasCustomVisial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
