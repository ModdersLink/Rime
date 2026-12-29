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
	/// TransformProvider_Variable, declared in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
	/// </remarks>
	public interface ITransformProvider_Variable :
		ITransformProvider
	{
		/// <remarks>
		/// DefaultValue: 'TransformProvider' in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		ITransformProvider? DefaultValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariableHash: 'UInt32' in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, FC25, Madden25, Morrison, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// </remarks>
		uint VariableHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Variable: 'CString' in Contact, FC25, FC26, PVZGW3.<br/>
		/// Flags: LayoutImmutable in Contact, FC25, PVZGW3, none in FC26.<br/>
		/// Default: "" in Contact, FC25, FC26, PVZGW3.<br/>
		/// </remarks>
		string Variable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
