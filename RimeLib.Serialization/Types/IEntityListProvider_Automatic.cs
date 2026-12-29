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
	/// EntityListProvider_Automatic, declared in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IEntityListProvider_Automatic :
		IEntityListProvider
	{
		/// <remarks>
		/// IndexProvider: 'IntegerProvider' in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// </remarks>
		IIntegerProvider? IndexProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Property: 'CString' in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, FC25, Madden25, Morrison, PVZGW2, PVZGW3, none in FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string Property
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataContainerProvider: 'DataContainerProvider' in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// </remarks>
		IDataContainerProvider? DataContainerProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataContainerTypePropertyHash: 'UInt32' in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		uint DataContainerTypePropertyHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropertyReflectionHash: 'UInt32' in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		uint PropertyReflectionHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataContainerTypeReflectionHash: 'UInt32' in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		uint DataContainerTypeReflectionHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataContainerType: 'CString' in Contact, PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in Contact, PVZGW2, PVZGW3.<br/>
		/// Default: "" in Contact, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string DataContainerType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
