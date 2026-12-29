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
	/// BindingComponent, declared in FC25, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier.<br/>
	/// </remarks>
	public interface IBindingComponent :
		IEcsComponent
	{
		/// <remarks>
		/// Bindings: 'BindingDescription[]' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// </remarks>
		IList<IBindingDescription> Bindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommandBindings: 'CommandBindingDescription[]' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// </remarks>
		IList<ICommandBindingDescription> CommandBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BindingsRuntime: 'BindingDescriptionRuntime[]' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// </remarks>
		IList<IBindingDescriptionRuntime> BindingsRuntime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommandBindingsRuntime: 'CommandBindingDescriptionRuntime[]' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// </remarks>
		IList<ICommandBindingDescriptionRuntime> CommandBindingsRuntime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
