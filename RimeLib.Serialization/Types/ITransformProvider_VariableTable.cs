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
	/// TransformProvider_VariableTable, declared in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
	/// </remarks>
	public interface ITransformProvider_VariableTable :
		ITransformProvider
	{
		/// <remarks>
		/// VariableRef: 'VariableRef' in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IVariableRef? VariableRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Entity: 'EntityProvider' in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// </remarks>
		IEntityProvider? Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariableName: 'CString' in Beyond, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Morrison, Homogeneous in FC26, Madden26, LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in Beyond, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// </remarks>
		string VariableName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariableNameReflectionHash: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Morrison, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		uint VariableNameReflectionHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SilentFail: 'Boolean' in Glacier, Morrison.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Glacier, Morrison.<br/>
		/// </remarks>
		bool SilentFail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
