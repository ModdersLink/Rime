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
	/// ListenTrigger_MessageFromSchematics, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ListenTrigger.ListenTriggerType: 61 in Madden25, 64 in Madden26.<br/>
	/// </remarks>
	public interface IListenTrigger_MessageFromSchematics :
		IListenTrigger
	{
		/// <remarks>
		/// InterfaceIdSelector: 'MiniGameSchematicsInterfaceIdSelector' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IMiniGameSchematicsInterfaceIdSelector? InterfaceIdSelector
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
