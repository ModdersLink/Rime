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
	/// TypeInfoFieldValue, declared in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, ValueType in Contact.<br/>
	/// </remarks>
	public interface ITypeInfoFieldValue :
		IDataContainer
	{
		/// <summary>
		/// The type of TypeInfoFieldValue.Value, which differs between games.
		/// </summary>
		/// <remarks>
		/// BoxedValueRef: 'BoxedValueRef' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// string: 'CString' from Contact.<br/>
		/// </remarks>
		public union ValueUnion(BoxedValueRef, string);

		/// <remarks>
		/// Value: 'BoxedValueRef' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		ValueUnion Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldHashes: 'UInt32[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<uint> FieldHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Field: 'CString' in Casablanca, Contact, Incom, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, Incom, Walrus.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string Field
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValueRef: 'DataContainer' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IDataContainer? ValueRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
