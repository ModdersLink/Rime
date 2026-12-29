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
	/// TransitionLevelDescriptionComponent, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ITransitionLevelDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <remarks>
		/// DefaultTransitionStartPointName: 'TransitionStartPointName' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { TransitionName: "" } in Morrison.<br/>
		/// </remarks>
		ITransitionStartPointName DefaultTransitionStartPointName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransitionStates: 'TransitionStateRuntimeInfo[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ITransitionStateRuntimeInfo> TransitionStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransitionManagedSublevels: 'CString[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<string> TransitionManagedSublevels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultTransitionPoint: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string DefaultTransitionPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
