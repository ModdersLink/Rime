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
	/// StateControllerData, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IStateControllerData :
		IEntityData
	{
		/// <remarks>
		/// InitialStateDisplayProperty: 'CString' in Contact, Morrison.<br/>
		/// Flags: LayoutImmutable in Contact, Morrison.<br/>
		/// Default: "" in Contact, Morrison.<br/>
		/// </remarks>
		string InitialStateDisplayProperty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// States: 'ControllerState[]' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IList<IControllerState?> States
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialState: 'ControllerState' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IControllerState? InitialState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transitions: 'StateTransition[]' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IList<IStateTransition?> Transitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireEventsOnInitialization: 'Boolean' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: true in Contact, Morrison.<br/>
		/// </remarks>
		bool FireEventsOnInitialization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapOnInvalidTransitions: 'Boolean' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: false in Contact, Morrison.<br/>
		/// </remarks>
		bool SnapOnInvalidTransitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugName: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string DebugName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
