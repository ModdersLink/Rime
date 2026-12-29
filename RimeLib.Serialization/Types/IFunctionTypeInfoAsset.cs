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
	/// FunctionTypeInfoAsset, declared in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IFunctionTypeInfoAsset :
		ITypeInfoAsset
	{
		/// <summary>
		/// The type of FunctionTypeInfoAsset.Parameters, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ITypeInfoParameterDataContainer?&gt;: 'TypeInfoParameterDataContainer[]' from Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// IList&lt;ITypeInfoParameterData&gt;: 'TypeInfoParameterData[]' from Contact.<br/>
		/// </remarks>
		public union ParametersUnion(IList<ITypeInfoParameterDataContainer?>, IList<ITypeInfoParameterData>);

		/// <remarks>
		/// Overrides: 'FunctionTypeInfoRef' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IFunctionTypeInfoRef Overrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Parameters: 'TypeInfoParameterDataContainer[]' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, 'TypeInfoParameterData[]' in Contact.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		ParametersUnion Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProtectionLevel: 'ProtectionLevel' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		ProtectionLevel ProtectionLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Modifier: 'FunctionTypeInfoModifier' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		FunctionTypeInfoModifier Modifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Owner: 'ClassInfoAsset' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IClassInfoAsset? Owner
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReturnTypeRef: 'TypeInfoRef' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { DataType: null, CodeType: "" } in Contact.<br/>
		/// </remarks>
		ITypeInfoRef ReturnTypeRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
