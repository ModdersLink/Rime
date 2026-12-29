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
	/// MECSMAction_StartMantle, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMECSMAction_StartMantle :
		IMECSMClientAction
	{
		/// <remarks>
		/// MantleState: 'CSMStateReference' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ICSMStateReference? MantleState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsVaulting: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool IsVaulting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
