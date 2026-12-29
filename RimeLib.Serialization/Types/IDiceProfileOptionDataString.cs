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
	/// DiceProfileOptionDataString, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceProfileOptionDataString :
		IProfileOptionDataString
	{
		/// <remarks>
		/// ResetValueTweakable: 'TweakableInt' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 0 } in Glacier, Kingston.<br/>
		/// </remarks>
		ITweakableInt ResetValueTweakable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
