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
	/// MECSMAction_StartScanner, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMECSMAction_StartScanner :
		IMECSMClientAction
	{
		/// <remarks>
		/// ScanningProperties: 'ScanningProperties' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IScanningProperties? ScanningProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerScan: 'BoolProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBoolProvider? TriggerScan
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
