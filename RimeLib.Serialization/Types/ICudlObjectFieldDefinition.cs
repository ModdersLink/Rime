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
	/// CudlObjectFieldDefinition, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Morrison.<br/>
	/// </remarks>
	public interface ICudlObjectFieldDefinition
	{
		/// <remarks>
		/// FieldType: 'TypeInfoRef' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Beyond, { TypeInfo: null, Asset: null } in Morrison.<br/>
		/// </remarks>
		ITypeInfoRef FieldType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Beyond, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: "" in Beyond, Morrison.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
