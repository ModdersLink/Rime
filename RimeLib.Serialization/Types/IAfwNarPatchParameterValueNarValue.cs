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
	/// AfwNarPatchParameterValueNarValue, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// Default of AfwNarPatchParameterValue.RunOnce: true in FC25, FC26.<br/>
	/// </remarks>
	public interface IAfwNarPatchParameterValueNarValue :
		IAfwNarPatchParameterValue
	{
		/// <remarks>
		/// NarValue: 'BoxedValueRef' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// </remarks>
		BoxedValueRef NarValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
