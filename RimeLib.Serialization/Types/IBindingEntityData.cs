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
	/// BindingEntityData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IBindingEntityData :
		IBindingBaseEntityData
	{
		/// <remarks>
		/// OutputType: 'TypeInfoRef' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { Asset: null, TypeInfo: null } in FC26.<br/>
		/// </remarks>
		ITypeInfoRef OutputType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
