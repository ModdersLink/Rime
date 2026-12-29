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
	/// StringBuilderEntityData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IStringBuilderEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark, 2 in Genesis.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumStrings: 'Int32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 2 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		int NumStrings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StringArguments: 'StringBuilderArgument[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IStringBuilderArgument?> StringArguments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sid: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		string Sid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Entries: 'StringBuilderTextEntry[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IList<IStringBuilderTextEntry> Entries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaitForAllProperties: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: false in Whiteshark.<br/>
		/// </remarks>
		bool WaitForAllProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
