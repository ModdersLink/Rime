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
	/// Transitions, declared in Glacier, Kingston, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston, Roboto.<br/>
	/// </remarks>
	public interface ITransitions
	{
		/// <remarks>
		/// Transitions: 'Transition[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<ITransition> Transitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'CString' in Glacier, Kingston, Roboto.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston, Roboto.<br/>
		/// Default: "" in Glacier, Kingston, Roboto.<br/>
		/// </remarks>
		string In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// transitions: 'Transition[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ITransition> transitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
