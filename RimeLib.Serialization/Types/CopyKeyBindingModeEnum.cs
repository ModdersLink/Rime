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
	/// CopyKeyBindingModeEnum, declared in MOHW.
	/// General enum: its values are not any game's values, each game's enum maps to it by member name.
	/// </summary>
	public enum CopyKeyBindingModeEnum
	{
		/// <remarks>MOHW: 0.</remarks>
		CKBM_CopyAllInputs,

		/// <remarks>MOHW: 1.</remarks>
		CKBM_CopyAllButPadInputs,

		/// <remarks>MOHW: 2.</remarks>
		CKBM_NoPadAndPositiveKeyboardKeysOnly,

		/// <remarks>MOHW: 3.</remarks>
		CKBM_NoPadAndNegatedKeyboardKeysAsPositiveOnly
	}
}
