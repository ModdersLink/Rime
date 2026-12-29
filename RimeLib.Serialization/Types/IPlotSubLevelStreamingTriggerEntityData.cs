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
	/// PlotSubLevelStreamingTriggerEntityData, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IPlotSubLevelStreamingTriggerEntityData :
		ISubLevelStreamingTriggerEntityData
	{
		/// <remarks>
		/// StateUpdatePolicy: 'PlotStreamingStateUpdatePolicy' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0 in Contact, DAI.<br/>
		/// </remarks>
		PlotStreamingStateUpdatePolicy StateUpdatePolicy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeStates: 'SubLevelStreamingTriggerState[]' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IList<ISubLevelStreamingTriggerState> RuntimeStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
