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
	/// SelectObjectEntityData, declared in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ISelectObjectEntityData :
		ISelectableInputEntityBaseData,
		IEntityData
	{
		/// <remarks>
		/// DynamicInputDataTypeInfoRef: 'TypeInfoRef' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, PVZGW3, Talladega, { TypeInfo: null, Asset: null } in Glacier, Morrison, Roboto.<br/>
		/// </remarks>
		ITypeInfoRef DynamicInputDataTypeInfoRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Inputs: 'CString[]' in Contact, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: none in Contact, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		new IList<string> Inputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputSelect: 'Int32' in Contact, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 0 in Contact, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		new int InputSelect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicInputDataType: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 0 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		uint DynamicInputDataType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowNull: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool AllowNull
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
