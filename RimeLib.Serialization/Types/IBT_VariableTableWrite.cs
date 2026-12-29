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
	/// BT_VariableTableWrite, declared in Morrison, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison, PVZGW3.<br/>
	/// </remarks>
	public interface IBT_VariableTableWrite :
		IBTTaskFunc
	{
		/// <remarks>
		/// Variable: 'CString' in Morrison, PVZGW3.<br/>
		/// Flags: Homogeneous | LayoutImmutable in Morrison, LayoutImmutable in PVZGW3.<br/>
		/// </remarks>
		string Variable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariableRef: 'VariableRef' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IVariableRef? VariableRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Entity: 'EntityProvider' in Morrison, PVZGW3.<br/>
		/// Flags: none in Morrison, PVZGW3.<br/>
		/// </remarks>
		IEntityProvider? Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariableReflectionHash: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// </remarks>
		uint VariableReflectionHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
