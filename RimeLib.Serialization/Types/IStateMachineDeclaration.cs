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
	/// StateMachineDeclaration, declared in Glacier, Kingston, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston, Roboto.<br/>
	/// </remarks>
	public interface IStateMachineDeclaration :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// StartState: 'CString' in Glacier, Kingston, Roboto.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston, Roboto.<br/>
		/// Default: "" in Glacier, Kingston, Roboto.<br/>
		/// </remarks>
		string StartState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InStateProperties: 'InStateProperty[]' in Glacier, Kingston, Roboto.<br/>
		/// Flags: none in Glacier, Kingston, Roboto.<br/>
		/// </remarks>
		IList<IInStateProperty> InStateProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transitions: 'Transitions[]' in Glacier, Kingston, Roboto.<br/>
		/// Flags: none in Glacier, Kingston, Roboto.<br/>
		/// </remarks>
		IList<ITransitions> Transitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// States: 'State[]' in Glacier, Kingston, Roboto.<br/>
		/// Flags: none in Glacier, Kingston, Roboto.<br/>
		/// </remarks>
		IList<IState?> States
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputEvents: 'StateEvent[]' in Glacier, Kingston, Roboto.<br/>
		/// Flags: none in Glacier, Kingston, Roboto.<br/>
		/// </remarks>
		IList<IStateEvent?> InputEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputEvents: 'StateEvent[]' in Glacier, Kingston, Roboto.<br/>
		/// Flags: none in Glacier, Kingston, Roboto.<br/>
		/// </remarks>
		IList<IStateEvent?> OutputEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
