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
	/// AttribGroupRuntime_gp_haptics, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IAttribGroupRuntime_gp_haptics :
		IAttribGroupRuntime
	{
		/// <remarks>
		/// gp_haptics_rumble: 'AttribSchema_gp_haptics_rumble' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAttribSchema_gp_haptics_rumble? gp_haptics_rumble
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// gp_haptics_triggers: 'AttribSchema_gp_haptics_triggers' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAttribSchema_gp_haptics_triggers? gp_haptics_triggers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
