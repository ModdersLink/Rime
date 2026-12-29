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
	/// DebugConsoleCommandControllerData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of ExtendedControllerData.ActionHandler: false in Contact.<br/>
	/// </remarks>
	public interface IDebugConsoleCommandControllerData :
		ILogicControllerData
	{
		/// <remarks>
		/// Commands: 'CString[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<string> Commands
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
