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
	/// CommandBindingEntityParameterDescription, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26.<br/>
	/// </remarks>
	public interface ICommandBindingEntityParameterDescription
	{
		/// <remarks>
		/// ValueConverter: 'FunctionTypeInfoRef' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { Asset: null, TypeInfo: null } in FC26.<br/>
		/// </remarks>
		IFunctionTypeInfoRef ValueConverter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: "" in FC26.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sources: 'BindingEntitySourceDescription[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IBindingEntitySourceDescription> Sources
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
