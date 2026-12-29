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
	/// TweakableSparseBoolSettingNode, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ITweakableSparseBoolSettingNode :
		ITweakableValueSettingNode
	{
		/// <remarks>
		/// DefaultValue: 'SparseBoolArrayData' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Values: null, ArraySize: 3, Default: false } in Glacier, Kingston.<br/>
		/// </remarks>
		ISparseBoolArrayData DefaultValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
