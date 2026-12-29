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
	/// MissionsTrackedActionsAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IMissionsTrackedActionsAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ObjectiveTrackedActions: 'LockdownObjective[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ILockdownObjective?> ObjectiveTrackedActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
